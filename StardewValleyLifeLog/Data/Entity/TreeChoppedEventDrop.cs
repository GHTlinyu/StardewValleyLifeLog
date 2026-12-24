namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// 伐木物品掉落实体，对应数据库 tree_chopped_event_drops 表的一行记录。
/// </summary>
internal sealed class TreeChoppedEventDrop
{
    /// <summary>掉落记录唯一 ID（对应 <c>id</c>）。新建尚未入库的记录为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>实际获得物品的 QualifiedItemId（对应 <c>item_id</c>）。</summary>
    public string ItemId { get; set; } = string.Empty;

    /// <summary>物品显示名称（对应 <c>item_name</c>）。</summary>
    public string ItemName { get; set; } = string.Empty;

    /// <summary>本次实际获得数量（对应 <c>quantity</c>）。</summary>
    public int Quantity { get; set; }

    /// <summary>游戏原始品质整数（对应 <c>quality</c>）。</summary>
    public int Quality { get; set; }
}
