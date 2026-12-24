namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// 任务奖励实体，对应数据库 quest_event_rewards 表的一行记录。
/// </summary>
internal sealed class QuestEventReward
{
    /// <summary>奖励记录唯一 ID（对应 <c>id</c>）。新建尚未入库的记录为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>奖励类型（对应 <c>reward_type</c>）：money、item、friendship、gems、mail、reset_event。</summary>
    public string RewardType { get; set; } = string.Empty;

    /// <summary>奖励标识（对应 <c>reward_id</c>）；可为 <c>null</c>。</summary>
    public string? RewardId { get; set; }

    /// <summary>奖励显示名称（对应 <c>reward_name</c>）；可为 <c>null</c>。</summary>
    public string? RewardName { get; set; }

    /// <summary>奖励数量（对应 <c>quantity</c>）。</summary>
    public int Quantity { get; set; }
}
