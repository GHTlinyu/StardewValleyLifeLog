using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Buildings;
using StardewValley.TokenizableStrings;
using StardewValleyLifeLog.Events.Models;
using StardewValleyLifeLog.Events.Utils;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 手工制品收获事件补丁（鱼塘）。SMAPI 未提供鱼塘产物收获事件，因此通过 Harmony 在 <see cref="FishPond.doAction"/> 执行前后对比本地玩家背包变化，记录实际收取的鱼塘产物。
/// </summary>
[HarmonyPatch(typeof(FishPond), nameof(FishPond.doAction))]
internal static class FishPondHarvestPatches
{
    /// <summary>单人游戏中本地玩家收取鱼塘产物后触发。</summary>
    public static event EventHandler<ArtisanGoodsHarvestEventArgs>? ArtisanGoodsHarvested;

    /// <summary>在鱼塘交互处理前确认存在可收取产物并记录背包快照。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        FishPond __instance,
        Farmer? who,
        out Dictionary<
            (string ItemId, int Quality),
            ItemProductCollector.InventoryEntry
        >? __state
    )
    {
        __state = null;
        if (
            who is null
            || !MachineHarvestPatches.ShouldObserve(who, justCheckingForActivity: false)
            || __instance.output.Value is null
        )
        {
            return;
        }

        __state = ItemProductCollector.SnapshotInventory();
    }

    /// <summary>在鱼塘交互处理后收集实际收入背包的产物并触发事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(
        FishPond __instance,
        Dictionary<(string ItemId, int Quality), ItemProductCollector.InventoryEntry>? __state
    )
    {
        if (__state is null)
        {
            return;
        }

        string machineId = __instance.buildingType.Value;
        if (string.IsNullOrWhiteSpace(machineId))
        {
            machineId = "Fish Pond";
        }

        string machineName = TokenParser.ParseText(__instance.GetData()?.Name ?? string.Empty) ?? string.Empty;
        if (string.IsNullOrWhiteSpace(machineName))
        {
            machineName = machineId;
        }

        foreach (
            ArtisanGoodsHarvestEventArgs eventArgs in MachineHarvestPatches.CollectInventoryGains(
                __state,
                machineId,
                machineName
            )
        )
        {
            ArtisanGoodsHarvested?.Invoke(null, eventArgs);
        }
    }
}
