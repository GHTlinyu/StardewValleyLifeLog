using HarmonyLib;
using Microsoft.Xna.Framework;
using StardewValley;
using StardewValley.TerrainFeatures;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 干草收获事件补丁。SMAPI 未提供镰刀割草获得干草的结果事件，因此通过 Harmony 在 <see cref="Grass.TryDropItemsOnCut"/> 执行前后对比筒仓干草数量。
/// </summary>
[HarmonyPatch(typeof(Grass), nameof(Grass.TryDropItemsOnCut))]
internal static class GrassHayHarvestPatches
{
    private const string HayItemId = "(O)178";
    private const byte SpringGrassType = 1;
    private const byte BlueGrassType = 7;

    /// <summary>本地玩家用镰刀割草实际获得干草后触发。</summary>
    public static event EventHandler<CropHarvestEventArgs>? CropHarvested;

    /// <summary>在割草前记录筒仓现有干草数量与割草瓦片。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        Grass __instance,
        Tool? tool,
        out GrassHayHarvestState? __state
    )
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

        Vector2 tile = __instance.Tile;
        __state = new GrassHayHarvestState(farm.piecesOfHay.Value, (int)tile.X, (int)tile.Y);
    }

    /// <summary>在割草后根据实际增加的干草数量触发 <see cref="CropHarvested"/> 事件。</summary>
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
        Dictionary<(string ItemId, int Quality), CropHarvestPatches.HarvestProduct> products =
            new();
        CropHarvestPatches.AddProduct(
            products,
            hayItem.QualifiedItemId,
            itemName,
            gained,
            0
        );
        foreach (
            CropHarvestEventArgs eventArgs in CropHarvestPatches.CreateEventArgs(
                products,
                CropHarvestPatches.HarvestTypeHay,
                __state.TileX,
                __state.TileY
            )
        )
        {
            CropHarvested?.Invoke(null, eventArgs);
        }
    }

    /// <summary>一次割草执行前的快照数据。</summary>
    private sealed class GrassHayHarvestState
    {
        public GrassHayHarvestState(int hayBefore, int tileX, int tileY)
        {
            HayBefore = hayBefore;
            TileX = tileX;
            TileY = tileY;
        }

        public int HayBefore { get; }

        public int TileX { get; }

        public int TileY { get; }
    }
}
