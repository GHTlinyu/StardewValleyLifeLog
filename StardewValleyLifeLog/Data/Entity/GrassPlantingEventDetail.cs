namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// 草籽种植事件详情模型，对应数据库 grass_planting_event_details 表的一行记录。
/// </summary>
internal sealed class GrassPlantingEventDetail
{
    /// <summary>详情唯一 ID（对应 <c>id</c>）。新建尚未入库的详情为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>实际使用的草籽 QualifiedItemId（对应 <c>item_id</c>）。</summary>
    public string ItemId { get; set; } = string.Empty;

    /// <summary>草籽显示名称（对应 <c>item_name</c>）。</summary>
    public string ItemName { get; set; } = string.Empty;
}
