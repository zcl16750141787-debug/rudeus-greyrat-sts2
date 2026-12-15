using BaseLib.Abstracts;
using BaseLib.Hooks;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Saves.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using RudeusGreyrat.Cards;
using RudeusGreyrat.Characters;
using RudeusGreyrat.Systems;

namespace RudeusGreyrat.Relics;

[Pool(typeof(RudeusRelicPool))]
public abstract class RudeusRelic(RelicRarity rarity) : CustomRelicModel
{
    public override RelicRarity Rarity => rarity;
    public override string PackedIconPath => $"res://RudeusGreyrat/ui/relics/{Id.Entry["RUDEUSGREYRAT-".Length..].ToLowerInvariant()}.tres";
    protected override string PackedIconOutlinePath => PackedIconPath;
    protected override string BigIconPath => PackedIconPath;

    protected bool CastByOwner(CardPlay play) => play.Player == Owner && !play.IsAutoPlay && play.IsLastInSeries
        && play.Card is RudeusCard { Element: not SpellElement.None };
}

public abstract class OncePerBattleRelic(RelicRarity rarity) : RudeusRelic(rarity)
{
    private readonly SpireField<PlayerCombatState, bool> used = new(() => false);
    protected bool Available => Owner.PlayerCombatState is { } combat && !used.Get(combat);

    protected bool Take()
    {
        if (Owner.PlayerCombatState is not { } combat || !Available) return false;
        used.Set(combat, true);
        Flash();
        return true;
    }
}

[CustomID("RUDEUSGREYRAT-WATER_DRAGON_KING")]
public sealed class WaterDragonKing() : RudeusRelic(RelicRarity.Rare), IModifyResourceCostInCombat<ManaResource>
{
    public decimal ModifyResourceCostInCombat(CardModel card, ManaResource resource, decimal originalCost)
        => card.Owner == Owner && card is RudeusCard { Element: SpellElement.Water } ? Math.Max(0, originalCost - 1) : originalCost;
}

[CustomID("RUDEUSGREYRAT-ROXY_TEXTBOOK")]
public sealed class RoxyTextbook() : OncePerBattleRelic(RelicRarity.Common)
{
    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer,
        CardModel? cardSource, CardPlay? play) => Available && dealer == Owner.Creature && props.IsPoweredAttack() && play?.IsAutoPlay != true
        && cardSource is RudeusCard { Type: CardType.Attack, Element: not SpellElement.None } ? 3 : 0;

    public override Task AfterCardPlayed(PlayerChoiceContext context, CardPlay play)
    {
        if (CastByOwner(play) && play.Card.Type == CardType.Attack) Take();
        return Task.CompletedTask;
    }
}

[CustomID("RUDEUSGREYRAT-ROXY_CHARM")]
public sealed class RoxyCharm() : RudeusRelic(RelicRarity.Rare)
{
    private bool used;
    public override bool IsUsedUp => used;

    [SavedProperty]
    public bool WasUsed
    {
        get => used;
        set
        {
            AssertMutable();
            used = value;
            if (value) Status = RelicStatus.Disabled;
        }
    }

    public override bool ShouldDieLate(Creature creature) => creature != Owner.Creature || WasUsed;

    public override async Task AfterPreventingDeath(Creature creature)
    {
        WasUsed = true;
        Flash();
        await CreatureCmd.Heal(creature, Math.Max(1, creature.MaxHp / 4));
    }
}

[CustomID("RUDEUSGREYRAT-DEMON_CONTINENT_MEMORY")]
public sealed class DemonContinentMemory() : RudeusRelic(RelicRarity.Uncommon)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [.. base.ExtraHoverTips, HoverTipFactory.FromPower<ForesightPower>()];

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (player != Owner || player.PlayerCombatState is not { TurnNumber: 1 }) return;
        Flash();
        await PowerCmd.Apply<ForesightPower>(context, Owner.Creature, 1, Owner.Creature, null);
    }
}

[CustomID("RUDEUSGREYRAT-UNIVERSITY_UNIFORM")]
public sealed class UniversityUniform() : OncePerBattleRelic(RelicRarity.Common)
{
    private readonly SpireField<PlayerCombatState, int> counts = new(() => 0);

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay play)
    {
        if (!Available || !CastByOwner(play) || Owner.PlayerCombatState is not { } combat) return;
        var count = counts.Get(combat) + 1;
        counts.Set(combat, count);
        if (count >= 3 && Take()) await CardPileCmd.Draw(context, 1, Owner);
    }
}

[CustomID("RUDEUSGREYRAT-RESEARCH_NOTEBOOK")]
public sealed class ResearchNotebook() : RudeusRelic(RelicRarity.Uncommon)
{
    public override Task AfterObtained()
    {
        ResearchProgress.GrantPoints(Owner, 3);
        Flash();
        return Task.CompletedTask;
    }
}

[CustomID("RUDEUSGREYRAT-ZANOBA_DOLL")]
public sealed class ZanobaDoll() : OncePerBattleRelic(RelicRarity.Common)
{
    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay play)
    {
        if (CastByOwner(play) && play.Card is RudeusCard { Element: SpellElement.Earth } && Take())
            await CreatureCmd.GainBlock(Owner.Creature, 6, ValueProp.Unpowered, null);
    }
}

[CustomID("RUDEUSGREYRAT-CLIFF_RESEARCH")]
public sealed class CliffResearch() : RudeusRelic(RelicRarity.Uncommon);

