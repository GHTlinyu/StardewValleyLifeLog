namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// 玩家穿搭事件详情实体，对应数据库 player_outfit_changed_event_details 表的一行记录。
/// </summary>
internal sealed class PlayerOutfitChangedEventDetail
{
    /// <summary>详情唯一 ID（对应 <c>id</c>）。新建尚未入库的详情为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>新装备物品的 QualifiedItemId（对应 <c>item_id</c>）；脱下装备、槽位变空时为 <c>null</c>。</summary>
    public string? ItemId { get; set; }

    /// <summary>新装备物品显示名称（对应 <c>item_name</c>）；脱下装备、槽位变空时为 <c>null</c>。</summary>
    public string? ItemName { get; set; }

    /// <summary>被替换或脱下的旧物品 QualifiedItemId（对应 <c>previous_item_id</c>）；原槽位为空时为 <c>null</c>。</summary>
    public string? PreviousItemId { get; set; }

    /// <summary>旧物品显示名称（对应 <c>previous_item_name</c>）；原槽位为空时为 <c>null</c>。</summary>
    public string? PreviousItemName { get; set; }
}
