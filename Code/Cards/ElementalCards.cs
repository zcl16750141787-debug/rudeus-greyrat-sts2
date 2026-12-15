using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Rooms;
using RudeusGreyrat.Systems;

namespace RudeusGreyrat.Cards;

[CustomID("RUDEUSGREYRAT-ICE_BLADE")]
public sealed class IceBlade() : RudeusAttack(2, 6)
{
    internal override SpellElement Element => SpellElement.Ice;
}

[CustomID("RUDEUSGREYRAT-SHOCK")]
public sealed class Shock() : RudeusAttack(2, 8)
{
    internal override SpellElement Element => SpellElement.Lightning;
}

[CustomID("RUDEUSGREYRAT-DISRUPT_MAGIC")]
public sealed class DisruptMagic() : RudeusCard(1, 3, CardType.Skill, TargetType.AnyEnemy, CardRarity.Uncommon)
{
    private static readonly SpireField<Creature, bool> AlreadyDisrupted = new(() => false);
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Target is not { IsHittable: true } target) return;
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        var roomType = target.CombatState?.Encounter?.RoomType;
        var nextMove = target.Monster?.NextMove;
        if (roomType == RoomType.Monster && nextMove is not null && nextMove.Id != "STUNNED"
            && !AlreadyDisrupted.Get(target))
        {
            AlreadyDisrupted.Set(target, true);
            await CreatureCmd.Stun(target, nextMove.Id);
            return;
        }

        await PowerCmd.Apply<WeakPower>(choiceContext, target, 1, Owner.Creature, this);
    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
