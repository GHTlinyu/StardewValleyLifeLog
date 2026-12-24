using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Objects;
using StardewValleyLifeLog.Events.Models;
using SObject = StardewValley.Object;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 家畜产物收集事件补丁（自动采集器）。SMAPI 未提供自动采集器箱子取物事件，因此通过 Harmony 在 <see cref="SObject"/> 的自动采集器取物回调执行前后检测本地玩家成功从自动采集器箱子取出物品。
/// </summary>
[HarmonyPatch(typeof(SObject), "grabItemFromAutoGrabber")]
internal static class AutoGrabberHarvestPatches
{
    /// <summary>单人游戏中本地玩家从自动采集器箱子成功取出物品后触发。</summary>
    public static event EventHandler<AnimalProduceCollectedEventArgs>? AnimalProduceCollected;

    /// <summary>在自动采集器取物回调执行前确认本地玩家可接受该物品并记录物品快照。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        SObject __instance,
        Item? item,
        Farmer? who,
        out AutoGrabberTakeState? __state
    )
    {
        __state = null;
        if (
            Context.IsMultiplayer
            || Game1.player is null
            || who is null
            || !ReferenceEquals(who, Game1.player)
            || item is null
            || __instance.heldObject.Value is not Chest
            || !who.couldInventoryAcceptThisItem(item)
        )
        {
            return;
        }

        string itemId = item.QualifiedItemId;
        if (string.IsNullOrEmpty(itemId))
        {
            return;
        }

        string itemName = string.IsNullOrEmpty(item.DisplayName) ? itemId : item.DisplayName;
        __state = new AutoGrabberTakeState(itemId, itemName, item.Stack, item.Quality);
    }

    /// <summary>在自动采集器取物回调执行后触发事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(AutoGrabberTakeState? __state)
    {
        if (__state is null || Context.IsMultiplayer)
        {
            return;
        }

        AnimalProduceCollected?.Invoke(
            null,
            new AnimalProduceCollectedEventArgs(
                __state.ItemId,
                __state.ItemName,
                __state.Quantity,
                __state.Quality,
                null,
                null,
                null,
                null
            )
        );
    }

    /// <summary>一次自动采集器取物前的物品快照。</summary>
    private sealed class AutoGrabberTakeState
    {
        public AutoGrabberTakeState(
            string itemId,
            string itemName,
            int quantity,
            int quality
        )
        {
            ItemId = itemId;
            ItemName = itemName;
            Quantity = quantity;
            Quality = quality;
        }

        public string ItemId { get; }

        public string ItemName { get; }

        public int Quantity { get; }

        public int Quality { get; }
    }
}
