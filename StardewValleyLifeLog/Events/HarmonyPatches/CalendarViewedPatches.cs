using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Objects;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 看日历事件补丁。SMAPI 未提供查看日历事件，因此通过 Harmony 在打开镇上公告栏日历与日历家具时触发事件。
/// </summary>
[HarmonyPatch(
    typeof(GameLocation),
    nameof(GameLocation.performAction),
    new[] { typeof(string[]), typeof(Farmer), typeof(xTile.Dimensions.Location) }
)]
internal static class CalendarViewedPatches
{
    private const string CategoryBillboard = "billboard";
    private const string CategoryFurniture = "furniture";
    private const string BillboardAction = "Billboard";
    private const string DailyQuestBoardArgument = "3";
    private const string CalendarFurnitureId = "(F)1402";

    /// <summary>单人游戏中本地玩家打开日历菜单后触发。</summary>
    public static event EventHandler<CalendarViewedEventArgs>? CalendarViewed;

    /// <summary>地图公告栏打开日历菜单后触发事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(string[]? action, Farmer? who, bool __result)
    {
        if (
            Context.IsMultiplayer
            || !__result
            || Game1.player is null
            || action is null
            || action.Length == 0
            || who is null
            || !ReferenceEquals(who, Game1.player)
        )
        {
            return;
        }

        if (!string.Equals(action[0], BillboardAction, StringComparison.Ordinal))
        {
            return;
        }

        string? boardType = action.Length > 1 ? action[1] : null;
        if (string.Equals(boardType, DailyQuestBoardArgument, StringComparison.Ordinal))
        {
            return;
        }

        RaiseCalendarViewed(CategoryBillboard);
    }

    /// <summary>日历家具交互补丁。</summary>
    [HarmonyPatch(
        typeof(Furniture),
        nameof(Furniture.checkForAction),
        new[] { typeof(Farmer), typeof(bool) }
    )]
    private static class FurnitureCalendarPatch
    {
        /// <summary>点击日历家具打开日历菜单后触发事件。</summary>
        [HarmonyPostfix]
        private static void Postfix(
            Furniture __instance,
            Farmer? who,
            bool justCheckingForActivity,
            bool __result
        )
        {
            if (
                Context.IsMultiplayer
                || !__result
                || justCheckingForActivity
                || Game1.player is null
                || who is null
                || !ReferenceEquals(who, Game1.player)
            )
            {
                return;
            }

            if (
                !string.Equals(
                    __instance.QualifiedItemId,
                    CalendarFurnitureId,
                    StringComparison.Ordinal
                )
            )
            {
                return;
            }

            RaiseCalendarViewed(CategoryFurniture);
        }
    }

    /// <summary>触发看日历事件。</summary>
    private static void RaiseCalendarViewed(string category)
    {
        CalendarViewed?.Invoke(null, new CalendarViewedEventArgs(category));
    }
}
