namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// 看电视事件详情实体，对应数据库 tv_watched_event_details 表的一行记录。
/// </summary>
internal sealed class TvWatchedEventDetail
{
    /// <summary>详情唯一 ID（对应 <c>id</c>）。新建尚未入库的详情为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>节目英文标识（对应 <c>program_id</c>）。</summary>
    public string ProgramId { get; set; } = string.Empty;

    /// <summary>节目固定中文显示名称（对应 <c>program_name</c>）。</summary>
    public string ProgramName { get; set; } = string.Empty;
}
