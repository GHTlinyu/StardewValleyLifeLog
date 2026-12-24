using HarmonyLib;
using StardewValley;
using StardewValley.Menus;
using StardewValley.Tools;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 钓鱼宝箱补丁。SMAPI 未提供钓鱼宝箱内容事件，因此通过 Harmony 在 <see cref="FishingRod.openTreasureMenuEndFunction"/> 执行后从宝箱物品菜单获取宝箱内物品并触发成功钓鱼事件。
/// </summary>
[HarmonyPatch(typeof(FishingRod), nameof(FishingRod.openTreasureMenuEndFunction))]
internal static class FishingRodTreasurePatches
{
    /// <summary>本地玩家获得钓鱼宝箱后触发。</summary>
    public static event EventHandler<FishCaughtEventArgs>? FishCaught;

    /// <summary>在宝箱菜单打开前记录待完成的成功钓鱼数据。</summary>
    [HarmonyPrefix]
    private static void Prefix(FishingRod __instance, out TreasureState? __state)
    {
        __state = null;
        if (!ReferenceEquals(__instance.lastUser, Game1.player))
        {
            return;
        }

        FishingSession? session = FishingRodTickPatches.CurrentSession;
        if (
            session is null
            || session.Completed
            || !ReferenceEquals(session.Rod, __instance)
        )
        {
            return;
        }

        FishCaughtEventArgs? pending = session.PendingTreasureSuccess;
        if (pending is null)
        {
            return;
        }

        __state = new TreasureState(session, pending);
    }

    /// <summary>在宝箱菜单打开后读取宝箱内物品并触发 <see cref="FishCaught"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(int remainingFish, TreasureState? __state)
    {
        if (__state is null)
        {
            return;
        }

        Dictionary<(string ItemId, int Quality), TreasureGroup> groups = new();
        if (
            Game1.activeClickableMenu is ItemGrabMenu menu
            && menu.ItemsToGrabMenu?.actualInventory is { } items
        )
        {
            bool skipFish = remainingFish == 1;
            bool skippedFish = false;
            for (int index = 0; index < items.Count; index++)
            {
                Item? item = items[index];
                if (item is null || item.Stack <= 0)
                {
                    continue;
                }

                if (skipFish && !skippedFish)
                {
                    skippedFish = true;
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
                (string ItemId, int Quality) key = (itemId, item.Quality);
                if (groups.TryGetValue(key, out TreasureGroup? group))
                {
                    group.Quantity += item.Stack;
                }
                else
                {
                    groups[key] = new TreasureGroup(itemName, item.Stack);
                }
            }
        }

        List<FishCaughtTreasureEventArgs> treasures = new(groups.Count);
        foreach (
            KeyValuePair<(string ItemId, int Quality), TreasureGroup> pair in groups
        )
        {
            treasures.Add(
                new FishCaughtTreasureEventArgs(
                    pair.Key.ItemId,
                    pair.Value.ItemName,
                    pair.Value.Quantity,
                    pair.Key.Quality
                )
            );
        }

        FishCaughtEventArgs pending = __state.Pending;
        FishCaughtEventArgs eventArgs = new(
            pending.Category,
            pending.ItemId,
            pending.ItemName,
            pending.Quantity,
            pending.Quality,
            pending.FishSize,
            pending.IsPerfect,
            true,
            pending.DurationSeconds,
            treasures
        );
        __state.Session.Completed = true;
        __state.Session.PendingTreasureSuccess = null;
        FishCaught?.Invoke(null, eventArgs);
    }

    /// <summary>宝箱内同物品同品质的分组数量。</summary>
    private sealed class TreasureGroup
    {
        public TreasureGroup(string itemName, int quantity)
        {
            ItemName = itemName;
            Quantity = quantity;
        }

        public string ItemName { get; }

        public int Quantity { get; set; }
    }

    /// <summary>一次宝箱打开执行前的快照数据。</summary>
    private sealed class TreasureState
    {
        public TreasureState(FishingSession session, FishCaughtEventArgs pending)
        {
            Session = session;
            Pending = pending;
        }

        public FishingSession Session { get; }

        public FishCaughtEventArgs Pending { get; }
    }
}
