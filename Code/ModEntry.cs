using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;
using RudeusGreyrat.Patches;
using RudeusGreyrat.Systems;

namespace RudeusGreyrat;

[ModInitializer(nameof(Initialize))]
public static class ModEntry
{
    public static void Initialize()
    {
        ManaProgress.Initialize();
        SpellResearch.Initialize();
        ResearchProgress.Initialize();
        ForbiddenDiaryProgress.Initialize();
        var harmony = new Harmony("RudeusGreyrat");
        harmony.PatchAll(typeof(ModEntry).Assembly);
        MobileManaCompatibility.Apply(harmony);
    }
}
