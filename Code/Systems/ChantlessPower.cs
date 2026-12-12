using BaseLib.Abstracts;
using BaseLib.Utils.Attributes;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using RudeusGreyrat.Cards;

namespace RudeusGreyrat.Systems;

[CustomID("RUDEUSGREYRAT-CHANTLESS_POWER")]
public sealed class ChantlessPower : CustomPowerModel
{
    internal static int Capacity(Player player) => ResearchProgress.Has(player, ResearchNode.SilentReserve) ? 8
        : ResearchProgress.Has(player, ResearchNode.Chantless) ? 7 : 5;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override string CustomPackedIconPath => "res://RudeusGreyrat/ui/chantless.tres";
    public override string CustomBigIconPath => CustomPackedIconPath;

    public override bool TryModifyEnergyCostInCombat(CardModel card, decimal originalCost, out decimal modifiedCost)
    {
        modifiedCost = originalCost;
        if (!IsEligible(card) || card.Owner.Creature != Owner || Amount <= 0 || originalCost <= 0)
            return false;

        modifiedCost = Math.Max(0, originalCost - 1);
        return true;
    }

    public override async Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.IsAutoPlay || !cardPlay.IsFirstInSeries || !IsEligible(cardPlay.Card)
            || cardPlay.Player.Creature != Owner || Amount <= 0)
            return;

        var exhausted = Amount == 1;
        Flash();
        RudeusVfx.Play(Owner, "chantless");
        await PowerCmd.Decrement(this);
        if (exhausted && AdvancedResearchEffects.TakeFirst(cardPlay.Player, ResearchNode.SilentRecovery)
            && CustomResources<ManaResource>.TryGet(cardPlay.Player.PlayerCombatState, out var mana)) mana.Restore(2);
    }

    private static bool IsEligible(CardModel card) => card is RudeusCard { Element: not SpellElement.None }
        && !card.EnergyCost.CostsX;

    internal static async Task Grant(PlayerChoiceContext context, Player player, int stacks, CardModel? source)
    {
        var caster = player.Creature;
        var amount = Math.Min(stacks, Capacity(player) - caster.GetPowerAmount<ChantlessPower>());
        if (amount > 0) await PowerCmd.Apply<ChantlessPower>(context, caster, amount, caster, source);
    }
}
