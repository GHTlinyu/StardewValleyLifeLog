using HarmonyLib;
using StardewValley;
using StardewValley.TerrainFeatures;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 采集事件补丁（干草）。SMAPI 未提供镰刀割草获得干草的结果事件，因此通过 Harmony 在 <see cref="Grass.TryDropItemsOnCut"/> 执行前后对比筒仓干草数量。
/// </summary>
[HarmonyPatch(typeof(Grass), nameof(Grass.TryDropItemsOnCut))]
internal static class GrassHayHarvestPatches
{
    private const string HayItemId = "(O)178";
    private const byte SpringGrassType = 1;
    private const byte BlueGrassType = 7;

    /// <summary>本地玩家用镰刀割草实际获得干草后触发。</summary>
    public static event EventHandler<ForageCollectedEventArgs>? ForageCollected;

    /// <summary>在割草前记录筒仓现有干草数量与可收获条件。</summary>
    [HarmonyPrefix]
    private static void Prefix(Grass __instance, Tool? tool, out GrassHayHarvestState? __state)
    {
        __state = null;
        if (tool is null || !tool.isScythe())
        {
            return;
        }

        Farmer farmer = tool.getLastFarmerToUse() ?? Game1.player;
        if (!ReferenceEquals(farmer, Game1.player))
        {
            return;
        }

        if (
            __instance.grassType.Value != SpringGrassType
            && __instance.grassType.Value != BlueGrassType
        )
        {
            return;
        }

        if (__instance.numberOfWeeds.Value > 0)
        {
            return;
        }

        Farm? farm = Game1.getFarm();
        if (farm is null)
        {
            return;
        }

        __state = new GrassHayHarvestState(farm.piecesOfHay.Value);
    }

    /// <summary>在割草后根据实际增加的干草数量触发 <see cref="ForageCollected"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(GrassHayHarvestState? __state)
    {
        if (__state is null)
        {
            return;
        }

        Farm? farm = Game1.getFarm();
        if (farm is null)
        {
            return;
        }

        int gained = farm.piecesOfHay.Value - __state.HayBefore;
        if (gained <= 0)
        {
            return;
        }

        Item hayItem = ItemRegistry.Create(HayItemId);
        string itemName = string.IsNullOrEmpty(hayItem.DisplayName)
            ? hayItem.QualifiedItemId
            : hayItem.DisplayName;
        ForageCollected?.Invoke(
            null,
            new ForageCollectedEventArgs(hayItem.QualifiedItemId, itemName, gained, 0)
        );
    }

    /// <summary>一次割草执行前的快照数据。</summary>
    private sealed class GrassHayHarvestState
    {
        public GrassHayHarvestState(int hayBefore)
        {
            HayBefore = hayBefore;
        }

        public int HayBefore { get; }
    }
}
