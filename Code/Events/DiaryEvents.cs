using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using RudeusGreyrat.Systems;

namespace RudeusGreyrat.Events;

public abstract class DiaryEvent(bool autoAdd = true) : RudeusEvent(2, autoAdd)
{
    protected async Task<bool> ChooseSpell(IEnumerable<CardModel> available, int hpCost)
    {
        if (!CanPayMaxHp(hpCost)) return false;
        var run = Participant.RunState;
        var offers = available.Select(card => run.CreateCard(card, Participant)).ToArray();
        if (offers.Length == 0) return false;
        try
        {
            var prompt = new LocString("card_selection", "RUDEUSGREYRAT_FUTURE_DIARY");
            var picked = (await CardSelectCmd.FromSimpleGrid(new BlockingPlayerChoiceContext(), offers, Participant,
                new CardSelectorPrefs(prompt, 1))).FirstOrDefault();
            if (picked is null || !CanPayMaxHp(hpCost)) return false;
            await PayMaxHp(hpCost);
            CardCmd.PreviewCardPileAdd(await CardPileCmd.Add(picked, PileType.Deck));
            return true;
        }
        finally
        {
            foreach (var card in offers.Where(card => card.Pile is null)) run.RemoveCard(card);
        }
    }
}

[CustomID("RUDEUSGREYRAT-FUTURE_DIARY")]
public sealed class FutureDiary : DiaryEvent
{
    protected override IEnumerable<EventOption> Choices()
    {
        var eligible = ResearchProgress.Has(Participant, ResearchNode.MagicEye)
            || SpellResearch.CompletedCount(Participant) > 0;
        yield return ChooseWhenCompleted("READ", async () =>
        {
            if (!await ChooseSpell(ForbiddenDiaryProgress.Spells, 7)) return false;
            ForbiddenDiaryProgress.RecordReading(Participant);
            return true;
        }, eligible && CanPayMaxHp(7));
        yield return Choose("ANALYZE", async () =>
        {
            await PayGold(35);
            ResearchProgress.GrantPoints(Participant, 4);
        }, Participant.Gold >= 35);
    }
}

[CustomID("RUDEUSGREYRAT-OLD_RUDEUS_ECHO")]
public sealed class OldRudeusEcho() : DiaryEvent(autoAdd: false)
{
    public override bool IsAllowed(IRunState runState) => base.IsAllowed(runState)
        && runState.Players.Any(ForbiddenDiaryProgress.CanMeet);

    protected override IEnumerable<EventOption> Choices()
    {
        if (!ForbiddenDiaryProgress.CanMeet(Participant)) yield break;
        var available = ForbiddenDiaryProgress.Spells
            .Where(spell => Participant.Deck.Cards.All(card => card.Id != spell.Id)).ToArray();
        yield return ChooseWhenCompleted("TRANSCRIBE", async () =>
        {
            if (!await ChooseSpell(available, 5)) return false;
            ForbiddenDiaryProgress.RecordMeeting(Participant);
            return true;
        }, CanPayMaxHp(5) && available.Length > 0);
        yield return Choose("VERIFY", () =>
        {
            ResearchProgress.GrantPoints(Participant, 3);
            ForbiddenDiaryProgress.RecordMeeting(Participant);
            return Task.CompletedTask;
        });
    }
}
