namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// 里程碑奖励实体，对应数据库 milestone_event_rewards 表的一行记录。
/// </summary>
internal sealed class MilestoneEventReward
{
    /// <summary>奖励记录唯一 ID（对应 <c>id</c>）。新建尚未入库的记录为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>奖励类型（对应 <c>reward_type</c>）：item、unlock。</summary>
    public string RewardType { get; set; } = string.Empty;

    /// <summary>物品 QualifiedItemId 或解锁标识（对应 <c>reward_id</c>）。</summary>
    public string RewardId { get; set; } = string.Empty;

    /// <summary>物品显示名称或解锁显示名称（对应 <c>reward_name</c>）。</summary>
    public string RewardName { get; set; } = string.Empty;

    /// <summary>奖励数量（对应 <c>quantity</c>）；解锁类固定为 1。</summary>
    public int Quantity { get; set; }

    /// <summary>奖励品质（对应 <c>quality</c>）；解锁类固定为 0。</summary>
    public int Quality { get; set; }
}
