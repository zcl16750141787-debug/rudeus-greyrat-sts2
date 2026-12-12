using BaseLib.Abstracts;
using BaseLib.BaseLibScenes;
using BaseLib.Extensions;
using BaseLib.Patches.UI;
using Godot;
using MegaCrit.Sts2.addons.mega_text;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Localization;
using RudeusGreyrat.Characters;

namespace RudeusGreyrat.Systems;

internal static class ManaHud
{
    public static void Register<T>() where T : CustomResource, new()
    {
        ExtraCombatUi.RegisterCombatUiElement(static (ui, player, _) =>
        {
            if (player.Character is not RudeusCharacter
                || !CustomResources<T>.TryGet(player.PlayerCombatState, out var resource)
                || resource is not ManaResource mana) return null;

            var display = Create(player, mana);
            ui.AddChild(display);
            return display;
        }, ExtraCombatUi.CombatUiPositioning.Left);

        var getDisplay = ExtraCardUi.RegisterCreateCardUiElement(ExtraCardUi.CardUiPositioning.AroundCost,
            _ => new NAdditionalCostDisplay("RUDEUSGREYRAT-MANA", ManaResource.Icon, ManaResource.Ink),
            (card, model, display) =>
            {
                if (model is null || CustomResources<T>.Cost(model) is not { } cost) return false;
                display.UpdateCostVisual(card, cost, PileType.None);
                return true;
            });
        CustomResources<T>.UpdateCostVisuals += (card, cost, pile) =>
            getDisplay(card).UpdateCostVisual(card, cost, pile);
    }

    private static NAdditionalResourceDisplay Create(Player player, ManaResource mana)
    {
        var display = new NAdditionalResourceDisplay(player, mana) { Size = new Vector2(146, 58) };
        var style = new StyleBoxFlat { BgColor = new Color("152c35ed"), BorderColor = new Color("60c3ce") };
        style.SetBorderWidthAll(2);
        style.SetCornerRadiusAll(10);
        var panel = new Panel { Name = "Backing", MouseFilter = Control.MouseFilterEnum.Ignore };
        panel.AddThemeStyleboxOverride("panel", style);
        display.AddChild(panel);
        display.MoveChild(panel, 0);
        panel.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);

        var symbol = new TextureRect
        {
            Name = "ManaSymbol",
            Position = new Vector2(7, 5), Size = new Vector2(36, 36),
            Texture = ResourceLoader.Load<Texture2D>(ManaResource.Icon),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        display.AddChild(symbol);

        var count = display.GetNode<MegaRichTextLabel>("CountLabel");
        count.OffsetLeft = 47;
        count.OffsetRight = -8;
        count.OffsetBottom = -19;
        count.AddThemeFontSizeOverrideAll(27);
        count.AddThemeConstantOverride("outline_size", 5);
        count.AddThemeConstantOverride("shadow_offset_x", 1);
        count.AddThemeConstantOverride("shadow_offset_y", 1);

        var recovery = new Label
        {
            Name = "RecoveryLabel",
            Position = new Vector2(5, 35), Size = new Vector2(136, 19),
            HorizontalAlignment = HorizontalAlignment.Center,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        recovery.AddThemeColorOverride("font_color", new Color("a4e1de"));
        recovery.AddThemeFontSizeOverride("font_size", 14);
        display.AddChild(recovery);
        void RefreshRecovery()
        {
            var text = new LocString("static_hover_tips", "RUDEUSGREYRAT-MANA.recovery");
            text.Add("Recovery", ManaProgress.RecoveryPerTurn(player, mana.Amount));
            recovery.Text = text.GetFormattedText();
        }
        display.DisplayAmountChanged += (_, _) => RefreshRecovery();
        RefreshRecovery();
        return display;
    }
}
