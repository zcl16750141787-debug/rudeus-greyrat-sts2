using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using RudeusGreyrat.Cards;

namespace RudeusGreyrat.Systems;

public sealed class AdvancedResearchEffects() : CustomSingletonModel(HookType.Combat)
{
    private static readonly SpireField<PlayerCombatState, int> Activated = new(() => 0);

    internal static bool TakeFirst(Player player, ResearchNode node)
    {
        if (player.PlayerCombatState is not { } combat || !ResearchProgress.Has(player, node)) return false;
        var old = Activated.Get(combat);
        if ((old & (int)node) != 0) return false;
        Activated.Set(combat, old | (int)node);
        return true;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay play)
    {
        var player = play.Player;
        if (play.IsAutoPlay || !play.IsLastInSeries || player.PlayerCombatState is not { } combat
            || !ResearchProgress.Has(player, ResearchNode.DiaryStudy) || !ForbiddenDiaryProgress.IsDiarySpell(play.Card)) return;

        if (CustomResources<ManaResource>.TryGet(combat, out var mana) && TakeFirst(player, ResearchNode.DiaryStudy))
            mana.Restore(2);
        if (TakeFirst(player, ResearchNode.ForbiddenTheory))
            await CardPileCmd.Draw(context, 1, player);
    }

    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props,
        Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (dealer?.Player is not { } player || !props.IsPoweredAttack()
            || cardSource is not RudeusCard { Element: SpellElement.Earth }) return 0;
        var artillery = ResearchProgress.Has(player, ResearchNode.ArtilleryStudy) && SpellResearch.CompletedCount(player) > 0 ? 2 : 0;
        var penetration = cardSource is StoneCannonVariant && target is { Block: > 0 }
            && ResearchProgress.Has(player, ResearchNode.PenetrationStudy) ? 4 : 0;
        return artillery + penetration;
    }
}
