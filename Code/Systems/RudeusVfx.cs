using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.TestSupport;

namespace RudeusGreyrat.Systems;

internal static class RudeusVfx
{
    private static PackedScene? scene;

    public static void Play(Creature target, string effect)
    {
        if (TestMode.IsOn || target.IsDead || target.GetCreatureNode() is not { } creature
            || target.GetVfxContainer() is not { } container) return;

        scene ??= ResourceLoader.Load<PackedScene>("res://RudeusGreyrat/scenes/spell-effect.tscn");
        var visual = scene.Instantiate<Node2D>();
        visual.Name = $"RudeusFx-{effect}";
        visual.Set("effect", effect);
        container.AddChildSafely(visual);
        visual.GlobalPosition = creature.VfxSpawnPosition;
    }
}
