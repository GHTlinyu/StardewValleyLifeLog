namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// NPC 红心事件详情实体，对应数据库 npc_heart_event_details 表的一行记录。
/// </summary>
internal sealed class NpcHeartEventDetail
{
    /// <summary>详情唯一 ID（对应 <c>id</c>）。新建尚未入库的详情为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>NPC 内部名称（对应 <c>npc_id</c>）。</summary>
    public string NpcId { get; set; } = string.Empty;

    /// <summary>NPC 显示名称（对应 <c>npc_name</c>）。</summary>
    public string NpcName { get; set; } = string.Empty;

    /// <summary>事件条件要求的好感度点数（对应 <c>heart_points</c>）。</summary>
    public int HeartPoints { get; set; }

    /// <summary>几心事件（对应 <c>heart_level_event</c>），按 <c>heart_points / 250</c> 向下取整，1 心 = 250 好感度点数。</summary>
    public int HeartLevelEvent { get; set; }
}
