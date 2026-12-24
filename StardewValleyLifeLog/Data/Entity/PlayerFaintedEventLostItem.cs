namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// 玩家晕倒/击倒损失物品实体，对应数据库 player_fainted_event_lost_items 表的一行记录。
/// </summary>
internal sealed class PlayerFaintedEventLostItem
{
    /// <summary>记录唯一 ID（对应 <c>id</c>）。新建尚未入库的记录为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>丢失物品的 QualifiedItemId（对应 <c>item_id</c>）；金币损失为 <c>(O)GoldCoin</c>。</summary>
    public string ItemId { get; set; } = string.Empty;

    /// <summary>物品显示名称（对应 <c>item_name</c>）；金币损失为 <c>金币</c>。</summary>
    public string ItemName { get; set; } = string.Empty;

    /// <summary>丢失数量（对应 <c>quantity</c>）；金币损失为损失金币金额。</summary>
    public int Quantity { get; set; }

    /// <summary>游戏原始品质整数（对应 <c>quality</c>）；金币损失为 0。</summary>
    public int Quality { get; set; }
}
