using BaseLib.Abstracts;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using RudeusGreyrat.Systems;

namespace RudeusGreyrat.Cards;

internal enum EffectKind
{
    Hit, Pierce, DoubleHit, Block, Draw, Restore, Expand, Energy, Weak, Vulnerable, Scorch, Soaked,
    Frozen, Mud, Conductive, Foresight, SpendForesight, Chantless, Strength, Dexterity, Heal, LoseHp, Doff
}

internal enum EffectRule
{
    Always, LowMana, HighMana, Refined, Mixed, Armored, Heavy, Light, Unarmored, Weak, Frozen, Blocked, Unblocked,
    Soaked, Foresight, Chantless, NoChantless, FirstTurn
}

internal readonly record struct SpellEffect(EffectKind Kind, int Amount, int Upgrade = 0, EffectRule When = EffectRule.Always)
{
    public bool IsAttack => Kind is EffectKind.Hit or EffectKind.Pierce or EffectKind.DoubleHit;

    public DynamicVar MakeVariable(int index) => Kind switch
    {
        EffectKind.Hit or EffectKind.DoubleHit => new DamageVar($"Effect{index}", Amount, ValueProp.Move),
        EffectKind.Pierce => new DamageVar($"Effect{index}", Amount, ValueProp.Move | ValueProp.Unblockable),
        EffectKind.Block => new BlockVar($"Effect{index}", Amount, ValueProp.Move),
        _ => new DynamicVar($"Effect{index}", Amount)
    };
}

public abstract class CatalogCard : RudeusCard
{
    private readonly SpellEffect[] effects;
    private readonly CardKeyword[] keywords;

    internal CatalogCard(int energy, int mana, CardType type, TargetType target, CardRarity rarity,
        SpellElement element, CardKeyword[] keywords, params SpellEffect[] effects)
        : base(energy, mana, type, target, rarity)
    {
        Element = element;
        this.keywords = keywords;
        this.effects = effects;
    }

    internal override SpellElement Element { get; }
    public override IEnumerable<CardKeyword> CanonicalKeywords => keywords;
    public override bool GainsBlock => effects.Any(effect => effect.Kind == EffectKind.Block);
    public override bool CanBeGeneratedInCombat => Rarity != CardRarity.Event
        && !effects.Any(effect => effect.Kind is EffectKind.Heal or EffectKind.Expand);
    public override bool CanBeGeneratedByModifiers => Rarity != CardRarity.Event;

