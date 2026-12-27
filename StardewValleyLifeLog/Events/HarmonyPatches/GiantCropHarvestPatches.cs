using HarmonyLib;
using Microsoft.Xna.Framework;
using StardewValley;
using StardewValley.TerrainFeatures;
using StardewValley.Tools;
using StardewValleyLifeLog.Events.Models;
using StardewValleyLifeLog.Events.Utils;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 巨型作物收获事件补丁。SMAPI 未提供巨型作物收获结果事件，因此通过 Harmony 在 <see cref="GiantCrop.performToolAction"/> 执行前后收集实际获得的物品。
/// </summary>
[HarmonyPatch(typeof(GiantCrop), nameof(GiantCrop.performToolAction))]
internal static class GiantCropHarvestPatches
{
    private const string CategoryCrop = "crop";

    /// <summary>本地玩家收获巨型作物后触发。</summary>
    public static event EventHandler<CropHarvestEventArgs>? CropHarvested;

    /// <summary>在巨型作物收获前记录目标瓦片与现有掉落数量。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        GiantCrop __instance,
        Tool? t,
        Vector2 tileLocation,
        out GiantCropHarvestState? __state
    )
    {
        __state = null;
        if (t is not Axe)
        {
            return;
        }

        Farmer targetFarmer = t.getLastFarmerToUse() ?? Game1.player;
        if (!ReferenceEquals(targetFarmer, Game1.player))
        {
            return;
        }

        GameLocation? location = __instance.Location ?? Game1.currentLocation;
        if (location is null)
        {
            return;
        }

        __state = new GiantCropHarvestState(
            location,
            location.debris.Count,
            (int)tileLocation.X,
            (int)tileLocation.Y
        );
    }

    /// <summary>在巨型作物收获成功后收集掉落物并触发 <see cref="CropHarvested"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(bool __result, GiantCropHarvestState? __state)
    {
        if (__state is null || !__result)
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

    /// <summary>一次巨型作物收获执行前的快照数据。</summary>
    private sealed class GiantCropHarvestState
    {
        public GiantCropHarvestState(
            GameLocation location,
            int debrisCountBefore,
            int tileX,
            int tileY
        )
        {
            Location = location;
            DebrisCountBefore = debrisCountBefore;
            TileX = tileX;
            TileY = tileY;
        }

        public GameLocation Location { get; }

        public int DebrisCountBefore { get; }

        public int TileX { get; }

        public int TileY { get; }
    }
}
