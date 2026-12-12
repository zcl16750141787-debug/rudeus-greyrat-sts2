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

namespace RudeusGreyrat.Systems;

[CustomID("RUDEUSGREYRAT-MUD_POWER")]
public sealed class MudPower : CustomPowerModel
{
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Single;
    public override string CustomPackedIconPath => "res://RudeusGreyrat/ui/mud.tres";
    public override string CustomBigIconPath => CustomPackedIconPath;

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        Flash();
        return Task.CompletedTask;
    }

    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props,
        Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (dealer != Owner || !props.IsPoweredAttack()) return 1m;
        if (Owner.CombatState?.Encounter?.RoomType == RoomType.Boss) return 0.9m;
        return Applier?.Player is { } player && ResearchProgress.Has(player, ResearchNode.MireControl) ? 0.75m : 0.8m;
    }

    public override decimal ModifyBlockMultiplicative(Creature target, decimal block, ValueProp props,
        CardModel? cardSource, CardPlay? cardPlay)
    {
        return target == Owner && props.IsPoweredCardOrMonsterMoveBlock()
            && Owner.CombatState?.Encounter?.RoomType != RoomType.Boss ? 0.5m : 1m;
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side == Owner.Side) await PowerCmd.Remove(this);
    }
}
