using BaseLib.Abstracts;
using BaseLib.Utils;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using RudeusGreyrat.Characters;
using RudeusGreyrat.Systems;

namespace RudeusGreyrat.Cards;

[Pool(typeof(RudeusCardPool))]
public abstract class ResearchNodeCard()
    : CustomCardModel(-1, CardType.Skill, CardRarity.Token, TargetType.None, showInCardLibrary: false)
{
    internal abstract ResearchNode Node { get; }
    protected override IEnumerable<IHoverTip> ExtraHoverTips => Node switch
    {
        ResearchNode.MireControl => [.. base.ExtraHoverTips, HoverTipFactory.FromPower<MudPower>()],
        ResearchNode.Cryometry => [.. base.ExtraHoverTips, HoverTipFactory.FromPower<FrozenPower>()],
        ResearchNode.MagicEye or ResearchNode.FutureSight or ResearchNode.EyeCycle =>
            [.. base.ExtraHoverTips, HoverTipFactory.FromPower<ForesightPower>()],
        ResearchNode.Chantless or ResearchNode.SilentReserve or ResearchNode.SilentRecovery =>
            [.. base.ExtraHoverTips, HoverTipFactory.FromPower<ChantlessPower>()],
        ResearchNode.Armor or ResearchNode.ArmorPlating or ResearchNode.ArmorDeployment =>
            [.. base.ExtraHoverTips, RudeusTips.Armor],
        ResearchNode.ArtilleryStudy or ResearchNode.PenetrationStudy => [.. base.ExtraHoverTips, RudeusTips.Refinement],
        _ => base.ExtraHoverTips
    };
    public override string CustomPortraitPath => "res://RudeusGreyrat/art/" + (Node switch
    {
        ResearchNode.Capacity or ResearchNode.Recovery or ResearchNode.ArcaneReserve
            or ResearchNode.LaplaceStudy or ResearchNode.RecoveryPulse => "study/study-mana.tres",
        ResearchNode.ArtilleryStudy or ResearchNode.PenetrationStudy => "study/study-artillery.tres",
        ResearchNode.Catalysis or ResearchNode.MireControl or ResearchNode.Cryometry => "study/study-elements.tres",
        ResearchNode.MagicEye or ResearchNode.FutureSight or ResearchNode.EyeCycle => "study/study-eye.tres",
        ResearchNode.Chantless or ResearchNode.SilentReserve or ResearchNode.SilentRecovery => "cards/silent_lesson.tres",
        ResearchNode.Armor or ResearchNode.ArmorPlating or ResearchNode.ArmorDeployment => "cards/seal_joints.tres",
        ResearchNode.DiaryStudy => "cards/endless_research.tres",
        ResearchNode.ForbiddenTheory => "cards/forbidden_mana.tres",
        _ => "study/study-field.tres"
    });
    public override bool CanBeGeneratedInCombat => false;
    public override bool CanBeGeneratedByModifiers => false;
    public override int MaxUpgradeLevel => 0;

    protected override void AddExtraArgsToDescription(LocString description)
    {
        var cost = ResearchProgress.Cost(Node);
        var state = "Locked";
        if (IsMutable && Owner is { } owner)
        {
            if (ResearchProgress.Has(owner, Node)) state = "Purchased";
            else if (!ResearchProgress.Has(owner, ResearchProgress.Prerequisite(Node))) state = "Prerequisite";
            else state = ResearchProgress.Points(owner) >= cost ? "Available" : "NotEnough";
        }
        description.Add("Cost", cost);
        description.Add("Status", new LocString("rest_site_ui", $"RUDEUSGREYRAT_RESEARCH.{state}").GetFormattedText());
    }
}

[CustomID("RUDEUSGREYRAT-RESEARCH_CAPACITY")]
public sealed class CapacityResearchNode : ResearchNodeCard
{
    internal override ResearchNode Node => ResearchNode.Capacity;
}

[CustomID("RUDEUSGREYRAT-RESEARCH_RECOVERY")]
public sealed class RecoveryResearchNode : ResearchNodeCard
{
    internal override ResearchNode Node => ResearchNode.Recovery;
}

[CustomID("RUDEUSGREYRAT-RESEARCH_EYE")]
public sealed class EyeResearchNode : ResearchNodeCard
{
    internal override ResearchNode Node => ResearchNode.MagicEye;
}

[CustomID("RUDEUSGREYRAT-RESEARCH_CHANTLESS")]
public sealed class ChantlessResearchNode : ResearchNodeCard
{
    internal override ResearchNode Node => ResearchNode.Chantless;
}

[CustomID("RUDEUSGREYRAT-RESEARCH_ARMOR")]
public sealed class ArmorResearchNode : ResearchNodeCard
{
    internal override ResearchNode Node => ResearchNode.Armor;
}

[CustomID("RUDEUSGREYRAT-RESEARCH_DIARY_STUDY")]
public sealed class DiaryStudyResearchNode : ResearchNodeCard
{
    internal override ResearchNode Node => ResearchNode.DiaryStudy;
}

[CustomID("RUDEUSGREYRAT-RESEARCH_FORBIDDEN_THEORY")]
public sealed class ForbiddenTheoryResearchNode : ResearchNodeCard
{
    internal override ResearchNode Node => ResearchNode.ForbiddenTheory;
}
