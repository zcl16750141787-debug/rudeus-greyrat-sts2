using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using RudeusGreyrat.Systems;

namespace RudeusGreyrat.Cards;

[CustomID("RUDEUSGREYRAT-MANA_PULSE")]
public sealed class ManaPulse() : CatalogCard(1, 1, CardType.Attack, TargetType.AnyEnemy, CardRarity.Common,
    SpellElement.Lightning, [],
        new SpellEffect(EffectKind.Hit, 6, 2),
        new SpellEffect(EffectKind.Restore, 3, 1, EffectRule.LowMana));

[CustomID("RUDEUSGREYRAT-EMERGENCY_RESERVE")]
public sealed class EmergencyReserve() : CatalogCard(0, 0, CardType.Skill, TargetType.Self, CardRarity.Uncommon,
    SpellElement.None, [CardKeyword.Exhaust],
        new SpellEffect(EffectKind.Restore, 4, 2),
        new SpellEffect(EffectKind.Draw, 1, 0, EffectRule.LowMana));

[CustomID("RUDEUSGREYRAT-MANA_WELL")]
public sealed class ManaWell() : CatalogCard(1, 0, CardType.Skill, TargetType.Self, CardRarity.Uncommon,
    SpellElement.None, [CardKeyword.Retain],
        new SpellEffect(EffectKind.Block, 3, 2),
        new SpellEffect(EffectKind.Restore, 4, 2));

[CustomID("RUDEUSGREYRAT-CAPACITY_TRIAL")]
public sealed class CapacityTrial() : CatalogCard(1, 1, CardType.Skill, TargetType.Self, CardRarity.Uncommon,
    SpellElement.None, [CardKeyword.Exhaust],
        new SpellEffect(EffectKind.Expand, 3, 2),
        new SpellEffect(EffectKind.Draw, 1, 0, EffectRule.HighMana));

[CustomID("RUDEUSGREYRAT-FLOODGATE")]
public sealed class Floodgate() : CatalogCard(2, 6, CardType.Attack, TargetType.AllEnemies, CardRarity.Rare,
    SpellElement.Water, [],
        new SpellEffect(EffectKind.Hit, 12, 3),
        new SpellEffect(EffectKind.Soaked, 2, 0),
        new SpellEffect(EffectKind.Restore, 3, 0, EffectRule.HighMana));

[CustomID("RUDEUSGREYRAT-MANA_RICOCHET")]
public sealed class ManaRicochet() : CatalogCard(0, 3, CardType.Attack, TargetType.AnyEnemy, CardRarity.Common,
    SpellElement.Wind, [],
        new SpellEffect(EffectKind.DoubleHit, 3, 1),
        new SpellEffect(EffectKind.Draw, 1, 0, EffectRule.HighMana));

[CustomID("RUDEUSGREYRAT-BLOOD_TO_MANA")]
public sealed class BloodToMana() : CatalogCard(0, 0, CardType.Skill, TargetType.Self, CardRarity.Uncommon,
    SpellElement.None, [CardKeyword.Exhaust],
        new SpellEffect(EffectKind.LoseHp, 3, -1),
        new SpellEffect(EffectKind.Restore, 6, 1));

[CustomID("RUDEUSGREYRAT-OVERFLOW_GUARD")]
public sealed class OverflowGuard() : CatalogCard(1, 2, CardType.Skill, TargetType.Self, CardRarity.Common,
    SpellElement.Earth, [],
        new SpellEffect(EffectKind.Block, 7, 2),
        new SpellEffect(EffectKind.Block, 4, 1, EffectRule.HighMana));

[CustomID("RUDEUSGREYRAT-FORBIDDEN_MANA")]
public sealed class ForbiddenMana() : CatalogCard(0, 0, CardType.Skill, TargetType.Self, CardRarity.Event,
    SpellElement.None, [CardKeyword.Exhaust],
        new SpellEffect(EffectKind.LoseHp, 5, -1),
        new SpellEffect(EffectKind.Expand, 8, 2),
        new SpellEffect(EffectKind.Energy, 2, 0));
