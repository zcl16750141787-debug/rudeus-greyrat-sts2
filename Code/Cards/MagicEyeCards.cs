using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using RudeusGreyrat.Systems;

namespace RudeusGreyrat.Cards;

[CustomID("RUDEUSGREYRAT-FORESIGHT_EYE")]
public sealed class ForesightEye() : RudeusCard(1, 3, CardType.Skill, TargetType.Self, CardRarity.Uncommon)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<ForesightPower>(2)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [.. base.ExtraHoverTips, HoverTipFactory.FromPower<ForesightPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        await PowerCmd.Apply<ForesightPower>(choiceContext, Owner.Creature, DynamicVars["ForesightPower"].IntValue,
            Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars["ForesightPower"].UpgradeValueBy(1);
}

[CustomID("RUDEUSGREYRAT-FORESIGHT_COUNTER")]
public sealed class ForesightCounter() : RudeusCard(1, 2, CardType.Attack, TargetType.AnyEnemy, CardRarity.Uncommon)
{
    private const string Bonus = "ForesightBonus";
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(7, ValueProp.Move), new DynamicVar(Bonus, 6)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [.. base.ExtraHoverTips, HoverTipFactory.FromPower<ForesightPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        var damage = DynamicVars.Damage.BaseValue;
        if (Owner.Creature.GetPower<ForesightPower>() is { Amount: > 0 } foresight)
        {
            damage += DynamicVars[Bonus].BaseValue;
            RudeusVfx.PrepareCast(Owner.Creature, this, cardPlay.Target, false, enhanced: true);
            await foresight.Consume();
        }
        await DamageCmd.Attack(damage).FromCard(this, cardPlay).Targeting(cardPlay.Target).Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3);
}
