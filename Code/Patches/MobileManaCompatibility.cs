using BaseLib.Abstracts;
using BaseLib.Utils.Patching;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using RudeusGreyrat.Characters;
using RudeusGreyrat.Systems;

namespace RudeusGreyrat.Patches;

internal static class MobileManaCompatibility
{
    private static Func<CardModel, Task>? spendMana;

    internal static void Apply(Harmony harmony)
    {
        var asyncPatch = typeof(AsyncMethodCall).GetMethod(nameof(AsyncMethodCall.Create));
        var disabled = asyncPatch is not null && Harmony.GetPatchInfo(asyncPatch)?.Prefixes.Any(patch =>
            patch.PatchMethod.DeclaringType?.FullName == "STS2Mobile.Patches.BaseLibCompatPatches"
            && patch.PatchMethod.Name == "AsyncMethodCallCreatePrefix") == true;
        if (!disabled) return;

        // The mobile launcher skips BaseLib's changes to the two async state machines.
        var spend = AccessTools.DeclaredMethod(typeof(CardModel), nameof(CardModel.SpendResources), Type.EmptyTypes);
        var reset = AccessTools.DeclaredMethod(typeof(Hook), nameof(Hook.AfterEnergyReset), [typeof(ICombatState), typeof(Player)]);
        var baseLibSpend = AccessTools.DeclaredMethod(typeof(CustomResources<ManaResource>), "Spend", [typeof(CardModel)]);
        if (spend?.ReturnType != typeof(Task<(int, int)>) || reset is null || baseLibSpend?.ReturnType != typeof(Task))
        {
            Log.Warn("[RudeusGreyrat] Mobile mana compatibility could not identify the resource hooks.");
            return;
        }

        spendMana = baseLibSpend.CreateDelegate<Func<CardModel, Task>>();
        harmony.Patch(spend, postfix: new HarmonyMethod(typeof(MobileManaCompatibility), nameof(SpendAfterBaseResources)));
        harmony.Patch(reset, prefix: new HarmonyMethod(typeof(MobileManaCompatibility), nameof(RecoverBeforeEnergyResetHooks)));
        Log.Info("[RudeusGreyrat] Mobile mana compatibility is active.");
    }

    private static void SpendAfterBaseResources(CardModel __instance, ref Task<(int, int)> __result)
    {
        if (__instance.Owner.Character is RudeusCharacter && CustomResources<ManaResource>.Cost(__instance) is not null)
            __result = FinishSpending(__result, __instance);
    }

    private static async Task<(int, int)> FinishSpending(Task<(int, int)> normalSpend, CardModel card)
    {
        var spent = await normalSpend;
        await spendMana!(card);
        return spent;
    }

    private static void RecoverBeforeEnergyResetHooks(ICombatState __0, Player __1)
    {
        if (__1.Character is RudeusCharacter && __1.PlayerCombatState is { } combat
            && CustomResources<ManaResource>.TryGet(combat, out var mana))
            mana.StartOfTurnReset(combat, __0);
    }
}
