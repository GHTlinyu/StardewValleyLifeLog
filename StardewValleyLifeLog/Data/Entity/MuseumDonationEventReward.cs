namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// 博物馆捐赠奖励实体，对应数据库 museum_donation_event_reward 表的一行记录。
/// </summary>
internal sealed class MuseumDonationEventReward
{
    /// <summary>奖励记录唯一 ID（对应 <c>id</c>）。新建尚未入库的记录为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>游戏 MuseumRewards 奖励 ID（对应 <c>reward_id</c>）。</summary>
    public string RewardId { get; set; } = string.Empty;

    /// <summary>奖励物品的 QualifiedItemId（对应 <c>reward_item_id</c>）；非物品奖励为 <c>null</c>。</summary>
    public string? RewardItemId { get; set; }

    /// <summary>奖励物品显示名称（对应 <c>reward_item_name</c>）；非物品奖励为 <c>null</c>。</summary>
    public string? RewardItemName { get; set; }

    /// <summary>奖励物品数量（对应 <c>quantity</c>）；非物品奖励为 0。</summary>
    public int Quantity { get; set; }
}
