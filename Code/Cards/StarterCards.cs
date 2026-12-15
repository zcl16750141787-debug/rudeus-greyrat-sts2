using BaseLib.Abstracts;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using RudeusGreyrat.Characters;
using RudeusGreyrat.Systems;

namespace RudeusGreyrat.Cards;

[Pool(typeof(RudeusCardPool))]
public abstract class RudeusCard : CustomCardModel
{
    protected RudeusCard(int energy, int mana, CardType type, TargetType target, CardRarity rarity = CardRarity.Common)
        : base(energy, type, rarity, target)
    {
        HasManaCost = mana > 0;
        if (mana > 0) CustomResources<ManaResource>.SetCanonicalCost(this, mana);
    }

    public override string CustomPortraitPath => $"res://RudeusGreyrat/art/cards/{Id.Entry["RUDEUSGREYRAT-".Length..].ToLowerInvariant()}.tres";
    internal virtual SpellElement Element => SpellElement.None;
    protected bool HasManaCost { get; }
    protected virtual bool ExplainsMana => HasManaCost;
    protected virtual bool ExplainsRefinement => SpellResearch.IsRefined(this);

    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            foreach (var tip in base.ExtraHoverTips) yield return tip;
            if (IsMutable && Pile?.Type == PileType.Hand && CombatState is not null
                && CustomResources<ManaResource>.Cost(this) is { } cost)
            {
                var description = new LocString("static_hover_tips", "RUDEUSGREYRAT-MANA.payment");
                description.Add("Cost", cost.GetAmountToSpend());
                yield return new HoverTip(new LocString("static_hover_tips", "RUDEUSGREYRAT-MANA.title"), description);
            }
            else if (ExplainsMana)
                yield return RudeusTips.Mana;
            if (Element != SpellElement.None)
                yield return new HoverTip(new LocString("static_hover_tips", "RUDEUSGREYRAT-MIXED_MAGIC.title"),
                    new LocString("static_hover_tips", $"RUDEUSGREYRAT-MIXED_MAGIC.{Element}"));
            if (ExplainsRefinement)
                yield return RudeusTips.Refinement;
        }
    }
}

public abstract class RudeusAttack(int mana, int damage, int energy = 1) : RudeusCard(energy, mana, CardType.Attack, TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(damage, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        var attack = DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay)
            .Targeting(cardPlay.Target);
        if (RudeusVfx.CardEffect(this).Length == 0) attack.WithHitFx("vfx/vfx_attack_blunt");
        await attack.Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3);
}

[CustomID("RUDEUSGREYRAT-WATER_BALL")]
public sealed class WaterBall() : RudeusAttack(1, 7)
{
    public override string CustomPortraitPath => "res://RudeusGreyrat/art/card-water-ball.ctex";
    internal override SpellElement Element => SpellElement.Water;
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];
}

[CustomID("RUDEUSGREYRAT-STONE_CANNON")]
public sealed class StoneCannon() : RudeusAttack(3, 12)
{
    public override string CustomPortraitPath => "res://RudeusGreyrat/art/card-stone-cannon.ctex";
    internal override SpellElement Element => SpellElement.Earth;
}

[CustomID("RUDEUSGREYRAT-EARTH_WALL")]
public sealed class EarthWall() : RudeusCard(1, 0, CardType.Skill, TargetType.Self)
{
    public override string CustomPortraitPath => "res://RudeusGreyrat/art/card-earth-wall.ctex";
    internal override SpellElement Element => SpellElement.Earth;
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Defend];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(6, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
    }

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(2);
}

public abstract class ManaRecoveryCard(int energy, int gain) : RudeusCard(energy, 0, CardType.Skill, TargetType.Self)
{
    protected override bool ExplainsMana => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("ManaGain", gain)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        if (CustomResources<ManaResource>.TryGet(Owner.PlayerCombatState, out var mana))
            mana.Restore(DynamicVars["ManaGain"].IntValue);
    }

    protected override void OnUpgrade() => DynamicVars["ManaGain"].UpgradeValueBy(2);
}

[CustomID("RUDEUSGREYRAT-MANA_CIRCULATION")]
public sealed class ManaCirculation() : ManaRecoveryCard(0, 4)
{
    public override string CustomPortraitPath => "res://RudeusGreyrat/art/card-mana-circulation.ctex";
    protected override IEnumerable<DynamicVar> CanonicalVars => [.. base.CanonicalVars, new BlockVar(2, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await base.OnPlay(choiceContext, cardPlay);
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
    }
}
