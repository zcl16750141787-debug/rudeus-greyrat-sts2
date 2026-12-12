using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using RudeusGreyrat.Systems;

namespace RudeusGreyrat.Cards;

public abstract class FireballVariant(int energy, int damage, TargetType target)
    : RefinedAttack(energy, 3, damage, target)
{
    internal override SpellElement Element => SpellElement.Fire;
}

[CustomID("RUDEUSGREYRAT-FIREBALL_WHITE_FLAME")]
public sealed class WhiteFlameFireball() : FireballVariant(2, 16, TargetType.AnyEnemy);

public abstract class AreaFireballVariant(int energy, int damage)
    : FireballVariant(energy, damage, TargetType.AllEnemies)
{
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState is not { } combat) return;
        await CreateAttack(cardPlay).TargetingAllOpponents(combat)
            .WithAttackerAnim("Cast", Owner.Character.CastAnimDelay).Execute(choiceContext);
    }
}

[CustomID("RUDEUSGREYRAT-FIREBALL_EMBER")]
public sealed class EmberFireball() : AreaFireballVariant(2, 7)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [.. base.CanonicalVars, new PowerVar<ScorchPower>(2)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [.. base.ExtraHoverTips, HoverTipFactory.FromPower<ScorchPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await base.OnPlay(choiceContext, cardPlay);
        if (CombatState is { } combat)
            await PowerCmd.Apply<ScorchPower>(choiceContext, combat.HittableEnemies,
                DynamicVars["ScorchPower"].IntValue, Owner.Creature, this);
    }
}

[CustomID("RUDEUSGREYRAT-FIREBALL_QUICKCAST")]
public sealed class QuickcastFireball() : AreaFireballVariant(1, 6);
