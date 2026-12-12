using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Events;
using RudeusGreyrat.Events;

namespace RudeusGreyrat.Patches;

[HarmonyPatch(typeof(NEventLayout), nameof(NEventLayout.SetEvent))]
internal static class EventPortraitLayoutPatch
{
    private static void Postfix(NEventLayout __instance, EventModel eventModel)
    {
        if (eventModel is not RudeusEvent || __instance.HasNode("RudeusEventBackdrop")
            || __instance.GetNodeOrNull<TextureRect>("%Portrait") is not { } portrait) return;

        var backdrop = new TextureRect
        {
            Name = "RudeusEventBackdrop",
            MouseFilter = Control.MouseFilterEnum.Ignore,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            Texture = new GradientTexture2D
            {
                Gradient = new Gradient { Colors = [new Color("2c4548"), new Color("111c25")] },
                FillTo = new Vector2(0.85f, 0.65f)
            }
        };
        __instance.AddChild(backdrop);
        backdrop.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        __instance.MoveChild(backdrop, 0);

        portrait.AnchorLeft = 0.065f;
        portrait.AnchorRight = 0.445f;
        portrait.AnchorTop = 0.285f;
        portrait.AnchorBottom = 0.285f;
        portrait.OffsetLeft = portrait.OffsetRight = portrait.OffsetTop = 0;
        portrait.OffsetBottom = 0;
        portrait.ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize;
        portrait.StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered;
        void SizeToArtwork()
        {
            if (portrait.Texture is { } texture && texture.GetWidth() > 0)
                portrait.OffsetBottom = portrait.Size.X * texture.GetHeight() / texture.GetWidth();
        }
        __instance.Resized += SizeToArtwork;
        SizeToArtwork();
    }
}
