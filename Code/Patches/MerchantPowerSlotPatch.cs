using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Models;
using RudeusGreyrat.Characters;

namespace RudeusGreyrat.Patches;

[HarmonyPatch]
internal static class MerchantPowerSlotPatch
{
    private static bool Prepare() => TargetMethod() is not null;

    private static MethodBase? TargetMethod()
        => typeof(CardFactory).GetMethod(nameof(CardFactory.CreateForMerchant),
                [typeof(Player), typeof(IEnumerable<CardModel>), typeof(IEnumerable<CardModel>), typeof(CardType)])
            ?? typeof(CardFactory).GetMethod(nameof(CardFactory.CreateForMerchant),
                [typeof(Player), typeof(IEnumerable<CardModel>), typeof(CardType)]);

    private static void Prefix(object[] __args)
    {
        if (__args[^1] is not CardType.Power || __args[0] is not Player { Character: RudeusCharacter }
            || __args[1] is not IEnumerable<CardModel> options) return;

        if (__args.Length == 4 && __args[2] is IEnumerable<CardModel> blacklist) options = options.Except(blacklist);

        var stock = options.Where(card => card.Rarity is CardRarity.Common or CardRarity.Uncommon or CardRarity.Rare);
        if (stock.Any(card => card.Type == CardType.Power)) return;

        // 原版商人固定请求一个能力槽。卡池尚无能力牌时，用剩余的普通可售牌补位。
        if (stock.Any(card => card.Type == CardType.Skill)) __args[^1] = CardType.Skill;
        else if (stock.Any(card => card.Type == CardType.Attack)) __args[^1] = CardType.Attack;
    }
}
