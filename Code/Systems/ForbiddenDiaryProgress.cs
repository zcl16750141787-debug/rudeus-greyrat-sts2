using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using RudeusGreyrat.Cards;
using RudeusGreyrat.Characters;

namespace RudeusGreyrat.Systems;

internal static class ForbiddenDiaryProgress
{
    [Flags]
    private enum Milestone { Read = 1, Answered = 2 }

    private static readonly SavedSpireField<Player, int> Milestones = new(() => 0, "RudeusGreyratForbiddenDiary");
    private static readonly Lazy<CardModel[]> DiarySpells = new(() => [
        ModelDb.Card<TimeReversal>(), ModelDb.Card<EndlessResearch>(), ModelDb.Card<ForbiddenMana>(),
        ModelDb.Card<FutureKnowledge>(), ModelDb.Card<ReverseFate>(), ModelDb.Card<UltimateGravity>(),
    ]);

    internal static void Initialize() => _ = Milestones.Name;
    internal static IReadOnlyList<CardModel> Spells => DiarySpells.Value;
    internal static bool IsDiarySpell(CardModel card) => Spells.Any(spell => spell.Id == card.Id);

    internal static bool HasRead(Player player) => Has(player, Milestone.Read)
        || ResearchProgress.Has(player, ResearchNode.DiaryStudy)
        || player.Deck.Cards.Any(IsDiarySpell);

    internal static bool HasAnswered(Player player) => Has(player, Milestone.Answered);
    internal static bool CanMeet(Player player) => player.Character is RudeusCharacter
        && ResearchProgress.Has(player, ResearchNode.DiaryStudy) && !HasAnswered(player);

    internal static void RecordReading(Player player) => Record(player, Milestone.Read);
    internal static void RecordMeeting(Player player) => Record(player, Milestone.Answered);

    private static bool Has(Player player, Milestone milestone) => (Milestones.Get(player) & (int)milestone) != 0;
    private static void Record(Player player, Milestone milestone)
        => Milestones.Set(player, Milestones.Get(player) | (int)milestone);
}
