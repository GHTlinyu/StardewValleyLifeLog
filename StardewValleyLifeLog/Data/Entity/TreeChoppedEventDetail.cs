namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// 伐木事件详情模型，对应数据库 tree_chopped_event_details 表的一行记录。
/// </summary>
internal sealed class TreeChoppedEventDetail
{
    /// <summary>详情唯一 ID（对应 <c>id</c>）。新建尚未入库的详情为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>树木类型中文名称（对应 <c>tree_type</c>）。</summary>
    public string TreeType { get; set; } = string.Empty;
}
