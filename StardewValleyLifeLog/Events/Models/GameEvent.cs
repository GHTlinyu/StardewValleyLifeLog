namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 游戏事件模型，对应数据库 game_events 表的一行记录。
/// </summary>
internal sealed class GameEvent
{
    /// <summary>事件唯一 ID（对应 <c>id</c>）。新建尚未入库的事件为 0。</summary>
    public int Id { get; set; }

    /// <summary>事件类型，如 item_purchased（对应 <c>event_type</c>）。</summary>
    public string EventType { get; set; } = string.Empty;

    /// <summary>行为分类，如 economy、combat 或锄头挖掘的 tillage、artifact_spot、wild_digging、empty_dig（对应 <c>category</c>）。</summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>所属存档（对应 <c>save_id</c>）。</summary>
    public string SaveId { get; set; } = string.Empty;

    /// <summary>所属游戏日期（对应 <c>game_day</c>）。</summary>
    public string GameDay { get; set; } = string.Empty;

    /// <summary>游戏内时间（对应 <c>game_time</c>）。</summary>
    public string GameTime { get; set; } = string.Empty;

    /// <summary>现实时间，便于排查和排序（对应 <c>occurred_at</c>）。</summary>
    public DateTime OccurredAt { get; set; }

    /// <summary>农场类型（对应 <c>which_farm</c>，数据库默认空字符串）。</summary>
    public string WhichFarm { get; set; } = string.Empty;

    /// <summary>地图名称（对应 <c>location_name</c>，可为 null）。</summary>
    public string? LocationName { get; set; }

    /// <summary>发生事件时的瓦片 X 坐标（对应 <c>tile_x</c>，可为 null）。</summary>
    public int? TileX { get; set; }

    /// <summary>发生事件时的瓦片 Y 坐标（对应 <c>tile_y</c>，可为 null）。</summary>
    public int? TileY { get; set; }

    /// <summary>事件发生地点上下文的天气代码（对应 <c>weather</c>，可为 null）。</summary>
    public string? Weather { get; set; }

    /// <summary>玩家当天运势值（对应 <c>daily_luck</c>，可为 null）。</summary>
    public double? DailyLuck { get; set; }
}
