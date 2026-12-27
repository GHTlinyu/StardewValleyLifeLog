using HarmonyLib;
using Microsoft.Xna.Framework;
using StardewValley;
using StardewValley.TerrainFeatures;
using StardewValleyLifeLog.Events.Models;
using StardewValleyLifeLog.Events.Utils;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 果树收获事件补丁。SMAPI 未提供果树果实收获结果事件，因此通过 Harmony 在 <see cref="FruitTree.shake"/> 执行前后收集实际掉落的果实。
/// </summary>
[HarmonyPatch(typeof(FruitTree), nameof(FruitTree.shake))]
internal static class FruitTreeHarvestPatches
{
    private const string CategoryFruit = "fruit";

    /// <summary>本地玩家收获果树果实时触发。</summary>
    public static event EventHandler<CropHarvestEventArgs>? CropHarvested;

    /// <summary>在果树摇晃前记录树上待掉落的果实与目标瓦片。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        FruitTree __instance,
        Vector2 tileLocation,
        bool doEvenIfStillShaking,
        out FruitTreeHarvestState? __state
    )
    {
        __state = null;
        if (__instance.growthStage.Value < 4 || __instance.stump.Value)
        {
            return;
        }

        if (__instance.maxShake != 0f && !doEvenIfStillShaking)
        {
            return;
        }

        if (__instance.fruit.Count == 0)
        {
            return;
        }

        GameLocation? location = __instance.Location;
        if (
            location is null
            || !location.terrainFeatures.TryGetValue(tileLocation, out TerrainFeature? feature)
            || !ReferenceEquals(feature, __instance)
        )
        {
            return;
        }

        List<FruitSnapshot> fruits = new();
        for (int index = 0; index < __instance.fruit.Count; index++)
        {
            Item? item = __instance.fruit[index];
            if (item is null)
            {
                continue;
            }

            string itemId = item.QualifiedItemId;
            if (string.IsNullOrEmpty(itemId))
            {
                continue;
            }

            string itemName = string.IsNullOrEmpty(item.DisplayName)
                ? itemId
                : item.DisplayName;
            fruits.Add(new FruitSnapshot(itemId, itemName, item.Quality));
        }

        if (fruits.Count == 0)
        {
            return;
        }

        __state = new FruitTreeHarvestState(
            fruits,
            __instance.struckByLightningCountdown.Value > 0,
            (int)tileLocation.X,
            (int)tileLocation.Y
        );
    }

    /// <summary>在果树果实掉落后收集收获物并触发 <see cref="CropHarvested"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(FruitTree __instance, FruitTreeHarvestState? __state)
    {
        if (__state is null || __instance.fruit.Count != 0)
        {
            return;
        }

        Dictionary<(string ItemId, int Quality), ItemProductCollector.HarvestProduct> products =
            new();
        if (__state.StruckByLightning)
        {
            Item item = ItemRegistry.Create("(O)382");
            string itemName = string.IsNullOrEmpty(item.DisplayName)
                ? item.QualifiedItemId
                : item.DisplayName;
            ItemProductCollector.AddProduct(
                products,
                item.QualifiedItemId,
                itemName,
                __state.Fruits.Count,
                0
            );
        }
        else
        {
            foreach (FruitSnapshot fruit in __state.Fruits)
            {
                ItemProductCollector.AddProduct(
                    products,
                    fruit.ItemId,
                    fruit.ItemName,
                    1,
                    fruit.Quality
                );
            }
        }

        foreach (ItemProductCollector.HarvestProduct product in products.Values)
        {
            CropHarvested?.Invoke(
                null,
                new CropHarvestEventArgs(
                    CategoryFruit,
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

    /// <summary>果树上一颗待掉落果实的快照。</summary>
    private sealed class FruitSnapshot
    {
        public FruitSnapshot(string itemId, string itemName, int quality)
        {
            ItemId = itemId;
            ItemName = itemName;
            Quality = quality;
        }

        public string ItemId { get; }

        public string ItemName { get; }

        public int Quality { get; }
    }

    /// <summary>一次果树摇晃执行前的快照数据。</summary>
    private sealed class FruitTreeHarvestState
    {
        public FruitTreeHarvestState(
            List<FruitSnapshot> fruits,
            bool struckByLightning,
            int tileX,
            int tileY
        )
        {
            Fruits = fruits;
            StruckByLightning = struckByLightning;
            TileX = tileX;
            TileY = tileY;
        }

        public List<FruitSnapshot> Fruits { get; }

        public bool StruckByLightning { get; }

        public int TileX { get; }

        public int TileY { get; }
    }
}
