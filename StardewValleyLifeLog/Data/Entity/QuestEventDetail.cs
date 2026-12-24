namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// 任务事件详情实体，对应数据库 quest_event_details 表的一行记录。
/// </summary>
internal sealed class QuestEventDetail
{
    /// <summary>详情唯一 ID（对应 <c>id</c>）。新建尚未入库的详情为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>任务唯一 ID（对应 <c>quest_id</c>）。</summary>
    public string QuestId { get; set; } = string.Empty;

    /// <summary>任务名称（对应 <c>quest_name</c>）。</summary>
    public string QuestName { get; set; } = string.Empty;

    /// <summary>任务描述（对应 <c>quest_description</c>）。</summary>
    public string QuestDescription { get; set; } = string.Empty;

    /// <summary>当前目标文本（对应 <c>current_objective</c>）。</summary>
    public string CurrentObjective { get; set; } = string.Empty;

    /// <summary>发布者或目标 NPC 内部名（对应 <c>npc_id</c>）；没有关联 NPC 时为 <c>null</c>。</summary>
    public string? NpcId { get; set; }

    /// <summary>发布者或目标 NPC 显示名称（对应 <c>npc_name</c>）；没有关联 NPC 时为 <c>null</c>。</summary>
    public string? NpcName { get; set; }

    /// <summary>任务状态（对应 <c>status</c>）：completed、failed。</summary>
    public string Status { get; set; } = string.Empty;
}
