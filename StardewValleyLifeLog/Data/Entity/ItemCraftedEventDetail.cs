namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// 手工制作事件详情实体，对应数据库 item_crafted_event_details 表的一行记录。
/// </summary>
internal sealed class ItemCraftedEventDetail
{
    /// <summary>详情唯一 ID（对应 <c>id</c>）。新建尚未入库的详情为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>实际产出物品的 QualifiedItemId（对应 <c>item_id</c>）。</summary>
    public string ItemId { get; set; } = string.Empty;

    /// <summary>实际产出物品显示名称（对应 <c>item_name</c>）。</summary>
    public string ItemName { get; set; } = string.Empty;

    /// <summary>本次实际产出数量（对应 <c>quantity</c>）。</summary>
    public int Quantity { get; set; }
}
