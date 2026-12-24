namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// 农作物收获事件详情模型，对应数据库 crop_harvest_event_details 表的一行记录。
/// </summary>
internal sealed class CropHarvestEventDetail
{
    /// <summary>详情唯一 ID（对应 <c>id</c>）。新建尚未入库的详情为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>收获类型：crop、fruit、mushroom、hay、fiber（对应 <c>harvest_type</c>）。</summary>
    public string HarvestType { get; set; } = string.Empty;

    /// <summary>实际获得物品的 QualifiedItemId（对应 <c>item_id</c>）。</summary>
    public string ItemId { get; set; } = string.Empty;

    /// <summary>物品显示名称（对应 <c>item_name</c>）。</summary>
    public string ItemName { get; set; } = string.Empty;

    /// <summary>本次操作实际获得数量（对应 <c>quantity</c>）。</summary>
    public int Quantity { get; set; }

    /// <summary>游戏原始品质整数（对应 <c>quality</c>）。</summary>
    public int Quality { get; set; }
}
