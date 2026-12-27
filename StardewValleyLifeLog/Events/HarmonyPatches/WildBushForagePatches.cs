using HarmonyLib;
using StardewValley;
using StardewValley.TerrainFeatures;
using StardewValleyLifeLog.Events.Models;
using StardewValleyLifeLog.Events.Utils;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 采集事件补丁（灌木野果）。SMAPI 未提供野生灌木摇晃结果事件，因此通过 Harmony 在 <see cref="Bush.shake"/> 执行前后收集实际掉落的野果或金核桃。
/// </summary>
[HarmonyPatch(typeof(Bush), nameof(Bush.shake))]
internal static class WildBushForagePatches
{
    private const int GoldenWalnutBushSize = 4;

    /// <summary>本地玩家摇晃野生灌木获得野果或金核桃后触发。</summary>
    public static event EventHandler<ForageCollectedEventArgs>? ForageCollected;

    /// <summary>在灌木摇晃前记录可采集灌木、待掉落物品与相关地图的现有掉落数量。</summary>
    [HarmonyPrefix]
    private static void Prefix(Bush __instance, out WildBushForageState? __state)
    {
        __state = null;
        if (__instance.size.Value == Bush.greenTeaBush || __instance.townBush.Value)
        {
            return;
        }

        if (!__instance.readyForHarvest() || !__instance.inBloom())
        {
            return;
        }

        string? shakeOffItemId = __instance.GetShakeOffItem();
        if (string.IsNullOrEmpty(shakeOffItemId))
        {
            return;
        }

        GameLocation? location = __instance.Location ?? Game1.currentLocation;
        GameLocation? currentLocation = Game1.currentLocation;
        if (location is null && currentLocation is null)
        {
            return;
        }

        if (location is null)
        {
            location = currentLocation;
        }

        bool hasDistinctCurrentLocation =
            currentLocation != null && !ReferenceEquals(currentLocation, location);
        __state = new WildBushForageState(
            __instance.size.Value,
            shakeOffItemId,
            location,
            location?.debris.Count ?? 0,
            hasDistinctCurrentLocation ? currentLocation : null,
            hasDistinctCurrentLocation ? currentLocation?.debris.Count ?? 0 : 0
        );
    }

    /// <summary>在灌木摇晃实际执行后收集新增掉落并触发 <see cref="ForageCollected"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(Bush __instance, WildBushForageState? __state)
    {
        if (__state is null || __instance.readyForHarvest())
        {
            return;
        }

        Dictionary<(string ItemId, int Quality), ItemProductCollector.HarvestProduct> products =
            new();
        if (__state.Location is not null)
        {
            ItemProductCollector.AddDebrisProducts(
                __state.Location,
                __state.DebrisCountBefore,
                products
            );
        }

        if (__state.CurrentLocation is not null)
        {
            ItemProductCollector.AddDebrisProducts(
                __state.CurrentLocation,
                __state.CurrentDebrisCountBefore,
                products
            );
        }

        bool lockedByOther =
            __instance.uniqueSpawnMutex.IsLocked()
            && !__instance.uniqueSpawnMutex.IsLockHeld();
        if (
            __state.Size == GoldenWalnutBushSize
            && products.Count == 0
            && !lockedByOther
        )
        {
            Item item = ItemRegistry.Create(__state.ShakeOffItemId);
            string itemId = item.QualifiedItemId;
            if (!string.IsNullOrEmpty(itemId))
            {
                string itemName = string.IsNullOrEmpty(item.DisplayName)
                    ? itemId
                    : item.DisplayName;
                ItemProductCollector.AddProduct(products, itemId, itemName, 1, 0);
            }
        }

        foreach (
            KeyValuePair<(string ItemId, int Quality), ItemProductCollector.HarvestProduct> pair in products
        )
        {
            ForageCollected?.Invoke(
                null,
                new ForageCollectedEventArgs(
                    pair.Value.ItemId,
                    pair.Value.ItemName,
                    pair.Value.Quantity,
                    pair.Value.Quality
                )
            );
        }
    }

    /// <summary>一次野生灌木摇晃执行前的快照数据。</summary>
    private sealed class WildBushForageState
    {
        public WildBushForageState(
            int size,
            string shakeOffItemId,
            GameLocation? location,
            int debrisCountBefore,
            GameLocation? currentLocation,
            int currentDebrisCountBefore
        )
        {
            Size = size;
            ShakeOffItemId = shakeOffItemId;
            Location = location;
            DebrisCountBefore = debrisCountBefore;
            CurrentLocation = currentLocation;
            CurrentDebrisCountBefore = currentDebrisCountBefore;
        }

        public int Size { get; }

        public string ShakeOffItemId { get; }

        public GameLocation? Location { get; }

        public int DebrisCountBefore { get; }

        public GameLocation? CurrentLocation { get; }

        public int CurrentDebrisCountBefore { get; }
    }
}