[CustomID("RUDEUSGREYRAT-NANAHOSHI_CIRCLE")]
public sealed class NanahoshiCircle() : OncePerBattleRelic(RelicRarity.Rare), IModifyResourceCostInCombat<ManaResource>
{
    private static bool IsAdvanced(CardModel card) => card is RudeusCard { Rarity: CardRarity.Rare, Element: not SpellElement.None };

    public decimal ModifyResourceCostInCombat(CardModel card, ManaResource resource, decimal originalCost)
        => card.Owner == Owner && Available && IsAdvanced(card) ? Math.Max(0, originalCost - 2) : originalCost;

    public override Task AfterCardPlayed(PlayerChoiceContext context, CardPlay play)
    {
        if (CastByOwner(play) && IsAdvanced(play.Card) && Take() && Owner.PlayerCombatState is { } combat)
            foreach (var card in combat.Hand.Cards.Where(IsAdvanced))
                card.InvokeEnergyCostChanged();
        return Task.CompletedTask;
    }
}

[CustomID("RUDEUSGREYRAT-DRAGON_BRACELET")]
public sealed class DragonBracelet() : RudeusRelic(RelicRarity.Rare)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [.. base.ExtraHoverTips, HoverTipFactory.FromPower<ChantlessPower>()];

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext context, Player player)
    {
        if (player != Owner || player.PlayerCombatState is not { TurnNumber: 1 }) return;
        Flash();
        await ChantlessPower.Grant(context, Owner, 2, null);
    }
}

[CustomID("RUDEUSGREYRAT-MANA_CAPACITOR")]
public sealed class ManaCapacitor() : RudeusRelic(RelicRarity.Common), IModifyMaxResource<ManaResource>
{
    public int ModifyResourceAmount(Player player, ManaResource resource, int max) => player == Owner ? max + 3 : max;
}

[CustomID("RUDEUSGREYRAT-RESERVOIR_SEAL")]
public sealed class ReservoirSeal() : OncePerBattleRelic(RelicRarity.Uncommon), IAfterSpendResource<ManaResource>
{
    public async Task AfterSpendResource(ICombatState combat, ManaResource resource, AbstractModel? spender, int amount)
    {
        if (resource.Owner == Owner && amount > 0 && resource.Amount == 0 && Take())
            await CardPileCmd.Draw(new BlockingPlayerChoiceContext(), 2, Owner);
    }
}

[CustomID("RUDEUSGREYRAT-STONE_CHISEL")]
public sealed class StoneChisel() : RudeusRelic(RelicRarity.Uncommon)
{
    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer,
        CardModel? cardSource, CardPlay? play) => dealer == Owner.Creature && props.IsPoweredAttack()
        && cardSource is StoneCannonVariant or ExtremeStoneCannon ? 3 : 0;
}

[CustomID("RUDEUSGREYRAT-CATALYST_PRISM")]
public sealed class CatalystPrism() : OncePerBattleRelic(RelicRarity.Common)
{
    internal void OnReaction()
    {
        if (Take() && CustomResources<ManaResource>.TryGet(Owner.PlayerCombatState, out var mana)) mana.Restore(2);
    }
}

[CustomID("RUDEUSGREYRAT-MIRE_JAR")]
public sealed class MireJar() : OncePerBattleRelic(RelicRarity.Uncommon)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [.. base.ExtraHoverTips, HoverTipFactory.FromPower<MudPower>()];

    internal async Task AfterMud(PlayerChoiceContext context, Creature target, CardModel source)
    {
        if (Take()) await PowerCmd.Apply<WeakPower>(context, target, 1, Owner.Creature, source);
    }
}

[CustomID("RUDEUSGREYRAT-FROST_LENS")]
public sealed class FrostLens() : RudeusRelic(RelicRarity.Common)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [.. base.ExtraHoverTips, HoverTipFactory.FromPower<FrozenPower>()];

    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props, Creature? dealer,
        CardModel? cardSource, CardPlay? play) => dealer == Owner.Creature && props.IsPoweredAttack()
        && target?.HasPower<FrozenPower>() == true ? 2 : 0;
}

[CustomID("RUDEUSGREYRAT-SECOND_SIGHT")]
public sealed class SecondSight() : OncePerBattleRelic(RelicRarity.Uncommon)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [.. base.ExtraHoverTips, HoverTipFactory.FromPower<ForesightPower>()];

    internal async Task AfterConsumed()
    {
        if (Take()) await PlayerCmd.GainEnergy(1, Owner);
    }
}

[CustomID("RUDEUSGREYRAT-SILENT_MANTLE")]
public sealed class SilentMantle() : OncePerBattleRelic(RelicRarity.Common)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [.. base.ExtraHoverTips, HoverTipFactory.FromPower<ChantlessPower>()];

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay play)
    {
        if (CastByOwner(play) && Owner.Creature.HasPower<ChantlessPower>() && Take())
            await CardPileCmd.Draw(context, 1, Owner);
    }
}

[CustomID("RUDEUSGREYRAT-ARMOR_COUPLER")]
public sealed class ArmorCoupler() : OncePerBattleRelic(RelicRarity.Common)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [.. base.ExtraHoverTips, RudeusTips.Armor];

    internal void AfterSwitch()
    {
        if (Take() && CustomResources<ManaResource>.TryGet(Owner.PlayerCombatState, out var mana)) mana.Restore(3);
    }
}
