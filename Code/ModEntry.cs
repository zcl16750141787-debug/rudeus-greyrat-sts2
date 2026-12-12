using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;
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
        new Harmony("RudeusGreyrat").PatchAll(typeof(ModEntry).Assembly);
    }
}
