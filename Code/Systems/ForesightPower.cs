using BaseLib.Abstracts;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using RudeusGreyrat.Relics;

namespace RudeusGreyrat.Systems;

[CustomID("RUDEUSGREYRAT-FORESIGHT_POWER")]
public sealed class ForesightPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override string CustomPackedIconPath => "res://RudeusGreyrat/ui/foresight.tres";
    public override string CustomBigIconPath => CustomPackedIconPath;

    private int Prevention => IsMutable && Owner?.Player is { } player && ResearchProgress.Has(player, ResearchNode.FutureSight) ? 5 : 4;

    public override LocString Description
    {
        get
        {
            var description = base.Description;
            description.Add("Prevention", Prevention);
            return description;
        }
    }

    public override decimal ModifyHpLostAfterOsty(Creature target, decimal amount, ValueProp props,
        Creature? dealer, CardModel? cardSource)
    {
        return target == Owner && dealer is { IsEnemy: true } && props.IsPoweredAttack() && Amount > 0
            ? Math.Max(0, amount - Prevention) : amount;
    }

    public override async Task AfterModifyingHpLostAfterOsty() => await Consume(reactive: true);

    internal async Task Consume(bool reactive = false)
    {
        Flash();
        RudeusVfx.Play(Owner, "eye");
        await PowerCmd.Decrement(this);
        if (Owner.Player is { } player && AdvancedResearchEffects.TakeFirst(player, ResearchNode.EyeCycle)
            && CustomResources<ManaResource>.TryGet(player.PlayerCombatState, out var mana)) mana.Restore(2);
        if (!reactive && Owner.Player?.GetRelic<SecondSight>() is { } relic) await relic.AfterConsumed();
    }
}
