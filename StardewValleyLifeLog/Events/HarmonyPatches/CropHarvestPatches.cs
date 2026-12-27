using HarmonyLib;
using StardewValley;
using StardewValley.Characters;
using StardewValleyLifeLog.Events.Models;
using StardewValleyLifeLog.Events.Utils;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 农作物收获事件补丁。SMAPI 未提供农作物收获结果与收获物事件，因此通过 Harmony 在 <see cref="Crop.harvest"/> 执行前后对比收获物。
/// </summary>
[HarmonyPatch(typeof(Crop), nameof(Crop.harvest))]
internal static class CropHarvestPatches
{
    private const string CategoryCrop = "crop";

    /// <summary>本地玩家收获农作物后触发。</summary>
    public static event EventHandler<CropHarvestEventArgs>? CropHarvested;

    /// <summary>在农作物收获前记录目标瓦片、现有掉落与背包物品快照。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        int xTile,
        int yTile,
        JunimoHarvester? junimoHarvester,
        out CropHarvestState? __state
    )
    {
        __state = null;
        if (junimoHarvester != null)
        {
            return;
        }

        GameLocation? location = Game1.currentLocation;
        if (location is null)
        {
            return;
        }

        __state = new CropHarvestState(
            location,
            location.debris.Count,
            ItemProductCollector.SnapshotInventory(),
            xTile,
            yTile
        );
    }

    /// <summary>在农作物收获后收集实际获得的物品并触发 <see cref="CropHarvested"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(CropHarvestState? __state)
    {
        if (__state is null)
        {
            return;
        }

        Dictionary<(string ItemId, int Quality), ItemProductCollector.HarvestProduct> products =
            new();
        ItemProductCollector.AddDebrisProducts(
            __state.Location,
            __state.DebrisCountBefore,
            products
        );
        ItemProductCollector.AddInventoryGains(__state.InventoryBefore, products);
        foreach (ItemProductCollector.HarvestProduct product in products.Values)
        {
            CropHarvested?.Invoke(
                null,
                new CropHarvestEventArgs(
                    CategoryCrop,
                    product.ItemId,
                    product.ItemName,
                    product.Quantity,
                    product.Quality,
                    __state.TileX,
                    __state.TileY
                )
            );
        }
    }

    /// <summary>一次农作物收获执行前的快照数据。</summary>
    private sealed class CropHarvestState
    {
        public CropHarvestState(
            GameLocation location,
            int debrisCountBefore,
            Dictionary<
                (string ItemId, int Quality),
                ItemProductCollector.InventoryEntry
            > inventoryBefore,
            int tileX,
            int tileY
        )
        {
            Location = location;
            DebrisCountBefore = debrisCountBefore;
            InventoryBefore = inventoryBefore;
            TileX = tileX;
            TileY = tileY;
        }

        public GameLocation Location { get; }

        public int DebrisCountBefore { get; }

        public Dictionary<
            (string ItemId, int Quality),
            ItemProductCollector.InventoryEntry
        > InventoryBefore { get; }

        public int TileX { get; }

        public int TileY { get; }
    }
}
