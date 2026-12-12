using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using RudeusGreyrat.Characters;

namespace RudeusGreyrat.Systems;

public sealed class ManaResource() : BasicCustomResource("RUDEUSGREYRAT-MANA", ManaProgress.InitialCapacity)
{
    public const string Icon = "res://RudeusGreyrat/ui/mana.tres";
    internal static readonly Color Ink = new("185B68");

    public override string TexturePath => Icon;
    public override string IconPath => Icon;
    public override Color MainColor => Ink;
    public override bool ApplySharedModification => false;
    public override void RegisterResourceVisuals<T>() => ManaHud.Register<T>();

    public override void PrepForCombat<T>(PlayerCombatState playerCombatState)
    {
        base.PrepForCombat<T>(playerCombatState);
        if (Owner is not { Character: RudeusCharacter } player) return;

        ManaProgress.BeginCombat(player);
        DefaultMax = ManaProgress.Capacity(player);
        Amount = Max;
    }

    public override void StartOfTurnReset(PlayerCombatState playerCombatState, ICombatState combatState)
    {
        if (Owner is { Character: RudeusCharacter } player) Restore(ManaProgress.RecoveryPerTurn(player, Amount));
    }

    public override bool ShouldShowDisplay() => Owner?.Character is RudeusCharacter;

    public void Restore(int amount) => Amount = Math.Min(Max, Amount + amount);

    public void ExpandForCombat(int amount)
    {
        DefaultMax += amount;
        Restore(amount);
    }

    public override async Task<bool> Spend<T>(ICombatState combatState, AbstractModel? spender, int amount, bool optional)
    {
        int before = Amount;
        bool paid = await base.Spend<T>(combatState, spender, amount, optional);
        if (paid && before > 0 && amount >= before && Owner is { Character: RudeusCharacter } player)
            ManaProgress.RecordDepletion(player);
        return paid;
    }
}
