using HarmonyLib;
using Microsoft.Xna.Framework;
using StardewValley;
using StardewValley.TerrainFeatures;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 茶树收获事件补丁。SMAPI 未提供茶树茶叶收获结果事件，因此通过 Harmony 在 <see cref="Bush.shake"/> 执行前后获取茶叶收获结果。
/// </summary>
[HarmonyPatch(typeof(Bush), nameof(Bush.shake))]
internal static class TeaBushHarvestPatches
{
    /// <summary>本地玩家收获茶树茶叶后触发。</summary>
    public static event EventHandler<CropHarvestEventArgs>? CropHarvested;

    /// <summary>在茶树摇晃前记录待收获的茶叶与目标瓦片。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        Bush __instance,
        Vector2 tileLocation,
        out TeaBushHarvestState? __state
    )
    {
        __state = null;
        if (__instance.size.Value != Bush.greenTeaBush || __instance.townBush.Value)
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

        Item item = ItemRegistry.Create(shakeOffItemId);
        string itemId = item.QualifiedItemId;
        if (string.IsNullOrEmpty(itemId))
        {
            return;
        }

        string itemName = string.IsNullOrEmpty(item.DisplayName)
            ? itemId
            : item.DisplayName;
        __state = new TeaBushHarvestState(
            itemId,
            itemName,
            (int)tileLocation.X,
            (int)tileLocation.Y
        );
    }

    /// <summary>在茶树茶叶掉落后触发 <see cref="CropHarvested"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(Bush __instance, TeaBushHarvestState? __state)
    {
        if (__state is null || __instance.readyForHarvest())
        {
            return;
        }

        Dictionary<(string ItemId, int Quality), CropHarvestPatches.HarvestProduct> products =
            new();
        CropHarvestPatches.AddProduct(
            products,
            __state.ItemId,
            __state.ItemName,
            1,
            0
        );
        foreach (
            CropHarvestEventArgs eventArgs in CropHarvestPatches.CreateEventArgs(
                products,
                CropHarvestPatches.HarvestTypeFruit,
                __state.TileX,
                __state.TileY
            )
        )
        {
            CropHarvested?.Invoke(null, eventArgs);
        }
    }

    /// <summary>一次茶树摇晃执行前的快照数据。</summary>
    private sealed class TeaBushHarvestState
    {
        public TeaBushHarvestState(string itemId, string itemName, int tileX, int tileY)
        {
            ItemId = itemId;
            ItemName = itemName;
            TileX = tileX;
            TileY = tileY;
        }

        public string ItemId { get; }

        public string ItemName { get; }

        public int TileX { get; }

        public int TileY { get; }
    }
}
