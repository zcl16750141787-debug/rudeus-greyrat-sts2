using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Entities.Cards;
using RudeusGreyrat.Systems;

namespace RudeusGreyrat.Cards;

[CustomID("RUDEUSGREYRAT-ANTICIPATE")]
public sealed class Anticipate() : CatalogCard(1, 0, CardType.Skill, TargetType.Self, CardRarity.Common,
    SpellElement.None, [],
        new SpellEffect(EffectKind.Block, 5, 2),
        new SpellEffect(EffectKind.Foresight, 1, 0));

[CustomID("RUDEUSGREYRAT-OPEN_SEQUENCE")]
public sealed class OpenSequence() : CatalogCard(0, 1, CardType.Skill, TargetType.Self, CardRarity.Uncommon,
    SpellElement.None, [CardKeyword.Exhaust],
        new SpellEffect(EffectKind.Foresight, 1, 0),
        new SpellEffect(EffectKind.Draw, 2, 1, EffectRule.FirstTurn));

[CustomID("RUDEUSGREYRAT-EYE_GUARD")]
public sealed class EyeGuard() : CatalogCard(1, 1, CardType.Skill, TargetType.Self, CardRarity.Common,
    SpellElement.None, [],
        new SpellEffect(EffectKind.Block, 7, 2),
        new SpellEffect(EffectKind.Block, 5, 2, EffectRule.Foresight),
        new SpellEffect(EffectKind.SpendForesight, 1, 0, EffectRule.Foresight));

[CustomID("RUDEUSGREYRAT-THREAD_THE_NEEDLE")]
public sealed class ThreadTheNeedle() : CatalogCard(1, 2, CardType.Attack, TargetType.AnyEnemy, CardRarity.Uncommon,
    SpellElement.None, [],
        new SpellEffect(EffectKind.Hit, 8, 2),
        new SpellEffect(EffectKind.Pierce, 5, 2, EffectRule.Foresight),
        new SpellEffect(EffectKind.SpendForesight, 1, 0, EffectRule.Foresight));

[CustomID("RUDEUSGREYRAT-VISIONS_AFTERIMAGE")]
public sealed class VisionsAfterimage() : CatalogCard(1, 2, CardType.Skill, TargetType.Self, CardRarity.Uncommon,
    SpellElement.None, [CardKeyword.Retain],
        new SpellEffect(EffectKind.Foresight, 2, 1),
        new SpellEffect(EffectKind.Draw, 1, 0, EffectRule.Foresight));

[CustomID("RUDEUSGREYRAT-CHOOSE_THE_OPENING")]
public sealed class ChooseTheOpening() : CatalogCard(0, 0, CardType.Skill, TargetType.Self, CardRarity.Uncommon,
    SpellElement.None, [CardKeyword.Exhaust],
        new SpellEffect(EffectKind.Draw, 2, 1),
        new SpellEffect(EffectKind.Energy, 1, 0, EffectRule.Foresight),
        new SpellEffect(EffectKind.SpendForesight, 1, 0, EffectRule.Foresight));

[CustomID("RUDEUSGREYRAT-TIME_REVERSAL")]
public sealed class TimeReversal() : CatalogCard(1, 3, CardType.Skill, TargetType.Self, CardRarity.Event,
    SpellElement.None, [CardKeyword.Exhaust],
        new SpellEffect(EffectKind.Block, 7, 3),
        new SpellEffect(EffectKind.Heal, 8, 4, EffectRule.Foresight),
        new SpellEffect(EffectKind.SpendForesight, 1, 0, EffectRule.Foresight));

[CustomID("RUDEUSGREYRAT-FUTURE_KNOWLEDGE")]
public sealed class FutureKnowledge() : CatalogCard(0, 2, CardType.Skill, TargetType.Self, CardRarity.Event,
    SpellElement.None, [CardKeyword.Exhaust],
        new SpellEffect(EffectKind.Draw, 3, 1),
        new SpellEffect(EffectKind.Foresight, 3, 1));
