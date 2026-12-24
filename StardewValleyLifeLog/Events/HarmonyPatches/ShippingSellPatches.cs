using HarmonyLib;
using StardewValley;
using StardewValley.Menus;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 出货箱物品出售事件补丁。SMAPI 未提供出货箱次日结算的成交事件，因此通过 Harmony 在 <see cref="ShippingMenu"/> 构造完成后读取本次实际出货的物品。
/// </summary>
[HarmonyPatch(typeof(ShippingMenu), MethodType.Constructor, new[] { typeof(IList<Item>) })]
internal static class ShippingSellPatches
{
    private const string ShippingBinChannel = "shipping_bin";

    /// <summary>本地玩家出货箱物品在次日结算时触发。</summary>
    public static event EventHandler<ItemSoldEventArgs>? ItemSold;

    /// <summary>在出货结算菜单创建后按物品与品质合并本次出货物品并触发 <see cref="ItemSold"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(IList<Item> items)
    {
        if (items is null)
        {
            return;
        }

        List<ShippingSale> sales = new();
        Dictionary<(string ItemId, int Quality, string ItemName, int UnitPrice), ShippingSale> saleIndexes = new();
        foreach (Item item in items)
        {
            if (item is null || item.Stack <= 0)
            {
                continue;
            }

            int unitPrice = item.sellToStorePrice(-1L);
            if (unitPrice <= 0)
            {
                continue;
            }

            string itemId = item.QualifiedItemId;
            string itemName = string.IsNullOrEmpty(item.DisplayName) ? itemId : item.DisplayName;
            (string ItemId, int Quality, string ItemName, int UnitPrice) key = (
                itemId,
                item.Quality,
                itemName,
                unitPrice
            );
            if (saleIndexes.TryGetValue(key, out ShippingSale? existing))
            {
                existing.Quantity += item.Stack;
            }
            else
            {
                ShippingSale sale = new(itemId, itemName, item.Quality, unitPrice, item.Stack);
                saleIndexes[key] = sale;
                sales.Add(sale);
            }
        }

        foreach (ShippingSale sale in sales)
        {
            ItemSold?.Invoke(
                null,
                new ItemSoldEventArgs(
                    sale.ItemId,
                    sale.ItemName,
                    sale.Quantity,
                    sale.Quality,
                    sale.UnitPrice,
                    sale.UnitPrice * sale.Quantity,
                    ShippingBinChannel,
                    null,
                    null
                )
            );
        }
    }

    /// <summary>按物品与品质合并后的出货销售数据。</summary>
    private sealed class ShippingSale
    {
        public ShippingSale(
            string itemId,
            string itemName,
            int quality,
            int unitPrice,
            int quantity
        )
        {
            ItemId = itemId;
            ItemName = itemName;
            Quality = quality;
            UnitPrice = unitPrice;
            Quantity = quantity;
        }

        public string ItemId { get; }

        public string ItemName { get; }

        public int Quality { get; }

        public int UnitPrice { get; }

        public int Quantity { get; set; }
    }
}
