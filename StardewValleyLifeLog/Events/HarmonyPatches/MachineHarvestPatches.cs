using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValleyLifeLog.Events.Models;
using StardewValleyLifeLog.Events.Utils;
using SObject = StardewValley.Object;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 手工制品收获事件补丁（普通机器）。SMAPI 未提供机器产物收获事件，因此通过 Harmony 在 <see cref="SObject.CheckForActionOnMachine"/> 执行前后对比本地玩家背包变化，记录实际收入背包的机器产物与来源机器。
/// </summary>
[HarmonyPatch(typeof(SObject), "CheckForActionOnMachine")]
internal static class MachineHarvestPatches
{
    /// <summary>单人游戏中本地玩家收取机器产物后触发。</summary>
    public static event EventHandler<ArtisanGoodsHarvestEventArgs>? ArtisanGoodsHarvested;

    /// <summary>在机器交互处理前确认是本地玩家的有效交互并记录背包快照。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        SObject __instance,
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
            || !ShouldObserve(who, justCheckingForActivity)
            || (!__instance.readyForHarvest.Value && __instance.heldObject.Value is null)
        )
        {
            return;
        }

        __state = ItemProductCollector.SnapshotInventory();
    }

    /// <summary>在机器交互处理后收集实际收入背包的产物并触发事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(
        SObject __instance,
        Dictionary<(string ItemId, int Quality), ItemProductCollector.InventoryEntry>? __state
    )
    {
        if (__state is null)
        {
            return;
        }

        (string machineId, string machineName) = GetObjectMachineInfo(__instance);
        foreach (
            ArtisanGoodsHarvestEventArgs eventArgs in CollectInventoryGains(
                __state,
                machineId,
                machineName
            )
        )
        {
            ArtisanGoodsHarvested?.Invoke(null, eventArgs);
        }
    }

    /// <summary>判断当前交互是否属于单人游戏中本地玩家的有效交互。</summary>
    internal static bool ShouldObserve(Farmer? who, bool justCheckingForActivity)
    {
        return !Context.IsMultiplayer
            && !justCheckingForActivity
            && Game1.player is not null
            && who is not null
            && ReferenceEquals(who, Game1.player);
    }

    /// <summary>获取 Object 类机器的 QualifiedItemId 与显示名称。</summary>
    internal static (string MachineId, string MachineName) GetObjectMachineInfo(SObject machine)
    {
        string machineId = machine.QualifiedItemId;
        if (string.IsNullOrEmpty(machineId))
        {
            machineId = machine.ItemId;
        }

        if (string.IsNullOrEmpty(machineId))
        {
            machineId = machine.Name ?? string.Empty;
        }

        string machineName = machine.DisplayName;
        if (string.IsNullOrWhiteSpace(machineName))
        {
            machineName = machine.Name ?? string.Empty;
        }

        if (string.IsNullOrWhiteSpace(machineName))
        {
            machineName = machineId;
        }

        return (machineId, machineName);
    }

    /// <summary>根据交互前后的背包快照收集实际收入背包的产物事件数据。</summary>
    internal static List<ArtisanGoodsHarvestEventArgs> CollectInventoryGains(
        Dictionary<(string ItemId, int Quality), ItemProductCollector.InventoryEntry>? inventoryBefore,
        string machineId,
        string machineName
    )
    {
        List<ArtisanGoodsHarvestEventArgs> results = new();
        if (inventoryBefore is null || Context.IsMultiplayer || Game1.player is null)
        {
            return results;
        }

        Dictionary<(string ItemId, int Quality), ItemProductCollector.HarvestProduct> products =
            new();
        ItemProductCollector.AddInventoryGains(inventoryBefore, products);
        if (string.IsNullOrWhiteSpace(machineName))
        {
            machineName = machineId;
        }

        foreach (ItemProductCollector.HarvestProduct product in products.Values)
        {
            if (product.Quantity <= 0)
            {
                continue;
            }

            results.Add(
                new ArtisanGoodsHarvestEventArgs(
                    product.ItemId,
                    product.ItemName,
                    product.Quantity,
                    product.Quality,
                    machineId,
                    machineName
                )
            );
        }

        return results;
    }
}
