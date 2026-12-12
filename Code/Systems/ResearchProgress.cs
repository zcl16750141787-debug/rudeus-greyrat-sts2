using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.RestSite;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Rooms;
using RudeusGreyrat.Cards;
using RudeusGreyrat.Characters;

namespace RudeusGreyrat.Systems;

[Flags]
internal enum ResearchNode
{
    None = 0,
    Capacity = 1,
    Recovery = 2,
    MagicEye = 4,
    Chantless = 8,
    Armor = 16,
    ArcaneReserve = 32,
    LaplaceStudy = 64,
    RecoveryPulse = 128,
    ArtilleryStudy = 256,
    PenetrationStudy = 512,
    Catalysis = 1024,
    MireControl = 2048,
    Cryometry = 4096,
    FutureSight = 8192,
    EyeCycle = 16384,
    SilentReserve = 32768,
    SilentRecovery = 65536,
    ArmorPlating = 131072,
    ArmorDeployment = 262144,
    FieldAcademy = 524288,
    DiaryStudy = 1048576,
    ForbiddenTheory = 2097152
}

public sealed class ResearchProgress() : CustomSingletonModel(HookType.Run)
{
    private static readonly SavedSpireField<Player, int> CurrentPoints = new(() => 0, "RudeusGreyratResearchPoints");
    private static readonly SavedSpireField<Player, int> PurchasedNodes = new(() => 0, "RudeusGreyratResearchNodes");
    private static readonly SpireField<PlayerCombatState, bool> StudiedThisCombat = new(() => false);
    private static readonly SpireField<CombatRoom, bool> Rewarded = new(() => false);

    internal static void Initialize()
    {
        _ = CurrentPoints.Name;
        _ = PurchasedNodes.Name;
    }

    internal static int Points(Player player) => CurrentPoints.Get(player);
    internal static void GrantPoints(Player player, int amount) => CurrentPoints.Set(player, Points(player) + amount);

    internal static bool TrySpendPoints(Player player, int amount)
    {
        if (Points(player) < amount) return false;
        CurrentPoints.Set(player, Points(player) - amount);
        return true;
    }
    internal static bool Has(Player player, ResearchNode node) => ((ResearchNode)PurchasedNodes.Get(player) & node) == node;

    internal static int Cost(ResearchNode node) => node switch
    {
        ResearchNode.Capacity or ResearchNode.MagicEye => 3,
        ResearchNode.Recovery or ResearchNode.Chantless or ResearchNode.Armor => 4,
        ResearchNode.ArtilleryStudy or ResearchNode.Catalysis or ResearchNode.DiaryStudy => 3,
        ResearchNode.LaplaceStudy or ResearchNode.ForbiddenTheory => 5,
        ResearchNode.ArcaneReserve
            or ResearchNode.RecoveryPulse
            or ResearchNode.PenetrationStudy
            or ResearchNode.MireControl
            or ResearchNode.Cryometry
            or ResearchNode.FutureSight
            or ResearchNode.EyeCycle
            or ResearchNode.SilentReserve
            or ResearchNode.SilentRecovery
            or ResearchNode.ArmorPlating
            or ResearchNode.ArmorDeployment
            or ResearchNode.FieldAcademy => 4,
        _ => throw new ArgumentOutOfRangeException(nameof(node))
    };

    internal static ResearchNode Prerequisite(ResearchNode node) => node switch
    {
        ResearchNode.Recovery => ResearchNode.Capacity,
        ResearchNode.Chantless => ResearchNode.MagicEye,
        ResearchNode.Armor => ResearchNode.Recovery,
        ResearchNode.ArcaneReserve => ResearchNode.Capacity,
        ResearchNode.LaplaceStudy => ResearchNode.ArcaneReserve,
        ResearchNode.RecoveryPulse => ResearchNode.Recovery,
        ResearchNode.PenetrationStudy => ResearchNode.ArtilleryStudy,
        ResearchNode.MireControl => ResearchNode.Catalysis,
        ResearchNode.Cryometry => ResearchNode.Catalysis,
        ResearchNode.FutureSight => ResearchNode.MagicEye,
        ResearchNode.EyeCycle => ResearchNode.FutureSight,
        ResearchNode.SilentReserve => ResearchNode.Chantless,
        ResearchNode.SilentRecovery => ResearchNode.SilentReserve,
        ResearchNode.ArmorPlating => ResearchNode.Armor,
        ResearchNode.ArmorDeployment => ResearchNode.Armor,
        ResearchNode.FieldAcademy => ResearchNode.MagicEye,
        ResearchNode.ForbiddenTheory => ResearchNode.DiaryStudy,
        _ => ResearchNode.None
    };

    internal static void Study(Player player)
    {
        if (player.PlayerCombatState is { } combat) StudiedThisCombat.Set(combat, true);
    }

