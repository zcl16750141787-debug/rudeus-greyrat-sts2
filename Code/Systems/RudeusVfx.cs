using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.TestSupport;
using RudeusGreyrat.Cards;

namespace RudeusGreyrat.Systems;

internal static class RudeusVfx
{
    private static PackedScene? scene;

    public static string CardEffect(RudeusCard? card) => card switch
    {
        WaterBall => "water-ball",
        EarthWall => "earth-wall",
        StoneCannon => "stone-cannon",
        SpiralStoneCannon => "stone-spiral",
        ManaCirculation => "mana-circulation",
        WaterArrow => "water-arrow",
        Fireball => "fireball",
        EarthSpear => "earth-spear",
        WindBlade => "wind-blade",
        ManaFocus => "mana-focus",
        BasicHealing => "basic-healing",
        VolleyWaterBall => "water-volley",
        VeilWaterBall => "water-veil",
        EfficientWaterBall => "water-efficient",
        IceBlade => "ice-blade",
        PiercingStoneCannon => "stone-piercing",
        ExplosiveStoneCannon => "stone-explosive",
        HighSpeedStoneCannon => "stone-fast",
        Shock => "shock",
        Thundercloud => "thundercloud",
        Thunderbolt => "thunderbolt",
        WhiteFlameFireball => "fire-white",
        EmberFireball => "fire-ember",
        QuickcastFireball => "fire-quick",
        ExtremeStoneCannon => "stone-extreme",
        DisruptMagic => "disrupt",
        BogSpread => "bog",
        DenseFog => "fog",
        IceLance => "ice-lance",
        FrostNova => "nova",
        GravityField => "gravity",
        FlameFan => "flame-fan",
        WaterSpout => "water-spout",
        PressureFront => "pressure-front",
        ArcBridge => "arc-bridge",
        StormMatrix => "storm-matrix",
        GravelBurst => "gravel-burst",
        AbrasiveShell => "abrasive-shell",
        FaultLine => "fault-line",
        FaultDriver => "fault-driver",
        UltimateGravity => "ultimate-gravity",
        WaterCurtain => "water-curtain",
        IceRamp => "ice-ramp",
        SiltBinding => "silt-binding",
        ColdSnap => "cold-snap",
        DragDown => "drag-down",
        ThermalTransfer => "thermal-transfer",
        GaleRelay => "gale-relay",
        CarvedProjectile => "carved-projectile",
        RockDeflector => "rock-deflector",
        FragmentHarvest => "fragment-harvest",
        Floodgate => "floodgate",
        ManaPulse => "mana-pulse",
        ManaRicochet => "mana-ricochet",
        OverflowGuard => "overflow-guard",
        ManaWell => "mana-well",
        EmergencyReserve => "emergency-reserve",
        QuietOpening => "quiet-opening",
        BreathBetween => "breath-between",
        CadenceBlade => "cadence-blade",
        UnspokenSurge => "unspoken-surge",
        ForesightEye => "foresight-eye",
        VisionsAfterimage => "visions-afterimage",
        ForesightCounter => "foresight-counter",
        Anticipate => "anticipate",
        EyeGuard => "eye-guard",
        ManaExpansion => "mana-expansion",
        CapacityTrial => "capacity-trial",
        ChantlessTalent => "chantless-talent",
        SilentLesson => "silent-lesson",
        ReserveTheWord => "reserve-the-word",
        TimeReversal => "time-reversal",
        ReverseFate => "reverse-fate",
        FutureKnowledge => "future-knowledge",
        OpenSequence => "open-sequence",
        ChooseTheOpening => "choose-the-opening",
        ThreadTheNeedle => "thread-the-needle",
        BloodToMana => "blood-to-mana",
        ForbiddenMana => "forbidden-mana",
        SeverTheChant => "sever-the-chant",
        TrajectoryStudy => "trajectory-study",
        MagicStudy => "magic-study",
        EndlessResearch => "endless-research",
        FieldHarness => "field-harness",
        TunedServo => "tuned-servo",
        ArmorBrace => "armor-brace",
        SealJoints => "seal-joints",
        TungstenDrive => "tungsten-drive",
        ManualVent => "manual-vent",
        _ => ""
    };

    public static void PrepareCast(Creature caster, RudeusCard? card, Creature? target, bool area,
        bool enhanced = false, int spiralSegments = 0)
    {
        var element = card?.Element ?? SpellElement.None;
        if (TestMode.IsOn || caster.GetCreatureNode() is not { } node) return;
        var rig = node.Visuals.GetNodeOrNull<Node2D>("RudeusRig");
        if (rig?.HasMethod("prepare_cast") != true) return;
        SyncSound(rig);

        // Keep only coordinates. A lethal spell can remove the target before its trail fades.
        List<Vector2> destinations = [];
        if (element != SpellElement.None || card is DisruptMagic or ForesightCounter or ThreadTheNeedle or TungstenDrive)
        {
            if (area && caster.CombatState is { } combat)
            {
                foreach (var foe in combat.HittableEnemies)
                    if (foe.GetCreatureNode() is { } enemy)
                        destinations.Add(card is BogSpread or DenseFog or FrostNova or GravityField or UltimateGravity or FaultLine
                            or Floodgate or UnspokenSurge
                            ? new Vector2(enemy.VfxSpawnPosition.X, enemy.Visuals.GlobalPosition.Y)
                            : enemy.VfxSpawnPosition);
            }
            else if (target is { IsEnemy: true } && target.GetCreatureNode() is { } enemy)
                destinations.Add(card is FaultDriver or DragDown or SiltBinding
                    ? new Vector2(enemy.VfxSpawnPosition.X, enemy.Visuals.GlobalPosition.Y)
                    : enemy.VfxSpawnPosition);
        }
        rig.Call("prepare_cast", element == SpellElement.None ? "" : element.ToString(),
            Variant.From(destinations.ToArray()), CardEffect(card), enhanced, spiralSegments);
    }

    internal static void SpiralImpact(Creature caster, bool final)
    {
        if (TestMode.IsOn || caster.GetCreatureNode() is not { } node) return;
        var rig = node.Visuals.GetNodeOrNull<Node2D>("RudeusRig");
        if (rig?.HasMethod("spiral_impact") == true)
            rig.Call("spiral_impact", final);
    }

    internal static void SyncSound(Node? rig)
    {
        if (rig is null) return;
        var settings = SaveManager.Instance.SettingsSave;
        rig.Set("sound_level", new Vector2(settings.VolumeMaster, settings.VolumeSfx));
    }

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
