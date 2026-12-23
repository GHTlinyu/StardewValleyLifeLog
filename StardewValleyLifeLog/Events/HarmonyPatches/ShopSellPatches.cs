using HarmonyLib;
using StardewValley;
using StardewValley.Menus;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 商店物品出售事件补丁。SMAPI 未提供商店出售成交事件，因此通过 Harmony 在 <see cref="ShopMenu.AddBuybackItem"/> 执行后获取商店出售结果。
/// </summary>
[HarmonyPatch(typeof(ShopMenu), nameof(ShopMenu.AddBuybackItem))]
internal static class ShopSellPatches
{
    private const string ShopChannel = "shop";

    /// <summary>本地玩家在商店成功出售物品后触发。</summary>
    public static event EventHandler<ItemSoldEventArgs>? ItemSold;

    /// <summary>在商店把物品加入回购列表后触发 <see cref="ItemSold"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(
        ShopMenu __instance,
        ISalable sold_item,
        int sell_unit_price,
        int stack
    )
    {
        if (
            __instance.currency != 0
            || sold_item is null
            || stack <= 0
            || sell_unit_price <= 0
        )
        {
            return;
        }

        int totalPrice = sell_unit_price * stack;
        if (totalPrice <= 0)
        {
            return;
        }

        string itemName = string.IsNullOrEmpty(sold_item.DisplayName)
            ? sold_item.QualifiedItemId
            : sold_item.DisplayName;
        ItemSold?.Invoke(
            null,
            new ItemSoldEventArgs(
                sold_item.QualifiedItemId,
                itemName,
                stack,
                sold_item.Quality,
                sell_unit_price,
                totalPrice,
                ShopChannel,
                __instance.ShopId,
                GetShopDisplayName(__instance)
            )
        );
    }

    /// <summary>获取商店显示名称：优先取商店所有者 NPC 的显示名称，否则回退为商店 ID。</summary>
    private static string GetShopDisplayName(ShopMenu shopMenu)
    {
        if (shopMenu.ShopData?.Owners != null)
        {
            foreach (var ownerData in shopMenu.ShopData.Owners)
            {
                NPC? owner = Game1.getCharacterFromName(ownerData.Name);
                if (owner != null && !string.IsNullOrEmpty(owner.displayName))
                {
                    return owner.displayName;
                }
            }
        }

        return shopMenu.ShopId;
    }
}
