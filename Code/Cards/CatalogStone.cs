using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using RudeusGreyrat.Systems;

namespace RudeusGreyrat.Cards;

[CustomID("RUDEUSGREYRAT-GRAVEL_BURST")]
public sealed class GravelBurst() : CatalogCard(1, 2, CardType.Attack, TargetType.AnyEnemy, CardRarity.Common,
    SpellElement.Earth, [],
        new SpellEffect(EffectKind.DoubleHit, 5, 1));

[CustomID("RUDEUSGREYRAT-FAULT_LINE")]
public sealed class FaultLine() : CatalogCard(2, 4, CardType.Attack, TargetType.AllEnemies, CardRarity.Uncommon,
    SpellElement.Earth, [],
        new SpellEffect(EffectKind.Hit, 8, 3),
        new SpellEffect(EffectKind.Scorch, 1, 1, EffectRule.Mixed));

[CustomID("RUDEUSGREYRAT-ABRASIVE_SHELL")]
public sealed class AbrasiveShell() : CatalogCard(1, 2, CardType.Attack, TargetType.AnyEnemy, CardRarity.Common,
    SpellElement.Earth, [],
        new SpellEffect(EffectKind.Hit, 6, 2),
        new SpellEffect(EffectKind.Vulnerable, 1, When: EffectRule.Unblocked),
        new SpellEffect(EffectKind.Vulnerable, 1, 1, EffectRule.Blocked));

[CustomID("RUDEUSGREYRAT-CARVED_PROJECTILE")]
public sealed class CarvedProjectile() : CatalogCard(1, 3, CardType.Attack, TargetType.AnyEnemy, CardRarity.Uncommon,
    SpellElement.Earth, [],
        new SpellEffect(EffectKind.Hit, 8, 2),
        new SpellEffect(EffectKind.Pierce, 4, 2, EffectRule.Refined));

[CustomID("RUDEUSGREYRAT-ROCK_DEFLECTOR")]
public sealed class RockDeflector() : CatalogCard(1, 1, CardType.Attack, TargetType.AnyEnemy, CardRarity.Common,
    SpellElement.Earth, [],
        new SpellEffect(EffectKind.Hit, 5, 2),
        new SpellEffect(EffectKind.Block, 4, 1),
        new SpellEffect(EffectKind.Block, 3, 1, EffectRule.Blocked));

[CustomID("RUDEUSGREYRAT-FAULT_DRIVER")]
public sealed class FaultDriver() : CatalogCard(2, 5, CardType.Attack, TargetType.AnyEnemy, CardRarity.Rare,
    SpellElement.Earth, [],
        new SpellEffect(EffectKind.Pierce, 15, 4),
        new SpellEffect(EffectKind.Weak, 2, 0, EffectRule.Refined));

[CustomID("RUDEUSGREYRAT-TRAJECTORY_STUDY")]
public sealed class TrajectoryStudy() : CatalogCard(0, 0, CardType.Skill, TargetType.Self, CardRarity.Uncommon,
    SpellElement.None, [CardKeyword.Exhaust],
        new SpellEffect(EffectKind.Draw, 2, 1),
        new SpellEffect(EffectKind.Restore, 3, 1, EffectRule.Refined));

[CustomID("RUDEUSGREYRAT-FRAGMENT_HARVEST")]
public sealed class FragmentHarvest() : CatalogCard(1, 0, CardType.Attack, TargetType.AnyEnemy, CardRarity.Uncommon,
    SpellElement.Earth, [],
        new SpellEffect(EffectKind.Hit, 5, 2),
        new SpellEffect(EffectKind.Restore, 3, 1, EffectRule.Blocked));
