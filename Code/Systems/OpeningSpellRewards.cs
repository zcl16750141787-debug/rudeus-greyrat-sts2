using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;
using RudeusGreyrat.Cards;
using RudeusGreyrat.Characters;

namespace RudeusGreyrat.Systems;

public sealed class OpeningSpellRewards() : CustomSingletonModel(HookType.Run)
{
    public override bool TryModifyCardRewardOptions(Player player, List<CardCreationResult> rewards,
        CardCreationOptions options)
    {
        var run = player.RunState;
        if (player.Character is not RudeusCharacter || run.CurrentActIndex != 0
            || run.BaseRoom is not CombatRoom { RoomType: RoomType.Monster }
            || options.Source != CardCreationSource.Encounter || options.RarityOdds != CardRarityOddsType.RegularEncounter
            || !options.CardPools.Contains(player.Character.CardPool)) return false;

        // The room history already includes the battle that generated this reward.
        var fight = run.MapPointHistory[0].Count(entry => entry.Rooms.FirstOrDefault()?.RoomType == RoomType.Monster);
        CardModel? featured = fight switch
        {
            1 => ModelDb.Card<PressureFront>(),
            2 => ModelDb.Card<VolleyWaterBall>(),
            3 => ModelDb.Card<BasicHealing>(),
            5 => ModelDb.Card<GaleRelay>(),
            _ => null
        };
        if (featured is null || options.CardPoolFilter?.Invoke(featured) == false
            || rewards.Any(option => option.Card.Id == featured.Id)) return false;

        var slot = rewards.FindLastIndex(option => !option.HasBeenModified && option.Card is RudeusCard
            { Rarity: CardRarity.Common, IsMutable: true, IsUpgraded: false, Pile: null });
        if (slot < 0)
        {
            if (fight < 3 || rewards.Count == 0) return false;
            rewards.Add(new CardCreationResult(run.CreateCard(featured, player)));
            return true;
        }

        var original = rewards[slot].Card;
        rewards[slot] = new CardCreationResult(run.CreateCard(featured, player));
        run.RemoveCard(original);
        return true;
    }
}
