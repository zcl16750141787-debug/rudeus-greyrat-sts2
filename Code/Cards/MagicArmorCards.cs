using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using RudeusGreyrat.Systems;

namespace RudeusGreyrat.Cards;

public abstract class MagicArmorCard<TArmor>(int energy, int mana, CardRarity rarity)
    : RudeusCard(energy, mana, CardType.Power, TargetType.Self, rarity)
    where TArmor : MagicArmorPower
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [.. base.ExtraHoverTips, HoverTipFactory.FromPower<TArmor>()];
    protected override bool IsPlayable => !IsMutable || Owner?.Creature.GetPower<TArmor>() is null;

    protected override void AddExtraArgsToDescription(LocString description)
    {
        var armor = ModelDb.Power<TArmor>();
        description.Add("Upkeep", armor.Upkeep(IsMutable ? Owner : null));
        description.Add("EquipBlock", armor.EquipBlock);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var caster = Owner.Creature;
        if (caster.HasPower<TArmor>()) return;
        await CreatureCmd.TriggerAnim(caster, "Armor", Owner.Character.CastAnimDelay);
        await PowerCmd.Apply<TArmor>(choiceContext, caster, 1, caster, this);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}

[CustomID("RUDEUSGREYRAT-HEAVY_ARMOR")]
public sealed class HeavyArmor() : MagicArmorCard<HeavyArmorPower>(2, 4, CardRarity.Rare);

[CustomID("RUDEUSGREYRAT-LIGHT_ARMOR")]
public sealed class LightArmor() : MagicArmorCard<LightArmorPower>(1, 2, CardRarity.Uncommon);
