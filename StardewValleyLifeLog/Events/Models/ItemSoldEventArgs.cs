namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 物品出售事件数据：保存出售物品、数量、品质、价格与交易渠道信息。
/// </summary>
internal sealed class ItemSoldEventArgs : EventArgs
{
    /// <summary>创建物品出售事件数据。</summary>
    /// <param name="itemId">物品的 QualifiedItemId。</param>
    /// <param name="itemName">物品显示名称。</param>
    /// <param name="quantity">出售数量。</param>
    /// <param name="quality">物品品质（游戏原始品质整数，如 0/1/2/4）。</param>
    /// <param name="unitPrice">实际单价。</param>
    /// <param name="totalPrice">实际总价（实际金币收入）。</param>
    /// <param name="channel">交易渠道（shop 或 shipping_bin）。</param>
    /// <param name="shopId">商店 ID；出货箱出售时为 <c>null</c>。</param>
    /// <param name="shopName">商店显示名称；出货箱出售时为 <c>null</c>。</param>
    public ItemSoldEventArgs(
        string itemId,
        string itemName,
        int quantity,
        int quality,
        int unitPrice,
        int totalPrice,
        string channel,
        string? shopId,
        string? shopName
    )
    {
        ItemId = itemId;
        ItemName = itemName;
        Quantity = quantity;
        Quality = quality;
        UnitPrice = unitPrice;
        TotalPrice = totalPrice;
        Channel = channel;
        ShopId = shopId;
        ShopName = shopName;
    }

    /// <summary>物品的 QualifiedItemId。</summary>
    public string ItemId { get; }

    /// <summary>物品显示名称。</summary>
    public string ItemName { get; }

    /// <summary>出售数量。</summary>
    public int Quantity { get; }

    /// <summary>物品品质（游戏原始品质整数，如 0/1/2/4）。</summary>
    public int Quality { get; }

    /// <summary>实际单价。</summary>
    public int UnitPrice { get; }

    /// <summary>实际总价（实际金币收入）。</summary>
    public int TotalPrice { get; }

    /// <summary>交易渠道（shop 或 shipping_bin）。</summary>
    public string Channel { get; }

    /// <summary>商店 ID；出货箱出售时为 <c>null</c>。</summary>
    public string? ShopId { get; }

    /// <summary>商店显示名称；出货箱出售时为 <c>null</c>。</summary>
    public string? ShopName { get; }
}
