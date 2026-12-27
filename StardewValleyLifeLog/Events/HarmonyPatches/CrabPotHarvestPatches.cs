using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Objects;
using StardewValleyLifeLog.Events.Models;
using StardewValleyLifeLog.Events.Utils;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 手工制品收获事件补丁（蟹笼）。蟹笼重写了 <see cref="CrabPot.checkForAction"/>，因此通过 Harmony 在该方法执行前后对比本地玩家背包变化，记录实际收取的蟹笼产物。
/// </summary>
[HarmonyPatch(typeof(CrabPot), nameof(CrabPot.checkForAction))]
internal static class CrabPotHarvestPatches
{
    /// <summary>单人游戏中本地玩家收取蟹笼产物后触发。</summary>
    public static event EventHandler<ArtisanGoodsHarvestEventArgs>? ArtisanGoodsHarvested;

    /// <summary>在蟹笼交互处理前确认存在可收取产物并记录背包快照。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        CrabPot __instance,
        Farmer? who,
        bool justCheckingForActivity,
        out Dictionary<
            (string ItemId, int Quality),
            ItemProductCollector.InventoryEntry
        >? __state
    )
    {
        __state = null;
        if (
            who is null
            || !MachineHarvestPatches.ShouldObserve(who, justCheckingForActivity)
            || !__instance.readyForHarvest.Value
            || __instance.heldObject.Value is null
        )
        {
            return;
        }

        __state = ItemProductCollector.SnapshotInventory();
    }

    /// <summary>在蟹笼交互处理后收集实际收入背包的产物并触发事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(
        CrabPot __instance,
        Dictionary<(string ItemId, int Quality), ItemProductCollector.InventoryEntry>? __state
    )
    {
        if (__state is null)
        {
            return;
        }

        (string machineId, string machineName) = MachineHarvestPatches.GetObjectMachineInfo(
            __instance
        );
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
