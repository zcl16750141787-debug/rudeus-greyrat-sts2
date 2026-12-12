using HarmonyLib;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using RudeusGreyrat.Events;

namespace RudeusGreyrat.Patches;

[HarmonyPatch(typeof(Hook), nameof(Hook.ModifyNextEvent))]
internal static class DiaryEventSelectionPatch
{
    private static void Postfix(IRunState runState, ref EventModel __result)
    {
        if (runState is not RunState { CurrentActIndex: 2 } run) return;
        var echo = ModelDb.Event<OldRudeusEcho>();
        if (!run.VisitedEventIds.Contains(echo.Id) && echo.IsAllowed(run)) __result = echo;
    }
}
