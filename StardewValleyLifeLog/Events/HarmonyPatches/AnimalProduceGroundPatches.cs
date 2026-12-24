using HarmonyLib;
using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewValley;
using StardewValley.GameData.FarmAnimals;
using StardewValleyLifeLog.Events.Models;
using SObject = StardewValley.Object;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 家畜产物收集事件补丁（地面过夜产物）。SMAPI 未提供地面动物产物拾取事件，因此通过 Harmony 在 <see cref="GameLocation.checkAction"/> 执行前后对比目标瓦片物体与背包变化，获取本地玩家实际拾取的过夜家畜产物。
/// </summary>
[HarmonyPatch(typeof(GameLocation), nameof(GameLocation.checkAction))]
internal static class AnimalProduceGroundPatches
{
    /// <summary>单人游戏中本地玩家拾取地面过夜家畜产物后触发。</summary>
    public static event EventHandler<AnimalProduceCollectedEventArgs>? AnimalProduceCollected;

    /// <summary>在交互前记录目标瓦片上的过夜家畜产物与玩家背包快照。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        GameLocation __instance,
        xTile.Dimensions.Location tileLocation,
        Farmer? who,
        out GroundProduceState? __state
    )
    {
        __state = null;
        if (
            Context.IsMultiplayer
            || Game1.player is null
            || who is null
            || !ReferenceEquals(who, Game1.player)
        )
        {
            return;
        }

        Vector2 tile = new(tileLocation.X, tileLocation.Y);
        if (!__instance.objects.TryGetValue(tile, out SObject? obj))
        {
            return;
        }

        if (!obj.IsSpawnedObject || IsQuestItem(obj) || obj.HasBeenInInventory)
        {
            return;
        }

        string itemId = obj.QualifiedItemId;
        if (
            string.IsNullOrEmpty(itemId)
            || ItemRegistry.GetDataOrErrorItem(itemId).IsErrorItem
            || !IsDropOvernightProduct(itemId)
        )
        {
            return;
        }

        __state = new GroundProduceState(
            __instance,
            tile,
            obj,
            itemId,
            CropHarvestPatches.SnapshotInventory()
        );
    }

    /// <summary>在交互后确认目标产物已被拾取，并根据背包实际增量触发事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(bool __result, GroundProduceState? __state)
    {
        if (__state is null || !__result || Context.IsMultiplayer)
        {
            return;
        }

        if (
            __state.Location.objects.TryGetValue(__state.Tile, out SObject? current)
            && ReferenceEquals(current, __state.Object)
        )
        {
            return;
        }

        Dictionary<(string ItemId, int Quality), CropHarvestPatches.HarvestProduct> products =
            new();
        CropHarvestPatches.AddInventoryGains(__state.InventoryBefore, products);
        foreach (
            KeyValuePair<(string ItemId, int Quality), CropHarvestPatches.HarvestProduct> pair in products
        )
        {
            if (!string.Equals(pair.Key.ItemId, __state.ItemId, StringComparison.Ordinal))
            {
                continue;
            }

            AnimalProduceCollected?.Invoke(
                null,
                new AnimalProduceCollectedEventArgs(
                    pair.Value.ItemId,
                    pair.Value.ItemName,
                    pair.Value.Quantity,
                    pair.Value.Quality,
                    null,
                    null,
                    null,
                    null
                )
            );
        }
    }

    /// <summary>判断物品 ID 是否为家畜过夜产出（DropOvernight）的产物。</summary>
    internal static bool IsDropOvernightProduct(string qualifiedItemId)
    {
        if (string.IsNullOrEmpty(qualifiedItemId) || Game1.farmAnimalData is null)
        {
            return false;
        }

        foreach (FarmAnimalData data in Game1.farmAnimalData.Values)
        {
            if (data is null || data.HarvestType != FarmAnimalHarvestType.DropOvernight)
            {
                continue;
            }

            if (
                MatchesProduceList(data.ProduceItemIds, qualifiedItemId)
                || MatchesProduceList(data.DeluxeProduceItemIds, qualifiedItemId)
            )
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>判断产物列表是否包含指定物品 ID。</summary>
    private static bool MatchesProduceList(
        List<FarmAnimalProduce>? produceList,
        string qualifiedItemId
    )
    {
        if (produceList is null)
        {
            return false;
        }

        foreach (FarmAnimalProduce produce in produceList)
        {
            if (produce is null || string.IsNullOrWhiteSpace(produce.ItemId))
            {
                continue;
            }

            string produceQualifiedId =
                ItemRegistry.QualifyItemId(produce.ItemId) ?? ("(O)" + produce.ItemId);
            if (string.Equals(produceQualifiedId, qualifiedItemId, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>判断对象是否为任务物品。</summary>
    private static bool IsQuestItem(SObject obj)
    {
        if (obj.questItem.Value)
        {
            return true;
        }

        string questId = obj.questId.Value;
        return !string.IsNullOrEmpty(questId) && questId != "0";
    }

    /// <summary>一次地面过夜产物拾取执行前的快照数据。</summary>
    private sealed class GroundProduceState
    {
        public GroundProduceState(
            GameLocation location,
            Vector2 tile,
            SObject obj,
            string itemId,
            Dictionary<
                (string ItemId, int Quality),
                CropHarvestPatches.InventoryEntry
            > inventoryBefore
        )
        {
            Location = location;
            Tile = tile;
            Object = obj;
            ItemId = itemId;
            InventoryBefore = inventoryBefore;
        }

        public GameLocation Location { get; }

        public Vector2 Tile { get; }

        public SObject Object { get; }

        public string ItemId { get; }

        public Dictionary<
            (string ItemId, int Quality),
            CropHarvestPatches.InventoryEntry
        > InventoryBefore { get; }
    }
}
