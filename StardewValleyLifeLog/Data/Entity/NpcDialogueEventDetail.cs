namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// NPC 对话事件详情模型，对应数据库 npc_dialogue_event_details 表的一行记录。
/// </summary>
internal sealed class NpcDialogueEventDetail
{
    /// <summary>详情唯一 ID（对应 <c>id</c>）。新建尚未入库的详情为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>NPC 内部名称（对应 <c>npc_name</c>）。</summary>
    public string NpcName { get; set; } = string.Empty;

    /// <summary>NPC 显示名称（对应 <c>npc_display_name</c>）。</summary>
    public string NpcDisplayName { get; set; } = string.Empty;

    /// <summary>当前这条对话内容（对应 <c>dialogue_text</c>）。</summary>
    public string DialogueText { get; set; } = string.Empty;
}
