using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Objects;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 装修事件补丁。SMAPI 未提供家具与壁纸/地板放置事件，因此通过 Harmony 在室内成功放置后触发事件。
/// </summary>
[HarmonyPatch(
    typeof(Furniture),
    nameof(Furniture.placementAction),
    new[] { typeof(GameLocation), typeof(int), typeof(int), typeof(Farmer) }
)]
internal static class HomeDecorationPatches
{
    private const string CategoryFurniture = "furniture";
    private const string CategoryWallpaper = "wallpaper";
    private const string CategoryFlooring = "flooring";

    /// <summary>单人游戏中本地玩家在室内成功放置家具后触发。</summary>
    public static event EventHandler<HomeDecorationEventArgs>? HomeDecorationPlaced;

    /// <summary>家具放置成功后触发事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(
        Furniture __instance,
        GameLocation? location,
        Farmer? who,
        bool __result
    )
    {
        RaiseIfNeeded(CategoryFurniture, __instance, location, who, __result);
    }

    /// <summary>壁纸与地板放置补丁。</summary>
    [HarmonyPatch(
        typeof(Wallpaper),
        nameof(Wallpaper.placementAction),
        new[] { typeof(GameLocation), typeof(int), typeof(int), typeof(Farmer) }
    )]
    private static class WallpaperPlacementPatch
    {
        /// <summary>壁纸或地板铺贴成功后触发事件。</summary>
        [HarmonyPostfix]
        private static void Postfix(
            Wallpaper __instance,
            GameLocation? location,
            Farmer? who,
            bool __result
        )
        {
            string category = __instance.isFloor.Value
                ? CategoryFlooring
                : CategoryWallpaper;
            RaiseIfNeeded(category, __instance, location, who, __result);
        }
    }

    /// <summary>确认室内放置成功且由本地玩家执行后，读取物品信息并触发事件。</summary>
    private static void RaiseIfNeeded(
        string category,
        Item item,
        GameLocation? location,
        Farmer? who,
        bool result
    )
    {
        if (
            Context.IsMultiplayer
            || !result
            || Game1.player is null
            || location is null
            || !ReferenceEquals(location, Game1.currentLocation)
            || location.IsOutdoors
        )
        {
            return;
        }

        Farmer? placer = who ?? Game1.player;
        if (!ReferenceEquals(placer, Game1.player))
        {
            return;
        }

        (string ItemId, string ItemName)? itemInfo = GetItemInfo(item);
        if (itemInfo is null)
        {
            return;
        }

        HomeDecorationPlaced?.Invoke(
            null,
            new HomeDecorationEventArgs(category, itemInfo.Value.ItemId, itemInfo.Value.ItemName)
        );
    }

    /// <summary>获取物品的 QualifiedItemId 与显示名称；无法取得物品 ID 时返回 <c>null</c>。</summary>
    private static (string ItemId, string ItemName)? GetItemInfo(Item item)
    {
        string qualifiedItemId = item.QualifiedItemId;
        string itemId = string.IsNullOrEmpty(qualifiedItemId) ? item.ItemId : qualifiedItemId;
        if (string.IsNullOrEmpty(itemId))
        {
            return null;
        }

        string itemName = string.IsNullOrEmpty(item.DisplayName) ? itemId : item.DisplayName;
        return (itemId, itemName);
    }
}
