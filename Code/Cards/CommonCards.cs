using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using RudeusGreyrat.Systems;

namespace RudeusGreyrat.Cards;

[CustomID("RUDEUSGREYRAT-WATER_ARROW")]
public sealed class WaterArrow() : RudeusAttack(mana: 2, damage: 4, energy: 0)
{
    internal override SpellElement Element => SpellElement.Water;
}

[CustomID("RUDEUSGREYRAT-FIREBALL")]
public sealed class Fireball() : RudeusCard(2, 3, CardType.Attack, TargetType.AllEnemies)
{
    internal override SpellElement Element => SpellElement.Fire;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(9, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState is not { } combat) return;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay)
            .TargetingAllOpponents(combat)
            .WithAttackerAnim("Cast", Owner.Character.CastAnimDelay)
            .WithHitFx("vfx/vfx_attack_blunt")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3);
}

[CustomID("RUDEUSGREYRAT-EARTH_SPEAR")]
public sealed class EarthSpear() : RudeusAttack(mana: 2, damage: 7)
{
    internal override SpellElement Element => SpellElement.Earth;
    protected override IEnumerable<DynamicVar> CanonicalVars => [..base.CanonicalVars, new BlockVar(3, ValueProp.Move)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await base.OnPlay(choiceContext, cardPlay);
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
    }

    protected override void OnUpgrade()
    {
        base.OnUpgrade();
        DynamicVars.Block.UpgradeValueBy(1);
    }
}

[CustomID("RUDEUSGREYRAT-WIND_BLADE")]
public sealed class WindBlade() : RudeusAttack(mana: 1, damage: 5)
{
    internal override SpellElement Element => SpellElement.Wind;
    protected override IEnumerable<DynamicVar> CanonicalVars => [..base.CanonicalVars, new CardsVar(1)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await base.OnPlay(choiceContext, cardPlay);
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.BaseValue, Owner);
    }
}

[CustomID("RUDEUSGREYRAT-MANA_FOCUS")]
public sealed class ManaFocus() : ManaRecoveryCard(1, 6)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain];
}

[CustomID("RUDEUSGREYRAT-BASIC_HEALING")]
public sealed class BasicHealing() : RudeusCard(1, 3, CardType.Skill, TargetType.Self)
{
    public override bool CanBeGeneratedInCombat => false;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new HealVar(4)];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        await CreatureCmd.Heal(Owner.Creature, DynamicVars.Heal.BaseValue);
    }

    protected override void OnUpgrade() => DynamicVars.Heal.UpgradeValueBy(2);
}
