namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// 钓鱼宝箱物品模型，对应数据库 fish_caught_event_treasures 表的一行记录。
/// </summary>
internal sealed class FishCaughtEventTreasure
{
    /// <summary>宝箱物品记录唯一 ID（对应 <c>id</c>）。新建尚未入库的记录为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>物品的 QualifiedItemId（对应 <c>item_id</c>）。</summary>
    public string ItemId { get; set; } = string.Empty;

    /// <summary>物品显示名称（对应 <c>item_name</c>）。</summary>
    public string ItemName { get; set; } = string.Empty;

    /// <summary>物品数量（对应 <c>quantity</c>）。</summary>
    public int Quantity { get; set; }

    /// <summary>物品品质（对应 <c>quality</c>）。</summary>
    public int Quality { get; set; }
}
