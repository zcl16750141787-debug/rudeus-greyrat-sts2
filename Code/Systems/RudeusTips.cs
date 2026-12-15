using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;

namespace RudeusGreyrat.Systems;

internal static class RudeusTips
{
    internal static IHoverTip Mana => Create("MANA");
    internal static IHoverTip Armor => Create("ARMOR_RULES");
    internal static IHoverTip Refinement => Create("REFINED");

    private static HoverTip Create(string key) => new(
        new LocString("static_hover_tips", $"RUDEUSGREYRAT-{key}.title"),
        new LocString("static_hover_tips", $"RUDEUSGREYRAT-{key}.description"));
}
