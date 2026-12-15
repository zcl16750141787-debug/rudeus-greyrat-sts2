using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Nodes.Cards.Holders;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.ValueProps;
using RudeusGreyrat.Cards;
using RudeusGreyrat.Characters;

namespace RudeusGreyrat.Systems;

public sealed class SpiralMomentum() : CustomSingletonModel(HookType.Combat)
{
    private const int BaseSegments = 2;
    private const int HitsPerSegment = 2;
    private const int HitLimit = 16;
    private static readonly SpireField<PlayerCombatState, int> Hits = new(() => 0);

    internal static int SegmentCount(PlayerCombatState? combat)
        => BaseSegments + (combat is null ? 0 : Hits.Get(combat) / HitsPerSegment);

    internal static int Discharge(PlayerCombatState? combat)
    {
        var segments = SegmentCount(combat);
        if (combat is not null && Hits.Get(combat) != 0)
        {
            Hits.Set(combat, 0);
            RefreshHand();
        }
        return segments;
    }

    public override Task AfterAttack(PlayerChoiceContext choiceContext, AttackCommand command)
    {
        if (command.Attacker is not { Player: { Character: RudeusCharacter, PlayerCombatState: { } combat } } attacker
            || command.CardPlay?.Card is not { Type: CardType.Attack } card || card is SpiralStoneCannon
            || !command.DamageProps.IsPoweredAttack())
            return Task.CompletedTask;

        var previous = Hits.Get(combat);
        if (previous == HitLimit) return Task.CompletedTask;
        // One result list represents one attack segment, even when it hits several enemies.
        var landed = command.Results.Count(segment => segment.Any(result =>
            result.Receiver.Side != attacker.Side && result.TotalDamage > 0));
        var updated = Math.Min(HitLimit, previous + landed);
        if (updated != previous) Hits.Set(combat, updated);
        if (updated / HitsPerSegment != previous / HitsPerSegment) RefreshHand();
        return Task.CompletedTask;
    }

    private static void RefreshHand()
    {
        if (NPlayerHand.Instance is not { } hand) return;
        foreach (var holder in hand.CardHolderContainer.GetChildren().OfType<NHandCardHolder>())
            if (holder.CardNode is { Model: SpiralStoneCannon } node)
                node.UpdateVisuals(PileType.Hand, CardPreviewMode.Normal);
    }
}
