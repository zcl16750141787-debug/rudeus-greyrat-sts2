using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using RudeusGreyrat.Systems;

namespace RudeusGreyrat.Cards;

[CustomID("RUDEUSGREYRAT-ARMOR_BRACE")]
public sealed class ArmorBrace() : CatalogCard(1, 0, CardType.Skill, TargetType.Self, CardRarity.Common,
    SpellElement.None, [],
        new SpellEffect(EffectKind.Block, 5, 2),
        new SpellEffect(EffectKind.Block, 5, 2, EffectRule.Armored));

[CustomID("RUDEUSGREYRAT-TUNED_SERVO")]
public sealed class TunedServo() : CatalogCard(0, 1, CardType.Skill, TargetType.Self, CardRarity.Uncommon,
    SpellElement.None, [],
        new SpellEffect(EffectKind.Block, 3, 1),
        new SpellEffect(EffectKind.Draw, 2, 1, EffectRule.Light));

[CustomID("RUDEUSGREYRAT-TUNGSTEN_DRIVE")]
public sealed class TungstenDrive() : CatalogCard(1, 2, CardType.Attack, TargetType.AnyEnemy, CardRarity.Uncommon,
    SpellElement.None, [],
        new SpellEffect(EffectKind.Hit, 7, 2),
        new SpellEffect(EffectKind.DoubleHit, 5, 1, EffectRule.Heavy));

[CustomID("RUDEUSGREYRAT-SEAL_JOINTS")]
public sealed class SealJoints() : CatalogCard(1, 1, CardType.Skill, TargetType.Self, CardRarity.Uncommon,
    SpellElement.None, [CardKeyword.Exhaust],
        new SpellEffect(EffectKind.Block, 6, 2),
        new SpellEffect(EffectKind.Dexterity, 2, 1, EffectRule.Armored));

[CustomID("RUDEUSGREYRAT-MANUAL_VENT")]
public sealed class ManualVent() : CatalogCard(0, 0, CardType.Skill, TargetType.Self, CardRarity.Uncommon,
    SpellElement.None, [CardKeyword.Exhaust],
        new SpellEffect(EffectKind.Block, 3, 1),
        new SpellEffect(EffectKind.Restore, 8, 2, EffectRule.Armored),
        new SpellEffect(EffectKind.Doff, 0, 0, EffectRule.Armored));

[CustomID("RUDEUSGREYRAT-FIELD_HARNESS")]
public sealed class FieldHarness() : CatalogCard(1, 0, CardType.Skill, TargetType.Self, CardRarity.Common,
    SpellElement.None, [],
        new SpellEffect(EffectKind.Block, 6, 2),
        new SpellEffect(EffectKind.Restore, 4, 1, EffectRule.Unarmored));

[CustomID("RUDEUSGREYRAT-ULTIMATE_GRAVITY")]
public sealed class UltimateGravity() : CatalogCard(3, 7, CardType.Attack, TargetType.AllEnemies, CardRarity.Event,
    SpellElement.Earth, [CardKeyword.Exhaust],
        new SpellEffect(EffectKind.Pierce, 16, 4),
        new SpellEffect(EffectKind.Block, 9, 3, EffectRule.Armored),
        new SpellEffect(EffectKind.Weak, 2, 1));
