namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// 翻垃圾桶事件详情模型，对应数据库 trash_can_search_event_details 表的一行记录。
/// </summary>
internal sealed class TrashCanSearchEventDetail
{
    /// <summary>详情唯一 ID（对应 <c>id</c>）。新建尚未入库的详情为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>垃圾桶 ID（对应 <c>trash_can_id</c>）。</summary>
    public string TrashCanId { get; set; } = string.Empty;

    /// <summary>找到物品的 QualifiedItemId（对应 <c>item_id</c>）；未找到时为 <c>null</c>。</summary>
    public string? ItemId { get; set; }

    /// <summary>物品显示名称（对应 <c>item_name</c>）；未找到时为 <c>null</c>。</summary>
    public string? ItemName { get; set; }

    /// <summary>物品数量（对应 <c>quantity</c>）；未找到时为 0。</summary>
    public int Quantity { get; set; }

    /// <summary>物品品质（对应 <c>quality</c>）；未找到时为 0。</summary>
    public int Quality { get; set; }

    /// <summary>是否超级成功（对应 <c>is_mega_success</c>）。</summary>
    public bool IsMegaSuccess { get; set; }

    /// <summary>是否双重超级成功（对应 <c>is_double_mega_success</c>）。</summary>
    public bool IsDoubleMegaSuccess { get; set; }

    /// <summary>目击 NPC 内部名（对应 <c>witness_npc_id</c>）；未发现时为 <c>null</c>。</summary>
    public string? WitnessNpcId { get; set; }

    /// <summary>目击 NPC 显示名称（对应 <c>witness_npc_name</c>）；未发现时为 <c>null</c>。</summary>
    public string? WitnessNpcName { get; set; }

    /// <summary>实际好感度变化值（对应 <c>friendship_change</c>）；未发现时为 <c>null</c>。</summary>
    public int? FriendshipChange { get; set; }
}
