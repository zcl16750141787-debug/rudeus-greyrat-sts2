using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using RudeusGreyrat.Systems;

namespace RudeusGreyrat.Cards;

public abstract class WaterBallVariant(int mana, int damage) : RefinedAttack(1, mana, damage)
{
    internal override SpellElement Element => SpellElement.Water;
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];
}

[CustomID("RUDEUSGREYRAT-WATER_BALL_VOLLEY")]
public sealed class VolleyWaterBall() : WaterBallVariant(2, 4)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [.. base.CanonicalVars, new RepeatVar(2)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await CreateAttack(cardPlay).Targeting(cardPlay.Target)
            .WithHitCount(DynamicVars.Repeat.IntValue).Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(1);
}

[CustomID("RUDEUSGREYRAT-WATER_BALL_VEIL")]
public sealed class VeilWaterBall() : WaterBallVariant(2, 7)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [.. base.CanonicalVars, new BlockVar(4, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await base.OnPlay(choiceContext, cardPlay);
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
    }
}

[CustomID("RUDEUSGREYRAT-WATER_BALL_EFFICIENT")]
public sealed class EfficientWaterBall() : WaterBallVariant(0, 7);
