using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using RudeusGreyrat.Systems;

namespace RudeusGreyrat.Cards;

[CustomID("RUDEUSGREYRAT-BOG_SPREAD")]
public sealed class BogSpread() : CatalogCard(2, 3, CardType.Skill, TargetType.AllEnemies, CardRarity.Uncommon,
    SpellElement.Earth, [CardKeyword.Exhaust],
        new SpellEffect(EffectKind.Mud, 1, 0),
        new SpellEffect(EffectKind.Weak, 1, 1));

[CustomID("RUDEUSGREYRAT-FROST_NOVA")]
public sealed class FrostNova() : CatalogCard(2, 4, CardType.Attack, TargetType.AllEnemies, CardRarity.Uncommon,
    SpellElement.Ice, [CardKeyword.Exhaust],
        new SpellEffect(EffectKind.Hit, 5, 2),
        new SpellEffect(EffectKind.Frozen, 1, 0));

[CustomID("RUDEUSGREYRAT-DENSE_FOG")]
public sealed class DenseFog() : CatalogCard(1, 2, CardType.Skill, TargetType.AllEnemies, CardRarity.Uncommon,
    SpellElement.Water, [],
        new SpellEffect(EffectKind.Weak, 1, 1),
        new SpellEffect(EffectKind.Block, 4, 2));

[CustomID("RUDEUSGREYRAT-ICE_LANCE")]
public sealed class IceLance() : CatalogCard(1, 2, CardType.Attack, TargetType.AnyEnemy, CardRarity.Common,
    SpellElement.Ice, [],
        new SpellEffect(EffectKind.Hit, 7, 2),
        new SpellEffect(EffectKind.Pierce, 3, 1, EffectRule.Frozen));

[CustomID("RUDEUSGREYRAT-SILT_BINDING")]
public sealed class SiltBinding() : CatalogCard(1, 2, CardType.Skill, TargetType.AnyEnemy, CardRarity.Common,
    SpellElement.Earth, [],
        new SpellEffect(EffectKind.Mud, 1, 0),
        new SpellEffect(EffectKind.Block, 4, 3));

[CustomID("RUDEUSGREYRAT-COLD_SNAP")]
public sealed class ColdSnap() : CatalogCard(0, 3, CardType.Skill, TargetType.AnyEnemy, CardRarity.Uncommon,
    SpellElement.Ice, [CardKeyword.Exhaust],
        new SpellEffect(EffectKind.Frozen, 1, 0),
        new SpellEffect(EffectKind.Draw, 1, 1, EffectRule.Frozen));

[CustomID("RUDEUSGREYRAT-DRAG_DOWN")]
public sealed class DragDown() : CatalogCard(1, 2, CardType.Attack, TargetType.AnyEnemy, CardRarity.Uncommon,
    SpellElement.Water, [],
        new SpellEffect(EffectKind.Weak, 2, 1),
        new SpellEffect(EffectKind.Hit, 6, 2, EffectRule.Weak));

[CustomID("RUDEUSGREYRAT-GRAVITY_FIELD")]
public sealed class GravityField() : CatalogCard(2, 5, CardType.Attack, TargetType.AllEnemies, CardRarity.Rare,
    SpellElement.Earth, [],
        new SpellEffect(EffectKind.Hit, 9, 3),
        new SpellEffect(EffectKind.Weak, 2, 0),
        new SpellEffect(EffectKind.Block, 5, 2));
