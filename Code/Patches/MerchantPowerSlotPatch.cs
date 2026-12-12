using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Models;
using RudeusGreyrat.Characters;

namespace RudeusGreyrat.Patches;

[HarmonyPatch(typeof(CardFactory), nameof(CardFactory.CreateForMerchant),
    [typeof(Player), typeof(IEnumerable<CardModel>), typeof(CardType)])]
internal static class MerchantPowerSlotPatch
{
    private static void Prefix(Player player, IEnumerable<CardModel> options, ref CardType type)
    {
        if (type != CardType.Power || player.Character is not RudeusCharacter) return;

        var stock = options.Where(card => card.Rarity is CardRarity.Common or CardRarity.Uncommon or CardRarity.Rare);
        if (stock.Any(card => card.Type == CardType.Power)) return;

        // 原版商人固定请求一个能力槽。卡池尚无能力牌时，用剩余的普通可售牌补位。
        if (stock.Any(card => card.Type == CardType.Skill)) type = CardType.Skill;
        else if (stock.Any(card => card.Type == CardType.Attack)) type = CardType.Attack;
    }
}