    protected override IEnumerable<DynamicVar> CanonicalVars => effects.Select((effect, index) => effect.MakeVariable(index));
    protected override bool ExplainsMana => base.ExplainsMana || effects.Any(effect => effect.Kind is EffectKind.Restore or EffectKind.Expand);
    protected override bool ExplainsRefinement => base.ExplainsRefinement || effects.Any(effect => effect.When == EffectRule.Refined);

    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get
        {
            if (effects.Any(effect => effect.Kind == EffectKind.Mud))
                yield return HoverTipFactory.FromPower<MudPower>();
            if (effects.Any(effect => effect.Kind == EffectKind.Frozen || effect.When == EffectRule.Frozen))
                yield return HoverTipFactory.FromPower<FrozenPower>();
            if (effects.Any(effect => effect.Kind == EffectKind.Conductive))
                yield return HoverTipFactory.FromPower<ConductivePower>();
            if (effects.Any(effect => effect.Kind == EffectKind.Scorch))
                yield return HoverTipFactory.FromPower<ScorchPower>();
            if (effects.Any(effect => effect.Kind == EffectKind.Soaked || effect.When == EffectRule.Soaked))
                yield return HoverTipFactory.FromPower<SoakedPower>();
            if (effects.Any(effect => effect.Kind is EffectKind.Foresight or EffectKind.SpendForesight || effect.When == EffectRule.Foresight))
                yield return HoverTipFactory.FromPower<ForesightPower>();
            if (effects.Any(effect => effect.Kind == EffectKind.Chantless || effect.When is EffectRule.Chantless or EffectRule.NoChantless))
                yield return HoverTipFactory.FromPower<ChantlessPower>();
            if (effects.Any(effect => effect.Kind == EffectKind.Doff || effect.When is EffectRule.Armored or EffectRule.Unarmored or EffectRule.Heavy or EffectRule.Light))
                yield return RudeusTips.Armor;
            foreach (var tip in base.ExtraHoverTips)
                yield return tip;
        }
    }

    protected override void OnUpgrade()
    {
        for (var index = 0; index < effects.Length; index++)
            if (effects[index].Upgrade != 0) DynamicVars[$"Effect{index}"].UpgradeValueBy(effects[index].Upgrade);
    }

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (CombatState is not { } combat) return;
        CustomResources<ManaResource>.TryGet(Owner.PlayerCombatState, out var mana);
        if (this is BogSpread or DenseFog)
            await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        var eligible = effects.Select(effect => MeetsRule(effect.When, play.Target, mana)).ToArray();
        // Keep the visuals on the same pre-play conditions as the spell effects.
        if (this is SeverTheChant && eligible[1] || eligible[^1] && this is (FragmentHarvest or RockDeflector or DragDown
            or Floodgate or ManaPulse or ManaRicochet or OverflowGuard or EmergencyReserve
            or BreathBetween or CadenceBlade or UnspokenSurge
            or VisionsAfterimage or EyeGuard or CapacityTrial or ReserveTheWord
            or TimeReversal or OpenSequence or ChooseTheOpening or TrajectoryStudy
            or ArmorBrace or TunedServo or SealJoints or ManualVent or FieldHarness))
            RudeusVfx.PrepareCast(Owner.Creature, this, play.Target, TargetType == TargetType.AllEnemies, enhanced: true);
        if (this is WaterCurtain or IceRamp or SiltBinding or ColdSnap or ThermalTransfer or GaleRelay
            or OverflowGuard or ManaWell or EmergencyReserve or QuietOpening or BreathBetween
            or VisionsAfterimage or Anticipate or EyeGuard or CapacityTrial or SilentLesson or ReserveTheWord
            or TimeReversal or ReverseFate or FutureKnowledge or OpenSequence or ChooseTheOpening
            or BloodToMana or ForbiddenMana or SeverTheChant or TrajectoryStudy or EndlessResearch
            or ArmorBrace or TunedServo or SealJoints or ManualVent or FieldHarness
            || (this is DragDown && !eligible[1]))
            await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        for (var index = 0; index < effects.Length; index++)
        {
            if (!eligible[index]) continue;
            if (CombatManager.Instance.IsEnding || !Owner.Creature.IsAlive) return;
            var effect = effects[index];
            var value = DynamicVars[$"Effect{index}"];
            if (effect.IsAttack) await Attack(context, play, combat, effect.Kind, (DamageVar)value);
            else await ApplyEffect(context, play, combat, effect.Kind, value, mana);
        }
    }

    private bool MeetsRule(EffectRule rule, Creature? target, ManaResource? mana)
    {
        var caster = Owner.Creature;
        return rule switch
        {
            EffectRule.Always => true,
            EffectRule.LowMana => mana is { Amount: <= 5 },
            EffectRule.HighMana => mana is { Amount: >= 10 },
            EffectRule.Refined => SpellResearch.CompletedCount(Owner) > 0,
            EffectRule.Mixed => ElementalReactions.LastElement(Owner) is var last && last != SpellElement.None && last != Element,
            EffectRule.Armored => caster.Powers.Any(power => power is MagicArmorPower),
            EffectRule.Heavy => caster.HasPower<HeavyArmorPower>(),
            EffectRule.Light => caster.HasPower<LightArmorPower>(),
            EffectRule.Unarmored => !caster.Powers.Any(power => power is MagicArmorPower),
            EffectRule.Weak => target?.HasPower<WeakPower>() == true,
            EffectRule.Frozen => target?.HasPower<FrozenPower>() == true,
            EffectRule.Blocked => target is { Block: > 0 },
            EffectRule.Unblocked => target is { Block: <= 0 },
            EffectRule.Soaked => target?.HasPower<SoakedPower>() == true,
            EffectRule.Foresight => caster.HasPower<ForesightPower>(),
            EffectRule.Chantless => caster.HasPower<ChantlessPower>(),
            EffectRule.NoChantless => !caster.HasPower<ChantlessPower>(),
            EffectRule.FirstTurn => Owner.PlayerCombatState is { TurnNumber: 1 },
            _ => false
        };
    }

    private async Task Attack(PlayerChoiceContext context, CardPlay play, ICombatState combat, EffectKind kind, DamageVar damage)
    {
        if (TargetType != TargetType.AllEnemies && play.Target is not { IsHittable: true }) return;
        if (this is (CarvedProjectile or ThreadTheNeedle) && kind == EffectKind.Pierce
            || this is TungstenDrive && kind == EffectKind.DoubleHit)
            RudeusVfx.PrepareCast(Owner.Creature, this, play.Target, false, enhanced: true);
        var attack = DamageCmd.Attack(damage.BaseValue).FromCard(this, play);
        if (RudeusVfx.CardEffect(this).Length == 0) attack.WithHitFx("vfx/vfx_attack_blunt");
        if (kind == EffectKind.DoubleHit) attack.WithHitCount(2);
        if (kind == EffectKind.Pierce) attack.WithValueProp(damage.Props);
        if (TargetType == TargetType.AllEnemies)
            attack.TargetingAllOpponents(combat).WithAttackerAnim("Cast", Owner.Character.CastAnimDelay);
        else if (play.Target is { } target) attack.Targeting(target);
        await attack.Execute(context);
    }

    private async Task ApplyEffect(PlayerChoiceContext context, CardPlay play, ICombatState combat,
        EffectKind kind, DynamicVar value, ManaResource? mana)
    {
        var caster = Owner.Creature;
        var amount = value.IntValue;
        switch (kind)
        {
            case EffectKind.Block: await CreatureCmd.GainBlock(caster, (BlockVar)value, play); return;
            case EffectKind.Draw: await CardPileCmd.Draw(context, amount, Owner); return;
            case EffectKind.Restore: mana?.Restore(amount); return;
            case EffectKind.Expand: mana?.ExpandForCombat(amount); return;
            case EffectKind.Energy: await PlayerCmd.GainEnergy(amount, Owner); return;
            case EffectKind.Foresight: await PowerCmd.Apply<ForesightPower>(context, caster, amount, caster, this); return;
            case EffectKind.SpendForesight:
                if (caster.GetPower<ForesightPower>() is { } foresight) await foresight.Consume();
                return;
            case EffectKind.Chantless: await ChantlessPower.Grant(context, Owner, amount, this); return;
            case EffectKind.Strength: await PowerCmd.Apply<StrengthPower>(context, caster, amount, caster, this); return;
            case EffectKind.Dexterity: await PowerCmd.Apply<DexterityPower>(context, caster, amount, caster, this); return;
            case EffectKind.Heal: await CreatureCmd.Heal(caster, amount); return;
            case EffectKind.LoseHp:
                await CreatureCommandCompatibility.Damage(context, [caster], amount,
                    ValueProp.Unblockable | ValueProp.Unpowered, caster, this, play);
                return;
            case EffectKind.Doff:
                if (caster.Powers.OfType<MagicArmorPower>().FirstOrDefault() is { } armor)
                {
                    RudeusVfx.Play(caster, "armor-off");
                    await PowerCmd.Remove(armor);
                }
                return;
        }

        IReadOnlyList<Creature> targets = TargetType == TargetType.AllEnemies ? combat.HittableEnemies
            : play.Target is { IsHittable: true } target ? [target] : [];
        switch (kind)
        {
            case EffectKind.Weak: await PowerCmd.Apply<WeakPower>(context, targets, amount, caster, this); break;
            case EffectKind.Vulnerable: await PowerCmd.Apply<VulnerablePower>(context, targets, amount, caster, this); break;
            case EffectKind.Scorch: await PowerCmd.Apply<ScorchPower>(context, targets, amount, caster, this); break;
            case EffectKind.Soaked: await PowerCmd.Apply<SoakedPower>(context, targets, amount, caster, this); break;
            case EffectKind.Frozen: await PowerCmd.Apply<FrozenPower>(context, targets.Where(t => !t.HasPower<FrozenPower>()), amount, caster, this); break;
            case EffectKind.Mud: await PowerCmd.Apply<MudPower>(context, targets.Where(t => !t.HasPower<MudPower>()), amount, caster, this); break;
            case EffectKind.Conductive: await PowerCmd.Apply<ConductivePower>(context, targets.Where(t => !t.HasPower<ConductivePower>()), amount, caster, this); break;
        }
    }
}
