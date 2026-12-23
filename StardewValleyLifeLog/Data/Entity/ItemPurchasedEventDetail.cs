namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// 物品购买事件详情模型，对应数据库 item_purchased_event_details 表的一行记录。
/// </summary>
internal sealed class ItemPurchasedEventDetail
{
    /// <summary>详情唯一 ID（对应 <c>id</c>）。新建尚未入库的详情为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>物品 ID（对应 <c>item_id</c>）。</summary>
    public string ItemId { get; set; } = string.Empty;

    /// <summary>物品显示名称（对应 <c>item_name</c>）。</summary>
    public string ItemName { get; set; } = string.Empty;

    /// <summary>购买数量（对应 <c>quantity</c>）。</summary>
    public int Quantity { get; set; }

    /// <summary>物品品质（对应 <c>quality</c>）。</summary>
    public int Quality { get; set; }

    /// <summary>实际单价（对应 <c>unit_price</c>）。</summary>
    public int UnitPrice { get; set; }

    /// <summary>实际总价（对应 <c>total_price</c>）。</summary>
    public int TotalPrice { get; set; }

    /// <summary>商店 ID（对应 <c>shop_id</c>）。</summary>
    public string ShopId { get; set; } = string.Empty;

    /// <summary>商店显示名称（对应 <c>shop_name</c>）。</summary>
    public string ShopName { get; set; } = string.Empty;
}
