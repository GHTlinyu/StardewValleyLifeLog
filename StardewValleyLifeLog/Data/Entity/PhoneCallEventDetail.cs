namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// 通电话事件详情实体，对应数据库 phone_call_event_details 表的一行记录。
/// </summary>
internal sealed class PhoneCallEventDetail
{
    /// <summary>详情唯一 ID（对应 <c>id</c>）。新建尚未入库的详情为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>电话对象 NPC 内部名（对应 <c>npc_id</c>）；来电无法识别身份时为 <c>null</c>。</summary>
    public string? NpcId { get; set; }

    /// <summary>电话对象 NPC 显示名（对应 <c>npc_name</c>）；来电无法识别身份时为 <c>null</c>。</summary>
    public string? NpcName { get; set; }

    /// <summary>通话事项原始标识（对应 <c>action_id</c>）。</summary>
    public string ActionId { get; set; } = string.Empty;

    /// <summary>通话事项显示名称（对应 <c>action_name</c>）。</summary>
    public string ActionName { get; set; } = string.Empty;
}
