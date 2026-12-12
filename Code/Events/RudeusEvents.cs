using BaseLib.Abstracts;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Gold;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Runs;
using RudeusGreyrat.Cards;
using RudeusGreyrat.Characters;
using RudeusGreyrat.Relics;
using RudeusGreyrat.Systems;

namespace RudeusGreyrat.Events;

public abstract class RudeusEvent(int act, bool autoAdd = true) : CustomEventModel(autoAdd)
{
    protected Player Participant => Owner ?? throw new InvalidOperationException("Event needs a participant.");
    public override string CustomInitialPortraitPath => $"res://RudeusGreyrat/art/events/{Id.Entry["RUDEUSGREYRAT-".Length..].ToLowerInvariant()}.tres";

    public override bool IsAllowed(IRunState runState)
        => runState.CurrentActIndex == act && runState.Players.Any(player => player.Character is RudeusCharacter);

    protected sealed override IReadOnlyList<EventOption> GenerateInitialOptions()
        => Participant.Character is RudeusCharacter ? [.. Choices(), Leave()] : [Leave()];

    protected abstract IEnumerable<EventOption> Choices();

    protected EventOption Choose(string key, Func<Task> apply, bool available = true)
        => ChooseWhenCompleted(key, async () =>
        {
            await apply();
            return true;
        }, available);

    protected EventOption ChooseWhenCompleted(string key, Func<Task<bool>> apply, bool available)
        => new(this, available ? async () =>
        {
            if (await apply()) Finish(key);
        } : null, $"{Id.Entry}.pages.INITIAL.options.{key}");

    private EventOption Leave() => new(this, () =>
    {
        Finish("LEAVE");
        return Task.CompletedTask;
    }, $"{Id.Entry}.pages.INITIAL.options.LEAVE");

    private void Finish(string page) => SetEventFinished(PageDescription(page));

    protected Task PayGold(int amount) => PlayerCmd.LoseGold(amount, Participant, GoldLossType.Spent);
    protected Task PayMaxHp(int amount) => CreatureCommandCompatibility.LoseMaxHp(
        new BlockingPlayerChoiceContext(), Participant.Creature, amount);

    protected bool CanPayMaxHp(int amount) => Participant.Creature.MaxHp > amount;
    protected bool HasRelic<T>() where T : RelicModel => Participant.GetRelic<T>() is not null;

    protected async Task ReceiveCard<T>() where T : CardModel
        => CardCmd.PreviewCardPileAdd(await CardPileCmd.Add(Participant.RunState.CreateCard<T>(Participant), PileType.Deck));

    protected Task ReceiveRelic<T>() where T : RelicModel
        => RelicCmd.Obtain(ModelDb.Relic<T>().ToMutable(), Participant);

    protected async Task<CardModel?> PickFromDeck(Func<CardModel, bool> eligible)
    {
        var prompt = new LocString("card_selection", "RUDEUSGREYRAT_EVENT_DECK");
        return (await CardSelectCmd.FromDeckGeneric(Participant, new CardSelectorPrefs(prompt, 1), eligible)).FirstOrDefault();
    }
}

[CustomID("RUDEUSGREYRAT-ROXY_LESSON")]
public sealed class RoxyLesson() : RudeusEvent(0)
{
    protected override IEnumerable<EventOption> Choices()
    {
        yield return Choose("STUDY", async () =>
        {
            await PayGold(30);
            ResearchProgress.GrantPoints(Participant, 3);
        }, Participant.Gold >= 30);
        yield return Choose("PRACTICE", async () =>
        {
            await PayMaxHp(3);
            await ReceiveCard<ManaPulse>();
        }, CanPayMaxHp(3));
    }
}

[CustomID("RUDEUSGREYRAT-SYLPHY_TRAINING")]
public sealed class SylphyTraining() : RudeusEvent(0)
{
    protected override IEnumerable<EventOption> Choices()
    {
        yield return Choose("CAPACITY", async () =>
        {
            await PayMaxHp(4);
            ManaProgress.IncreaseCapacity(Participant, 2);
        }, CanPayMaxHp(4));
        yield return Choose("SILENT", async () =>
        {
            await PayGold(20);
            await ReceiveCard<SilentLesson>();
        }, Participant.Gold >= 20);
    }
}

