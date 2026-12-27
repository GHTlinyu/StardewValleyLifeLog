using HarmonyLib;
using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewValley;
using StardewValleyLifeLog.Events.Models;
using StardewValleyLifeLog.Events.Utils;
using SObject = StardewValley.Object;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 采集事件补丁（地面生成采集物）。SMAPI 未提供地面采集物拾取事件，因此通过 Harmony 在 <see cref="GameLocation.checkAction"/> 执行前后对比目标瓦片物体与背包变化，获取本地玩家实际拾取的生成物。
/// </summary>
[HarmonyPatch(typeof(GameLocation), nameof(GameLocation.checkAction))]
internal static class ForagePickupPatches
{
    /// <summary>本地玩家成功拾取地面采集物后触发。</summary>
    public static event EventHandler<ForageCollectedEventArgs>? ForageCollected;

    /// <summary>在交互前记录目标瓦片上的可拾取生成物与玩家背包快照。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        GameLocation __instance,
        xTile.Dimensions.Location tileLocation,
        Farmer who,
        out ForagePickupState? __state
    )
    {
        __state = null;
        if (!ReferenceEquals(who, Game1.player))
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
        )
        {
            return;
        }

        if (
            FarmAnimalProduceHelper.IsTruffle(itemId)
            || (
                !Context.IsMultiplayer
                && FarmAnimalProduceHelper.IsDropOvernightProduct(itemId)
            )
        )
        {
            return;
        }

        __state = new ForagePickupState(
            __instance,
            tile,
            obj,
            itemId,
            ItemProductCollector.SnapshotInventory()
        );
    }

    /// <summary>在交互后确认目标生成物已被拾取，并根据背包实际增量触发 <see cref="ForageCollected"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(bool __result, ForagePickupState? __state)
    {
        if (__state is null || !__result)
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

        Dictionary<(string ItemId, int Quality), ItemProductCollector.HarvestProduct> products =
            new();
        ItemProductCollector.AddInventoryGains(__state.InventoryBefore, products);
        foreach (
            KeyValuePair<
                (string ItemId, int Quality),
                ItemProductCollector.HarvestProduct
            > pair in products
        )
        {
            if (!string.Equals(pair.Key.ItemId, __state.ItemId, StringComparison.Ordinal))
            {
                continue;
            }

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

    /// <summary>一次地面采集物拾取执行前的快照数据。</summary>
    private sealed class ForagePickupState
    {
        public ForagePickupState(
            GameLocation location,
            Vector2 tile,
            SObject obj,
            string itemId,
            Dictionary<
                (string ItemId, int Quality),
                ItemProductCollector.InventoryEntry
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
            ItemProductCollector.InventoryEntry
        > InventoryBefore { get; }
    }
}
