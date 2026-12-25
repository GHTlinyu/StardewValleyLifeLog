namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// NPC 好感度变化事件详情实体，对应数据库 npc_friendship_changed_event_details 表的一行记录。
/// </summary>
internal sealed class NpcFriendshipChangedEventDetail
{
    /// <summary>详情唯一 ID（对应 <c>id</c>）。新建尚未入库的详情为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>NPC 内部名称（对应 <c>npc_id</c>）。</summary>
    public string NpcId { get; set; } = string.Empty;

    /// <summary>NPC 显示名称（对应 <c>npc_name</c>）。</summary>
    public string NpcName { get; set; } = string.Empty;

    /// <summary>变化前好感度点数（对应 <c>friendship_before</c>）。</summary>
    public int FriendshipBefore { get; set; }

    /// <summary>变化后好感度点数（对应 <c>friendship_after</c>）。</summary>
    public int FriendshipAfter { get; set; }

    /// <summary>实际好感度变化值（对应 <c>friendship_change</c>）。</summary>
    public int FriendshipChange { get; set; }

    /// <summary>变化来源（对应 <c>change_reason</c>）。</summary>
    public string ChangeReason { get; set; } = string.Empty;
}
