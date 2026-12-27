namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// NPC 送礼事件详情实体，对应数据库 npc_gift_event_details 表的一行记录。
/// </summary>
internal sealed class NpcGiftEventDetail
{
    /// <summary>详情唯一 ID（对应 <c>id</c>）。新建尚未入库的详情为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>NPC 内部名称（对应 <c>npc_id</c>）。</summary>
    public string NpcId { get; set; } = string.Empty;

    /// <summary>NPC 显示名称（对应 <c>npc_name</c>）。</summary>
    public string NpcName { get; set; } = string.Empty;

    /// <summary>礼物 QualifiedItemId（对应 <c>item_id</c>）。</summary>
    public string ItemId { get; set; } = string.Empty;

    /// <summary>礼物显示名称（对应 <c>item_name</c>）。</summary>
    public string ItemName { get; set; } = string.Empty;

    /// <summary>礼物品质（对应 <c>quality</c>）。</summary>
    public int Quality { get; set; }

    /// <summary>NPC 喜好反应（对应 <c>reaction</c>）：love、like、neutral、dislike、hate、special。</summary>
    public string Reaction { get; set; } = string.Empty;

    /// <summary>NPC 回应文本（对应 <c>response_text</c>）；不记录回应文本时为 <c>null</c>。</summary>
    public string? ResponseText { get; set; }
}
