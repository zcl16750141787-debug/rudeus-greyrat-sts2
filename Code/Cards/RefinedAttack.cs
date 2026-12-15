using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using RudeusGreyrat.Systems;

namespace RudeusGreyrat.Cards;

public abstract class RefinedAttack(int energy, int mana, int damage, TargetType target = TargetType.AnyEnemy)
    : RudeusCard(energy, mana, CardType.Attack, target, CardRarity.Token)
{
    public override bool CanBeGeneratedInCombat => false;
    public override bool CanBeGeneratedByModifiers => false;
    protected virtual ValueProp DamageProps => ValueProp.Move;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(damage, DamageProps)];

    protected AttackCommand CreateAttack(CardPlay cardPlay)
    {
        var attack = DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay).WithValueProp(DamageProps);
        if (RudeusVfx.CardEffect(this).Length == 0) attack.WithHitFx("vfx/vfx_attack_blunt");
        return attack;
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await CreateAttack(cardPlay).Targeting(cardPlay.Target).Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3);
}