    private static bool TryUnlock(Player player, ResearchNode node)
    {
        if (Has(player, node) || !CanSee(player, node) || !Has(player, Prerequisite(node))
            || !TrySpendPoints(player, Cost(node))) return false;
        PurchasedNodes.Set(player, PurchasedNodes.Get(player) | (int)node);
        return true;
    }

    private static bool CanSee(Player player, ResearchNode node) => node switch
    {
        ResearchNode.DiaryStudy => ForbiddenDiaryProgress.HasRead(player),
        ResearchNode.ForbiddenTheory => ForbiddenDiaryProgress.HasAnswered(player),
        _ => true
    };

    public override Task AfterCombatVictory(CombatRoom room)
    {
        if (Rewarded.Get(room)) return Task.CompletedTask;
        Rewarded.Set(room, true);
        var points = room.RoomType switch { RoomType.Boss => 3, RoomType.Elite => 2, _ => 1 };
        foreach (var player in room.CombatState.Players.Where(p => p.Character is RudeusCharacter))
        {
            var studied = player.PlayerCombatState is { } combat && StudiedThisCombat.Get(combat);
            var eliteStudy = room.RoomType == RoomType.Elite && Has(player, ResearchNode.FieldAcademy);
            GrantPoints(player, points + (studied ? 1 : 0) + (eliteStudy ? 1 : 0));
        }
        return Task.CompletedTask;
    }

    public override bool TryModifyRestSiteOptions(Player player, ICollection<RestSiteOption> options)
    {
        if (player.Character is not RudeusCharacter) return false;
        options.Add(new ResearchTreeOption(player));
        return true;
    }

    private sealed class ResearchTreeOption(Player owner) : CustomRestSiteOption(owner)
    {
        public override string OptionId => "RUDEUSGREYRAT_RESEARCH_TREE";
        public override string CustomIconPath => "res://RudeusGreyrat/ui/research.tres";

        public override LocString Description
        {
            get
            {
                var description = base.Description;
                description.Add("Points", Points(Owner));
                return description;
            }
        }

        public override async Task<bool> OnSelect()
        {
            var run = Owner.RunState;
            List<ResearchNodeCard> nodes = [run.CreateCard<CapacityResearchNode>(Owner), run.CreateCard<RecoveryResearchNode>(Owner),
                run.CreateCard<EyeResearchNode>(Owner), run.CreateCard<ChantlessResearchNode>(Owner),
                run.CreateCard<ArmorResearchNode>(Owner),
                run.CreateCard<ArcaneReserveResearchNode>(Owner),
                run.CreateCard<LaplaceStudyResearchNode>(Owner),
                run.CreateCard<RecoveryPulseResearchNode>(Owner),
                run.CreateCard<ArtilleryStudyResearchNode>(Owner),
                run.CreateCard<PenetrationStudyResearchNode>(Owner),
                run.CreateCard<CatalysisResearchNode>(Owner),
                run.CreateCard<MireControlResearchNode>(Owner),
                run.CreateCard<CryometryResearchNode>(Owner),
                run.CreateCard<FutureSightResearchNode>(Owner),
                run.CreateCard<EyeCycleResearchNode>(Owner),
                run.CreateCard<SilentReserveResearchNode>(Owner),
                run.CreateCard<SilentRecoveryResearchNode>(Owner),
                run.CreateCard<ArmorPlatingResearchNode>(Owner),
                run.CreateCard<ArmorDeploymentResearchNode>(Owner),
                run.CreateCard<FieldAcademyResearchNode>(Owner),
            ];
            if (CanSee(Owner, ResearchNode.DiaryStudy)) nodes.Add(run.CreateCard<DiaryStudyResearchNode>(Owner));
            if (CanSee(Owner, ResearchNode.ForbiddenTheory)) nodes.Add(run.CreateCard<ForbiddenTheoryResearchNode>(Owner));
            try
            {
                var prompt = new LocString("card_selection", "RUDEUSGREYRAT_RESEARCH_TREE");
                prompt.Add("Points", Points(Owner));
                var prefs = new CardSelectorPrefs(prompt, 0, 1);
                var selected = (await CardSelectCmd.FromSimpleGrid(new BlockingPlayerChoiceContext(), nodes,
                    Owner, prefs)).SingleOrDefault();
                return selected is ResearchNodeCard card && TryUnlock(Owner, card.Node);
            }
            finally
            {
                foreach (var node in nodes) run.RemoveCard(node);
            }
        }
    }
}

public sealed class ResearchBattlePerks() : CustomSingletonModel(HookType.Combat)
{
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Character is not RudeusCharacter || player.PlayerCombatState is not { TurnNumber: 1 }) return;
        var caster = player.Creature;
        if (ResearchProgress.Has(player, ResearchNode.MagicEye))
            await PowerCmd.Apply<ForesightPower>(choiceContext, caster, 1, caster, null);
        if (ResearchProgress.Has(player, ResearchNode.Chantless))
            await ChantlessPower.Grant(choiceContext, player, 2, null);
    }
}
