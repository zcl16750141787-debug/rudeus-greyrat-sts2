using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using RudeusGreyrat.Systems;

namespace RudeusGreyrat.Cards;

[CustomID("RUDEUSGREYRAT-WATER_CURTAIN")]
public sealed class WaterCurtain() : CatalogCard(1, 1, CardType.Skill, TargetType.Self, CardRarity.Common,
    SpellElement.Water, [],
        new SpellEffect(EffectKind.Block, 6, 2),
        new SpellEffect(EffectKind.Draw, 1, 0, EffectRule.Mixed));

[CustomID("RUDEUSGREYRAT-FLAME_FAN")]
public sealed class FlameFan() : CatalogCard(1, 2, CardType.Attack, TargetType.AnyEnemy, CardRarity.Common,
    SpellElement.Fire, [],
        new SpellEffect(EffectKind.Hit, 6, 2),
        new SpellEffect(EffectKind.Scorch, 2, 1));

[CustomID("RUDEUSGREYRAT-PRESSURE_FRONT")]
public sealed class PressureFront() : CatalogCard(1, 2, CardType.Attack, TargetType.AllEnemies, CardRarity.Common,
    SpellElement.Wind, [],
        new SpellEffect(EffectKind.Hit, 4, 2),
        new SpellEffect(EffectKind.Vulnerable, 1, 0, EffectRule.Mixed));

[CustomID("RUDEUSGREYRAT-WATER_SPOUT")]
public sealed class WaterSpout() : CatalogCard(1, 2, CardType.Attack, TargetType.AnyEnemy, CardRarity.Common,
    SpellElement.Water, [],
        new SpellEffect(EffectKind.Hit, 8, 3),
        new SpellEffect(EffectKind.Soaked, 1, 1),
        new SpellEffect(EffectKind.Block, 3, 0, EffectRule.Soaked));

[CustomID("RUDEUSGREYRAT-ARC_BRIDGE")]
public sealed class ArcBridge() : CatalogCard(1, 2, CardType.Attack, TargetType.AnyEnemy, CardRarity.Uncommon,
    SpellElement.Lightning, [],
        new SpellEffect(EffectKind.DoubleHit, 4, 1),
        new SpellEffect(EffectKind.Conductive, 1, 0, EffectRule.Soaked));

[CustomID("RUDEUSGREYRAT-ICE_RAMP")]
public sealed class IceRamp() : CatalogCard(1, 2, CardType.Skill, TargetType.Self, CardRarity.Common,
    SpellElement.Ice, [],
        new SpellEffect(EffectKind.Block, 8, 3),
        new SpellEffect(EffectKind.Restore, 2, 0, EffectRule.Mixed));

[CustomID("RUDEUSGREYRAT-THERMAL_TRANSFER")]
public sealed class ThermalTransfer() : CatalogCard(1, 2, CardType.Skill, TargetType.AnyEnemy, CardRarity.Uncommon,
    SpellElement.Fire, [],
        new SpellEffect(EffectKind.Scorch, 3, 1),
        new SpellEffect(EffectKind.Draw, 2, 0, EffectRule.Mixed));

[CustomID("RUDEUSGREYRAT-GALE_RELAY")]
public sealed class GaleRelay() : CatalogCard(0, 2, CardType.Skill, TargetType.Self, CardRarity.Uncommon,
    SpellElement.Wind, [CardKeyword.Exhaust],
        new SpellEffect(EffectKind.Draw, 1, 1),
        new SpellEffect(EffectKind.Energy, 1));

[CustomID("RUDEUSGREYRAT-STORM_MATRIX")]
public sealed class StormMatrix() : CatalogCard(2, 5, CardType.Attack, TargetType.AllEnemies, CardRarity.Rare,
    SpellElement.Lightning, [],
        new SpellEffect(EffectKind.DoubleHit, 5, 1),
        new SpellEffect(EffectKind.Conductive, 1, 0));

[CustomID("RUDEUSGREYRAT-ENDLESS_RESEARCH")]
public sealed class EndlessResearch() : CatalogCard(1, 0, CardType.Skill, TargetType.Self, CardRarity.Event,
    SpellElement.None, [CardKeyword.Exhaust],
        new SpellEffect(EffectKind.Draw, 3, 1),
        new SpellEffect(EffectKind.Restore, 5, 2),
        new SpellEffect(EffectKind.Chantless, 2, 0));
