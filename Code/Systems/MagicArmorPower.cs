using BaseLib.Abstracts;
using BaseLib.Utils.Attributes;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using RudeusGreyrat.Relics;

namespace RudeusGreyrat.Systems;

public abstract class MagicArmorPower(string icon, int upkeep, int attack, int block, int equipBlock) : CustomPowerModel
{
    private int servicedTurn;
    private bool switching;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    public override string CustomPackedIconPath => $"res://RudeusGreyrat/ui/{icon}.tres";
    public override string CustomBigIconPath => CustomPackedIconPath;
    internal int EquipBlock => equipBlock;

    internal int Upkeep(Player? player)
    {
        if (player is null) return upkeep;
        var research = ResearchProgress.Has(player, ResearchNode.Armor) ? 2 : 0;
        var relic = player.GetRelic<CliffResearch>() is not null ? 1 : 0;
        return Math.Max(0, upkeep - research - relic);
    }

    public override LocString Description
    {
        get
        {
            var description = base.Description;
            description.Add("Upkeep", Upkeep(IsMutable ? Owner?.Player : null));
            description.Add("Attack", attack);
            description.Add("Block", BlockBonus);
            return description;
        }
    }

    public override async Task BeforeApplied(Creature target, decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (amount <= 0) return;
        var equipped = target.Powers.OfType<MagicArmorPower>().ToArray();
        switching = equipped.Length > 0;
        foreach (var previous in equipped)
            await PowerCmd.Remove(previous);
    }

    private int BlockBonus => block + (IsMutable && Owner?.Player is { } player
        && ResearchProgress.Has(player, ResearchNode.ArmorPlating) ? 1 : 0);

    public override async Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        servicedTurn = Owner.Player?.PlayerCombatState?.TurnNumber ?? 0;
        SetBattlePortrait(Owner, icon);
        Flash();
        RudeusVfx.Play(Owner, icon);
        await CreatureCmd.GainBlock(Owner, EquipBlock, ValueProp.Unpowered, null);
        if (Owner.Player is { } player && AdvancedResearchEffects.TakeFirst(player, ResearchNode.ArmorDeployment))
            await CreatureCmd.GainBlock(Owner, 3, ValueProp.Unpowered, null);
        if (switching) Owner.Player?.GetRelic<ArmorCoupler>()?.AfterSwitch();
    }

    public override Task AfterRemoved(Creature oldOwner)
    {
        SetBattlePortrait(oldOwner, string.Empty);
        return base.AfterRemoved(oldOwner);
    }

    private static void SetBattlePortrait(Creature creature, string armor)
    {
        var animation = creature.GetCreatureNode()?.Visuals.GetNodeOrNull<AnimationPlayer>("AnimationPlayer");
        if (animation?.HasMethod("set_armor") == true)
        {
            RudeusVfx.SyncSound(animation.GetNodeOrNull<Node2D>("../RudeusRig"));
            animation.Call("set_armor", armor);
        }
    }

    public override async Task AfterEnergyReset(Player player)
    {
        if (Owner.Player != player || player.PlayerCombatState is not { } combat || servicedTurn == combat.TurnNumber)
            return;

        servicedTurn = combat.TurnNumber;
        if (CustomResources<ManaResource>.TryGet(combat, out var mana)
            && await mana.Spend<ManaResource>(CombatState, this, Upkeep(player), optional: true))
        {
            Flash();
            return;
        }

        RudeusVfx.Play(Owner, "armor-off");
        TalkCmd.Play(new LocString("static_hover_tips", "RUDEUSGREYRAT-ARMOR.deactivation"), Owner, VfxColor.Cyan);
        await PowerCmd.Remove(this);
    }

    public override decimal ModifyDamageAdditive(Creature? target, decimal amount, ValueProp props,
        Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
        => dealer == Owner && props.IsPoweredAttack() ? attack : 0;

    public override decimal ModifyBlockAdditive(Creature target, decimal amount, ValueProp props,
        CardModel? cardSource, CardPlay? cardPlay)
        => props.IsPoweredCardOrMonsterMoveBlock() && (cardSource?.Owner.Creature ?? target) == Owner ? BlockBonus : 0;
}

[CustomID("RUDEUSGREYRAT-HEAVY_ARMOR_POWER")]
public sealed class HeavyArmorPower() : MagicArmorPower("armor-heavy", upkeep: 6, attack: 4, block: 4, equipBlock: 10);

[CustomID("RUDEUSGREYRAT-LIGHT_ARMOR_POWER")]
public sealed class LightArmorPower() : MagicArmorPower("armor-light", upkeep: 3, attack: 2, block: 2, equipBlock: 5);
