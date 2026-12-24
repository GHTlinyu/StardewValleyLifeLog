namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 物品购买事件数据：保存购买物品、数量、品质、价格与商店信息。
/// </summary>
internal sealed class ItemPurchasedEventArgs : EventArgs
{
    /// <summary>创建物品购买事件数据。</summary>
    /// <param name="itemId">物品 ID（普通物品为 QualifiedItemId；建筑为建筑类型 ID；动物为动物类型 ID）。</param>
    /// <param name="itemName">物品显示名称。</param>
    /// <param name="quantity">购买数量。</param>
    /// <param name="quality">物品品质（游戏原始品质整数，如 0/1/2/4）。</param>
    /// <param name="unitPrice">实际单价。</param>
    /// <param name="totalPrice">实际总价（实际金币支出）。</param>
    /// <param name="shopId">商店 ID。</param>
    /// <param name="shopName">商店显示名称。</param>
    public ItemPurchasedEventArgs(
        string itemId,
        string itemName,
        int quantity,
        int quality,
        int unitPrice,
        int totalPrice,
        string shopId,
        string shopName
    )
    {
        ItemId = itemId;
        ItemName = itemName;
        Quantity = quantity;
        Quality = quality;
        UnitPrice = unitPrice;
        TotalPrice = totalPrice;
        ShopId = shopId;
        ShopName = shopName;
    }

    /// <summary>物品 ID（普通物品为 QualifiedItemId；建筑为建筑类型 ID；动物为动物类型 ID）。</summary>
    public string ItemId { get; }

    /// <summary>物品显示名称。</summary>
    public string ItemName { get; }

    /// <summary>购买数量。</summary>
    public int Quantity { get; }

    /// <summary>物品品质（游戏原始品质整数，如 0/1/2/4）。</summary>
    public int Quality { get; }

    /// <summary>实际单价。</summary>
    public int UnitPrice { get; }

    /// <summary>实际总价（实际金币支出）。</summary>
    public int TotalPrice { get; }

    /// <summary>商店 ID。</summary>
    public string ShopId { get; }

    /// <summary>商店显示名称。</summary>
    public string ShopName { get; }
}
