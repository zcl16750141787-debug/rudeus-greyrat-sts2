using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using RudeusGreyrat.Systems;

namespace RudeusGreyrat.Cards;

[CustomID("RUDEUSGREYRAT-THUNDERCLOUD")]
public sealed class Thundercloud() : RudeusCard(2, 5, CardType.Attack, TargetType.AllEnemies, CardRarity.Rare)
{
    internal override SpellElement Element => SpellElement.Lightning;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(10, ValueProp.Move), new PowerVar<SoakedPower>(2)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [.. base.ExtraHoverTips, HoverTipFactory.FromPower<SoakedPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (CombatState is not { } combat) return;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, cardPlay)
            .TargetingAllOpponents(combat).WithAttackerAnim("Cast", Owner.Character.CastAnimDelay)
            .WithHitFx("vfx/vfx_attack_blunt").Execute(choiceContext);
        await PowerCmd.Apply<SoakedPower>(choiceContext, combat.HittableEnemies, DynamicVars["SoakedPower"].IntValue,
            Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3);
}

[CustomID("RUDEUSGREYRAT-THUNDERBOLT")]
public sealed class Thunderbolt() : RudeusCard(2, 4, CardType.Attack, TargetType.AnyEnemy, CardRarity.Rare)
{
    private const string Bonus = "SoakedBonus";
    internal override SpellElement Element => SpellElement.Lightning;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(15, ValueProp.Move), new DynamicVar(Bonus, 8)];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [.. base.ExtraHoverTips, HoverTipFactory.FromPower<SoakedPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        var bonus = cardPlay.Target.HasPower<SoakedPower>() ? DynamicVars[Bonus].BaseValue : 0;
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue + bonus).FromCard(this, cardPlay)
            .Targeting(cardPlay.Target).WithHitFx("vfx/vfx_attack_blunt").Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(4);
}

[CustomID("RUDEUSGREYRAT-EXTREME_STONE_CANNON")]
public sealed class ExtremeStoneCannon() : RudeusCard(2, 5, CardType.Attack, TargetType.AnyEnemy, CardRarity.Rare)
{
    private const string Bonus = "RefinementBonus";
    internal override SpellElement Element => SpellElement.Earth;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(18, ValueProp.Move), new DynamicVar(Bonus, 4)];

    protected override void AddExtraArgsToDescription(LocString description)
    {
        description.Add("Refinements", IsMutable && Owner is { } owner ? SpellResearch.CompletedCount(owner) : 0);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        var bonus = DynamicVars[Bonus].BaseValue * SpellResearch.CompletedCount(Owner);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue + bonus).FromCard(this, cardPlay)
            .Targeting(cardPlay.Target).WithHitFx("vfx/vfx_attack_blunt").Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(4);
}
