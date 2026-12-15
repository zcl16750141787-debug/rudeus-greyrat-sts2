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

[CustomID("RUDEUSGREYRAT-SPIRAL_STONE_CANNON")]
public sealed class SpiralStoneCannon() : RudeusCard(2, 5, CardType.Attack, TargetType.AnyEnemy, CardRarity.Rare)
{
    private const string FinalDamage = "FinalDamage";
    internal override SpellElement Element => SpellElement.Earth;
    public override string CustomPortraitPath => "res://RudeusGreyrat/art/cards/extreme_stone_cannon.tres";

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(3, ValueProp.Move), new DamageVar(FinalDamage, 9, ValueProp.Move)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        new HoverTip(new LocString("static_hover_tips", "RUDEUSGREYRAT-SPIRAL_CHARGE.title"),
            new LocString("static_hover_tips", "RUDEUSGREYRAT-SPIRAL_CHARGE.description")), .. base.ExtraHoverTips
    ];

    protected override void AddExtraArgsToDescription(LocString description)
    {
        var segments = SpiralMomentum.SegmentCount(IsMutable ? Owner?.PlayerCombatState : null);
        description.Add("Segments", segments);
        description.Add("OpeningHits", segments - 1);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(play.Target);
        var caster = Owner.Creature;
        var target = play.Target;
        var segments = SpiralMomentum.Discharge(Owner.PlayerCombatState);
        RudeusVfx.PrepareCast(caster, this, target, area: false, spiralSegments: segments);
        await CreatureCmd.TriggerAnim(caster, "Cast", 0.33f);
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play)
            .Targeting(target).WithNoAttackerAnim().WithHitCount(segments - 1)
            .WithWaitBeforeHit(0.035f, 0.075f)
            .BeforeDamage(() => Impact(final: false)).Execute(choiceContext);
        if (caster.IsAlive && target.IsHittable)
        {
            await DamageCmd.Attack(DynamicVars[FinalDamage].BaseValue).FromCard(this, play)
                .Targeting(target).WithNoAttackerAnim().WithWaitBeforeHit(0.06f, 0.13f)
                .BeforeDamage(() => Impact(final: true)).Execute(choiceContext);
        }

        Task Impact(bool final)
        {
            RudeusVfx.SpiralImpact(caster, final);
            return Task.CompletedTask;
        }
    }

    protected override void OnUpgrade() => DynamicVars[FinalDamage].UpgradeValueBy(3);
}
