namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// 物品出售事件详情模型，对应数据库 item_sold_event_details 表的一行记录。
/// </summary>
internal sealed class ItemSoldEventDetail
{
    /// <summary>详情唯一 ID（对应 <c>id</c>）。新建尚未入库的详情为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>物品的 QualifiedItemId（对应 <c>item_id</c>）。</summary>
    public string ItemId { get; set; } = string.Empty;

    /// <summary>物品显示名称（对应 <c>item_name</c>）。</summary>
    public string ItemName { get; set; } = string.Empty;

    /// <summary>出售数量（对应 <c>quantity</c>）。</summary>
    public int Quantity { get; set; }

    /// <summary>物品品质（对应 <c>quality</c>）。</summary>
    public int Quality { get; set; }

    /// <summary>实际单价（对应 <c>unit_price</c>）。</summary>
    public int UnitPrice { get; set; }

    /// <summary>实际总价（对应 <c>total_price</c>）。</summary>
    public int TotalPrice { get; set; }

    /// <summary>交易渠道（对应 <c>channel</c>，shop 或 shipping_bin）。</summary>
    public string Channel { get; set; } = string.Empty;

    /// <summary>商店 ID（对应 <c>shop_id</c>）；出货箱出售时为 <c>null</c>。</summary>
    public string? ShopId { get; set; }

    /// <summary>商店显示名称（对应 <c>shop_name</c>）；出货箱出售时为 <c>null</c>。</summary>
    public string? ShopName { get; set; }
}
