using HarmonyLib;
using StardewValley;
using StardewValley.Menus;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 商店物品购买事件补丁。SMAPI 未提供商店购买成交事件，因此通过 Harmony 在 <see cref="ShopMenu.tryToPurchaseItem"/> 执行前后根据金币变化获取购买结果。
/// </summary>
[HarmonyPatch(
    typeof(ShopMenu),
    "tryToPurchaseItem",
    new[] { typeof(ISalable), typeof(ISalable), typeof(int), typeof(int), typeof(int) }
)]
internal static class ShopPurchasePatches
{
    /// <summary>本地玩家在商店成功购买物品后触发。</summary>
    public static event EventHandler<ItemPurchasedEventArgs>? ItemPurchased;

    /// <summary>在商店购买执行前记录金币、商品与商店信息。</summary>
    [HarmonyPrefix]
    private static void Prefix(ShopMenu __instance, ISalable item, out PurchaseState? __state)
    {
        __state = null;
        if (__instance.currency != 0 || item is null)
        {
            return;
        }

        if (
            !__instance.itemPriceAndStock.TryGetValue(item, out ItemStockInformation? stockInfo)
            || stockInfo is null
            || !string.IsNullOrEmpty(stockInfo.TradeItem)
            || stockInfo.Price <= 0
            || item.Stack <= 0
        )
        {
            return;
        }

        __state = new PurchaseState(
            Game1.player.Money,
            stockInfo.Price,
            item.Stack,
            item.QualifiedItemId,
            item.DisplayName,
            item.Quality,
            __instance.ShopId,
            GetShopDisplayName(__instance)
        );
    }

    /// <summary>在商店购买执行后根据实际金币支出计算数量与单价并触发 <see cref="ItemPurchased"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(PurchaseState? __state)
    {
        if (__state is null)
        {
            return;
        }

        int moneySpent = __state.MoneyBefore - Game1.player.Money;
        if (moneySpent <= 0)
        {
            return;
        }

        int purchaseSets = moneySpent / __state.Price;
        int quantity = purchaseSets * __state.StackPerPurchase;
        if (purchaseSets <= 0 || quantity <= 0)
        {
            return;
        }

        int unitPrice = moneySpent / quantity;
        ItemPurchased?.Invoke(
            null,
            new ItemPurchasedEventArgs(
                __state.ItemId,
                __state.ItemName,
                quantity,
                __state.Quality,
                unitPrice,
                moneySpent,
                __state.ShopId,
                __state.ShopName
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

    /// <summary>一次商店购买尝试执行前的快照数据。</summary>
    private sealed class PurchaseState
    {
        public PurchaseState(
            int moneyBefore,
            int price,
            int stackPerPurchase,
            string itemId,
            string itemName,
            int quality,
            string shopId,
            string shopName
        )
        {
            MoneyBefore = moneyBefore;
            Price = price;
            StackPerPurchase = stackPerPurchase;
            ItemId = itemId;
            ItemName = itemName;
            Quality = quality;
            ShopId = shopId;
            ShopName = shopName;
        }

        public int MoneyBefore { get; }

        public int Price { get; }

        public int StackPerPurchase { get; }

        public string ItemId { get; }

        public string ItemName { get; }

        public int Quality { get; }

        public string ShopId { get; }

        public string ShopName { get; }
    }
}
