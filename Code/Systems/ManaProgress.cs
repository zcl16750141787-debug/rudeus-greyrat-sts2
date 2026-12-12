using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Players;

namespace RudeusGreyrat.Systems;

internal static class ManaProgress
{
    public const int InitialCapacity = 20;
    public const int Recovery = 4;

    private static readonly SavedSpireField<Player, int> CapacityBonus =
        new(() => 0, "RudeusGreyratManaCapacityBonus");

    private static readonly SpireField<Player, bool> Depleted = new(() => false);

    // 显式在模组加载时注册存档字段，读档时才能恢复旧局的魔力上限。
    public static void Initialize() => _ = CapacityBonus.Name;

    public static int Capacity(Player player)
    {
        var cap = InitialCapacity + CapacityBonus.Get(player)
            + (ResearchProgress.Has(player, ResearchNode.Capacity) ? 5 : 0)
            + (ResearchProgress.Has(player, ResearchNode.ArcaneReserve) ? 3 : 0);
        return ResearchProgress.Has(player, ResearchNode.LaplaceStudy) ? cap * 6 / 5 : cap;
    }

    internal static void IncreaseCapacity(Player player, int amount) => CapacityBonus.Set(player, CapacityBonus.Get(player) + amount);

    public static int RecoveryPerTurn(Player player, int currentMana) => Recovery
        + (ResearchProgress.Has(player, ResearchNode.Recovery) ? 2 : 0)
        + (currentMana <= 5 && ResearchProgress.Has(player, ResearchNode.RecoveryPulse) ? 1 : 0);

    public static void BeginCombat(Player player) => Depleted.Set(player, false);

    public static void RecordDepletion(Player player) => Depleted.Set(player, true);

    public static bool RewardVictory(Player player)
    {
        if (!Depleted.Get(player)) return false;
        Depleted.Set(player, false);
        IncreaseCapacity(player, 1);
        return true;
    }
}
