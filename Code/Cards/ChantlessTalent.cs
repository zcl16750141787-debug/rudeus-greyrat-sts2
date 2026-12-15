using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using RudeusGreyrat.Systems;

namespace RudeusGreyrat.Cards;

[CustomID("RUDEUSGREYRAT-CHANTLESS_TALENT")]
public sealed class ChantlessTalent() : RudeusCard(1, 2, CardType.Skill, TargetType.Self, CardRarity.Uncommon)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<ChantlessPower>(2)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [.. base.ExtraHoverTips, HoverTipFactory.FromPower<ChantlessPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var caster = Owner.Creature;
        if (caster.GetPowerAmount<ChantlessPower>() >= ChantlessPower.Capacity(Owner)) return;
        await CreatureCmd.TriggerAnim(caster, "Cast", Owner.Character.CastAnimDelay);
        await ChantlessPower.Grant(choiceContext, Owner, DynamicVars["ChantlessPower"].IntValue, this);
    }

    protected override void OnUpgrade() => DynamicVars["ChantlessPower"].UpgradeValueBy(1);
}
