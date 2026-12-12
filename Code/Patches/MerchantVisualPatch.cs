using System.Reflection;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;

namespace RudeusGreyrat.Patches;

[HarmonyPatch]
internal static class MerchantVisualPatch
{
    private static IEnumerable<MethodBase> TargetMethods() => [
        AccessTools.Method(typeof(NMerchantCharacter), nameof(NMerchantCharacter._Ready)),
        AccessTools.Method(typeof(NMerchantCharacter), nameof(NMerchantCharacter.PlayAnimation)),
    ];

    // 静态 2D 立绘无需进入原版的 Spine 初始化或动画流程。
    private static bool Prefix(NMerchantCharacter __instance) =>
        __instance.FindChild("RudeusShopVisuals", recursive: true, owned: false) is not Sprite2D;
}
