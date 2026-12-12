using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using RudeusGreyrat.Systems;

namespace RudeusGreyrat.Cards;

[CustomID("RUDEUSGREYRAT-SILENT_LESSON")]
public sealed class SilentLesson() : CatalogCard(1, 1, CardType.Skill, TargetType.Self, CardRarity.Common,
    SpellElement.None, [],
        new SpellEffect(EffectKind.Chantless, 1, 1),
        new SpellEffect(EffectKind.Block, 4, 2));

[CustomID("RUDEUSGREYRAT-QUIET_OPENING")]
public sealed class QuietOpening() : CatalogCard(0, 2, CardType.Skill, TargetType.Self, CardRarity.Uncommon,
    SpellElement.None, [CardKeyword.Innate, CardKeyword.Exhaust],
        new SpellEffect(EffectKind.Chantless, 2, 1),
        new SpellEffect(EffectKind.Draw, 1, 0));

[CustomID("RUDEUSGREYRAT-BREATH_BETWEEN")]
public sealed class BreathBetween() : CatalogCard(0, 1, CardType.Skill, TargetType.Self, CardRarity.Common,
    SpellElement.None, [],
        new SpellEffect(EffectKind.Block, 3, 2),
        new SpellEffect(EffectKind.Restore, 3, 1, EffectRule.NoChantless));

[CustomID("RUDEUSGREYRAT-CADENCE_BLADE")]
public sealed class CadenceBlade() : CatalogCard(1, 2, CardType.Attack, TargetType.AnyEnemy, CardRarity.Common,
    SpellElement.Wind, [],
        new SpellEffect(EffectKind.Hit, 6, 2),
        new SpellEffect(EffectKind.Draw, 1, 1, EffectRule.Chantless));

[CustomID("RUDEUSGREYRAT-RESERVE_THE_WORD")]
public sealed class ReserveTheWord() : CatalogCard(1, 0, CardType.Skill, TargetType.Self, CardRarity.Uncommon,
    SpellElement.None, [CardKeyword.Retain],
        new SpellEffect(EffectKind.Draw, 1, 1),
        new SpellEffect(EffectKind.Chantless, 2, 0, EffectRule.NoChantless));

[CustomID("RUDEUSGREYRAT-UNSPOKEN_SURGE")]
public sealed class UnspokenSurge() : CatalogCard(2, 3, CardType.Attack, TargetType.AllEnemies, CardRarity.Rare,
    SpellElement.Water, [],
        new SpellEffect(EffectKind.Hit, 9, 3),
        new SpellEffect(EffectKind.Restore, 4, 1, EffectRule.Chantless));

[CustomID("RUDEUSGREYRAT-SEVER_THE_CHANT")]
public sealed class SeverTheChant() : CatalogCard(1, 1, CardType.Skill, TargetType.Self, CardRarity.Uncommon,
    SpellElement.None, [CardKeyword.Exhaust],
        new SpellEffect(EffectKind.Draw, 2, 1),
        new SpellEffect(EffectKind.Energy, 1, 0, EffectRule.NoChantless),
        new SpellEffect(EffectKind.Chantless, 2, 0));

[CustomID("RUDEUSGREYRAT-REVERSE_FATE")]
public sealed class ReverseFate() : CatalogCard(0, 3, CardType.Skill, TargetType.Self, CardRarity.Event,
    SpellElement.None, [CardKeyword.Exhaust],
        new SpellEffect(EffectKind.Foresight, 2, 1),
        new SpellEffect(EffectKind.Chantless, 3, 1),
        new SpellEffect(EffectKind.Energy, 1, 0));