[CustomID("RUDEUSGREYRAT-ERIS_TRAINING")]
public sealed class ErisTraining() : RudeusEvent(0)
{
    protected override IEnumerable<EventOption> Choices()
    {
        static bool CanTrain(CardModel card) => card.Type == CardType.Attack && card.IsUpgradable;
        yield return Choose("UPGRADE", async () =>
        {
            if (await PickFromDeck(CanTrain) is not { } card) return;
            await PayGold(25);
            CardCmd.Upgrade(card, CardPreviewStyle.EventLayout);
        }, Participant.Gold >= 25 && Participant.Deck.Cards.Any(CanTrain));
        yield return Choose("REMOVE", async () =>
        {
            if (await PickFromDeck(card => card.IsRemovable) is not { } card) return;
            await PayMaxHp(3);
            await CardPileCmd.RemoveFromDeck(card);
        }, CanPayMaxHp(3) && Participant.Deck.Cards.Any(card => card.IsRemovable));
    }
}

[CustomID("RUDEUSGREYRAT-UNIVERSITY_ARCHIVE")]
public sealed class UniversityArchive() : RudeusEvent(1)
{
    protected override IEnumerable<EventOption> Choices()
    {
        yield return Choose("RESEARCH", async () =>
        {
            await PayGold(40);
            ResearchProgress.GrantPoints(Participant, 4);
        }, Participant.Gold >= 40);
        yield return Choose("UNIFORM", async () =>
        {
            await PayMaxHp(5);
            await ReceiveRelic<UniversityUniform>();
        }, CanPayMaxHp(5) && !HasRelic<UniversityUniform>());
    }
}

[CustomID("RUDEUSGREYRAT-NANAHOSHI_EXPERIMENT")]
public sealed class NanahoshiExperiment() : RudeusEvent(1)
{
    protected override IEnumerable<EventOption> Choices()
    {
        yield return Choose("LIGHTNING", async () =>
        {
            if (ResearchProgress.TrySpendPoints(Participant, 2)) await ReceiveCard<Thunderbolt>();
        }, ResearchProgress.Points(Participant) >= 2);
        yield return Choose("CIRCLE", async () =>
        {
            await PayGold(35);
            await ReceiveRelic<NanahoshiCircle>();
        }, Participant.Gold >= 35 && !HasRelic<NanahoshiCircle>());
    }
}

[CustomID("RUDEUSGREYRAT-ZANOBA_WORKSHOP")]
public sealed class ZanobaWorkshop() : RudeusEvent(1)
{
    protected override IEnumerable<EventOption> Choices()
    {
        static bool CanClone(CardModel card) => card is StoneCannon or StoneCannonVariant;
        yield return Choose("CLONE", async () =>
        {
            if (await PickFromDeck(CanClone) is not { } card) return;
            await PayGold(30);
            var clone = Participant.RunState.CloneCard(card);
            CardCmd.PreviewCardPileAdd(await CardPileCmd.Add(clone, PileType.Deck));
        }, Participant.Gold >= 30 && Participant.Deck.Cards.Any(CanClone));
        yield return Choose("DOLL", async () =>
        {
            await PayMaxHp(5);
            await ReceiveRelic<ZanobaDoll>();
        }, CanPayMaxHp(5) && !HasRelic<ZanobaDoll>());
    }
}

[CustomID("RUDEUSGREYRAT-CLIFF_WORKBENCH")]
public sealed class CliffWorkbench() : RudeusEvent(2)
{
    protected override IEnumerable<EventOption> Choices()
    {
        yield return Choose("RESEARCH", async () =>
        {
            await PayMaxHp(5);
            await ReceiveRelic<CliffResearch>();
        }, CanPayMaxHp(5) && !HasRelic<CliffResearch>());
        yield return Choose("ARMOR", async () =>
        {
            await PayGold(45);
            await ReceiveCard<HeavyArmor>();
        }, Participant.Gold >= 45);
    }
}

