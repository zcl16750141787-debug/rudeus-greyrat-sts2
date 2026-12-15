using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using RudeusGreyrat.Cards;
using RudeusGreyrat.Characters;
using RudeusGreyrat.Relics;

namespace RudeusGreyrat.Systems;

internal enum SpellElement
{
    None,
    Water,
    Earth,
    Fire,
    Wind,
    Ice,
    Lightning
}

public sealed class ElementalReactions() : CustomSingletonModel(HookType.Combat)
{
    private enum Reaction { None, Mud, Steam, Blast, Lava, Freeze, Conduct }

    private static readonly SpireField<PlayerCombatState, (SpellElement Element, Creature? Target)> PreviousSpell =
        new(() => default);

    internal static SpellElement LastElement(Player player) => player.PlayerCombatState is { } combat
        ? PreviousSpell.Get(combat).Element : SpellElement.None;

    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Player.Character is RudeusCharacter)
        {
            RudeusVfx.PrepareCast(cardPlay.Player.Creature, cardPlay.Card as RudeusCard, cardPlay.Target,
                cardPlay.Card.TargetType == TargetType.AllEnemies);
        }
        return Task.CompletedTask;
    }

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = cardPlay.Player;
        if (player.Character is not RudeusCharacter || player.PlayerCombatState is not { } combat
            || cardPlay.IsAutoPlay || !cardPlay.IsLastInSeries
            || cardPlay.Card is not RudeusCard { Element: not SpellElement.None } spell)
            return Task.CompletedTask;

        return ResolveSpell(choiceContext, cardPlay, combat, spell);
    }

    private static async Task ResolveSpell(PlayerChoiceContext choiceContext, CardPlay cardPlay,
        PlayerCombatState combat, RudeusCard spell)
    {
        var player = cardPlay.Player;
        var previous = PreviousSpell.Get(combat);
        var currentTarget = cardPlay.Target is { IsEnemy: true } enemy ? enemy : null;
        var caster = player.Creature;
        if (caster.CombatState is not { } combatState) return;
        if (RudeusVfx.CardEffect(spell).Length == 0)
        {
            var spellEffect = spell.Element.ToString().ToLowerInvariant();
            if (spell.TargetType == TargetType.AllEnemies)
                foreach (var opponent in combatState.HittableEnemies) RudeusVfx.Play(opponent, spellEffect);
            else
                RudeusVfx.Play(currentTarget ?? caster, spellEffect);
        }

        var reaction = Match(previous.Element, spell.Element);
        if (reaction == Reaction.None)
        {
            PreviousSpell.Set(combat, (spell.Element, currentTarget));
            return;
        }

        PreviousSpell.Set(combat, default);
        var catalysis = ResearchProgress.Has(player, ResearchNode.Catalysis);
        if (reaction == Reaction.Blast)
        {
            var opponents = combatState.HittableEnemies;
            foreach (var opponent in opponents) RudeusVfx.Play(opponent, "blast");
            Announce(caster, reaction);
            await CreatureCommandCompatibility.Damage(choiceContext, opponents, catalysis ? 7 : 5,
                ValueProp.Unpowered, caster, spell, cardPlay);
            player.GetRelic<CatalystPrism>()?.OnReaction();
            return;
        }

        var target = currentTarget ?? (previous.Target is { IsHittable: true } ? previous.Target
            : combatState.HittableEnemies.FirstOrDefault());
        if (target is not { IsHittable: true }) return;
        RudeusVfx.Play(target, reaction.ToString().ToLowerInvariant());
        Announce(caster, reaction);
        switch (reaction)
        {
            case Reaction.Mud when !target.HasPower<MudPower>():
                await PowerCmd.Apply<MudPower>(choiceContext, target, 1, caster, spell);
                if (target.HasPower<MudPower>() && player.GetRelic<MireJar>() is { } jar)
                    await jar.AfterMud(choiceContext, target, spell);
                break;
            case Reaction.Steam:
                await PowerCmd.Apply<WeakPower>(choiceContext, target, 1, caster, spell);
                break;
            case Reaction.Lava:
                await PowerCmd.Apply<ScorchPower>(choiceContext, target, catalysis ? 4 : 3, caster, spell);
                break;
            case Reaction.Freeze when !target.HasPower<FrozenPower>():
                await PowerCmd.Apply<FrozenPower>(choiceContext, target, 1, caster, spell);
                break;
            case Reaction.Conduct when !target.HasPower<ConductivePower>():
                await PowerCmd.Apply<ConductivePower>(choiceContext, target, 1, caster, spell);
                break;
        }
        player.GetRelic<CatalystPrism>()?.OnReaction();
    }

    private static void Announce(Creature caster, Reaction reaction)
        => TalkCmd.Play(new LocString("static_hover_tips", $"RUDEUSGREYRAT-REACTION.{reaction}"), caster, VfxColor.Cyan);

    private static Reaction Match(SpellElement first, SpellElement second)
    {
        if (first > second) (first, second) = (second, first);
        return (first, second) switch
        {
            (SpellElement.Water, SpellElement.Earth) => Reaction.Mud,
            (SpellElement.Water, SpellElement.Fire) => Reaction.Steam,
            (SpellElement.Fire, SpellElement.Wind) => Reaction.Blast,
            (SpellElement.Earth, SpellElement.Fire) => Reaction.Lava,
            (SpellElement.Water, SpellElement.Ice) => Reaction.Freeze,
            (SpellElement.Water, SpellElement.Lightning) => Reaction.Conduct,
            _ => Reaction.None
        };
    }
}
