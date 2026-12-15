using BaseLib.Abstracts;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using RudeusGreyrat.Systems;

namespace RudeusGreyrat.Cards;

[CustomID("RUDEUSGREYRAT-MANA_EXPANSION")]
public sealed class ManaExpansion() : RudeusCard(1, 0, CardType.Skill, TargetType.Self, CardRarity.Uncommon)
{
    private const string Increase = "CapacityIncrease";
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar(Increase, 4)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        if (CustomResources<ManaResource>.TryGet(Owner.PlayerCombatState, out var mana))
            mana.ExpandForCombat(DynamicVars[Increase].IntValue);
    }

    protected override void OnUpgrade() => DynamicVars[Increase].UpgradeValueBy(2);
}

[CustomID("RUDEUSGREYRAT-MAGIC_STUDY")]
public sealed class MagicStudy() : RudeusCard(1, 0, CardType.Skill, TargetType.Self, CardRarity.Uncommon)
{
    public override bool CanBeGeneratedInCombat => false;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        ResearchProgress.Study(Owner);
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);
    }

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1);
}
