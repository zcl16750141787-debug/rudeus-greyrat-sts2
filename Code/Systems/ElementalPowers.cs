using BaseLib.Abstracts;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;
using RudeusGreyrat.Cards;

namespace RudeusGreyrat.Systems;

public abstract class ElementalDebuff(string icon, PowerStackType stackType) : CustomPowerModel
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => stackType;
    public override string CustomPackedIconPath => $"res://RudeusGreyrat/ui/{icon}.tres";
    public override string CustomBigIconPath => CustomPackedIconPath;

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        Flash();
        return Task.CompletedTask;
    }
}

[CustomID("RUDEUSGREYRAT-FROZEN_POWER")]
public sealed class FrozenPower() : ElementalDebuff("frozen", PowerStackType.Single)
{
    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props,
        Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (!props.IsPoweredAttack()) return 1m;
        var boss = Owner.CombatState?.Encounter?.RoomType == RoomType.Boss;
        if (dealer == Owner) return boss ? 0.9m : 0.75m;
        if (target != Owner) return 1m;
        if (boss) return 1.1m;
        return Applier?.Player is { } player && ResearchProgress.Has(player, ResearchNode.Cryometry) ? 1.35m : 1.25m;
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side == Owner.Side) await PowerCmd.Remove(this);
    }
}

[CustomID("RUDEUSGREYRAT-CONDUCTIVE_POWER")]
public sealed class ConductivePower() : ElementalDebuff("conductive", PowerStackType.Single)
{
    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props,
        Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
        => target == Owner && IsLightningAttack(props, cardSource) ? 1.5m : 1m;

    public override async Task AfterDamageReceived(PlayerChoiceContext choiceContext, Creature target, DamageResult result,
        ValueProp props, Creature? dealer, CardModel? cardSource)
    {
        if (target != Owner || !IsLightningAttack(props, cardSource)) return;
        Flash();
        await PowerCmd.Remove(this);
    }

    private static bool IsLightningAttack(ValueProp props, CardModel? card)
        => props.IsPoweredAttack() && card is RudeusCard { Element: SpellElement.Lightning };
}

public abstract class ElementalDamageOverTime(string icon) : ElementalDebuff(icon, PowerStackType.Counter)
{
    protected abstract int DamagePerTurn { get; }

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!Owner.IsAlive || !participants.Contains(Owner) || Amount <= 0) return;
        Flash();
        await CreatureCmd.Damage(new BlockingPlayerChoiceContext(), Owner, DamagePerTurn,
            ValueProp.Unblockable | ValueProp.Unpowered, Applier, cardSource: null, cardPlay: null);
        if (Owner.IsAlive) await PowerCmd.Decrement(this);
    }
}

[CustomID("RUDEUSGREYRAT-SCORCH_POWER")]
public sealed class ScorchPower() : ElementalDamageOverTime("scorch")
{
    protected override int DamagePerTurn => Amount;
}

[CustomID("RUDEUSGREYRAT-SOAKED_POWER")]
public sealed class SoakedPower() : ElementalDamageOverTime("soaked")
{
    protected override int DamagePerTurn => 2;
}
