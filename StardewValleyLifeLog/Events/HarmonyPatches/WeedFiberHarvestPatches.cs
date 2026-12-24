using HarmonyLib;
using Microsoft.Xna.Framework;
using StardewValley;
using StardewValley.Tools;
using StardewValleyLifeLog.Events.Models;
using SObject = StardewValley.Object;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 纤维收获事件补丁。SMAPI 未提供镰刀割杂草获得纤维的结果事件，因此通过 Harmony 在 <see cref="SObject.performToolAction"/> 执行前后收集本地玩家用镰刀割杂草时实际掉落的纤维。
/// </summary>
[HarmonyPatch(typeof(SObject), nameof(SObject.performToolAction))]
internal static class WeedFiberHarvestPatches
{
    private const string FiberItemId = "(O)771";

    /// <summary>本地玩家用镰刀割杂草实际获得纤维后触发。</summary>
    public static event EventHandler<CropHarvestEventArgs>? CropHarvested;

    /// <summary>在镰刀割杂草前记录掉落数量、杂草瓦片坐标与现有掉落数量。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        SObject __instance,
        Tool? t,
        out WeedFiberHarvestState? __state
    )
    {
        __state = null;
        if (!__instance.IsWeeds() || t is null || !t.isScythe())
        {
            return;
        }

        Farmer? farmer = t.getLastFarmerToUse();
        if (!ReferenceEquals(farmer, Game1.player))
        {
            return;
        }

        GameLocation? location = __instance.Location ?? Game1.currentLocation;
        if (location is null)
        {
            return;
        }

        Vector2 tile = __instance.TileLocation;
        __state = new WeedFiberHarvestState(
            location,
            location.debris.Count,
            (int)tile.X,
            (int)tile.Y
        );
    }

    /// <summary>在杂草被割除后根据实际掉落的纤维触发 <see cref="CropHarvested"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(bool __result, WeedFiberHarvestState? __state)
    {
        if (__state is null || !__result)
        {
            return;
        }

        Dictionary<(string ItemId, int Quality), CropHarvestPatches.HarvestProduct> products =
            new();
        CropHarvestPatches.AddDebrisProducts(
            __state.Location,
            __state.DebrisCountBefore,
            products
        );
        foreach (
            KeyValuePair<(string ItemId, int Quality), CropHarvestPatches.HarvestProduct> pair in products
        )
        {
            if (!string.Equals(pair.Key.ItemId, FiberItemId, StringComparison.Ordinal))
            {
                continue;
            }

            CropHarvested?.Invoke(
                null,
                new CropHarvestEventArgs(
                    CropHarvestPatches.HarvestTypeFiber,
                    pair.Value.ItemId,
                    pair.Value.ItemName,
                    pair.Value.Quantity,
                    pair.Value.Quality,
                    __state.TileX,
                    __state.TileY
                )
            );
        }
    }

    /// <summary>一次镰刀割杂草执行前的快照数据。</summary>
    private sealed class WeedFiberHarvestState
    {
        public WeedFiberHarvestState(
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
