using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;
using RudeusGreyrat.Systems;

namespace RudeusGreyrat.Cards;

public abstract class StoneCannonVariant(int energy, int mana, int damage, TargetType target = TargetType.AnyEnemy)
    : RefinedAttack(energy, mana, damage, target)
{
    internal override SpellElement Element => SpellElement.Earth;
}

[CustomID("RUDEUSGREYRAT-STONE_CANNON_PIERCING")]
public sealed class PiercingStoneCannon() : StoneCannonVariant(1, 3, 16)
{
    protected override ValueProp DamageProps => ValueProp.Move | ValueProp.Unblockable;
}

[CustomID("RUDEUSGREYRAT-STONE_CANNON_EXPLOSIVE")]
public sealed class ExplosiveStoneCannon() : StoneCannonVariant(1, 3, 12, TargetType.AllEnemies)
{
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState is not { } combat) return;
        await CreateAttack(cardPlay)
            .TargetingAllOpponents(combat).WithAttackerAnim("Cast", Owner.Character.CastAnimDelay)
            .Execute(choiceContext);
    }
}

[CustomID("RUDEUSGREYRAT-STONE_CANNON_HIGH_SPEED")]
public sealed class HighSpeedStoneCannon() : StoneCannonVariant(0, 4, 10);
