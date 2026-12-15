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
        const int panelWidth = 174;
        var display = new NAdditionalResourceDisplay(player, mana) { Size = new Vector2(panelWidth, 103) };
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
        count.OffsetBottom = -64;
        count.AddThemeFontSizeOverrideAll(27);
        count.AddThemeConstantOverride("outline_size", 5);
        count.AddThemeConstantOverride("shadow_offset_x", 1);
        count.AddThemeConstantOverride("shadow_offset_y", 1);

        Label AddStatusLine(string name, int top, Color color)
        {
            var label = new Label
            {
                Name = name,
                Position = new Vector2(6, top), Size = new Vector2(panelWidth - 12, 22),
                HorizontalAlignment = HorizontalAlignment.Center,
                MouseFilter = Control.MouseFilterEnum.Ignore
            };
            label.AddThemeColorOverride("font_color", color);
            label.AddThemeFontSizeOverride("font_size", 17);
            display.AddChild(label);
            return label;
        }

        var recovery = AddStatusLine("RecoveryLabel", 33, new Color("a4e1de"));
        var upkeep = AddStatusLine("ArmorUpkeepLabel", 55, new Color("f5d3a2"));
        var element = AddStatusLine("LastElementLabel", 77, new Color("d9e6fb"));
        void RefreshRecovery()
        {
            var text = new LocString("static_hover_tips", "RUDEUSGREYRAT-MANA.recovery");
            text.Add("Recovery", ManaProgress.RecoveryPerTurn(player, mana.Amount));
            recovery.Text = text.GetFormattedText();
        }
        display.DisplayAmountChanged += (_, _) => RefreshRecovery();
        RefreshRecovery();

        (MagicArmorPower? Armor, int Upkeep, SpellElement Element)? last = null;
        void RefreshStatus()
        {
            var armor = player.Creature.Powers.OfType<MagicArmorPower>().FirstOrDefault();
            var next = (Armor: armor, Upkeep: armor?.Upkeep(player) ?? 0, Element: ElementalReactions.LastElement(player));
            if (last == next) return;
            last = next;

            var armorText = new LocString("static_hover_tips", armor switch
            {
                HeavyArmorPower => "RUDEUSGREYRAT-HUD.heavy_upkeep",
                LightArmorPower => "RUDEUSGREYRAT-HUD.light_upkeep",
                _ => "RUDEUSGREYRAT-HUD.no_armor"
            });
            if (armor is not null) armorText.Add("Upkeep", next.Upkeep);
            upkeep.Text = armorText.GetFormattedText();

            var elementText = new LocString("static_hover_tips", "RUDEUSGREYRAT-HUD.element");
            elementText.Add("Element", new LocString("static_hover_tips", $"RUDEUSGREYRAT-ELEMENT.{next.Element}").GetFormattedText());
            element.Text = elementText.GetFormattedText();
        }

        // Follow the current combat state even when an armor is removed outside its own turn hook.
        var refresh = new Godot.Timer { WaitTime = 0.1, Autostart = true };
        refresh.Timeout += RefreshStatus;
        display.AddChild(refresh);
        RefreshStatus();
        return display;
    }
}
