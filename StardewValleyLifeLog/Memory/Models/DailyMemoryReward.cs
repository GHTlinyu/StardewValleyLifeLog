namespace StardewValleyLifeLog.Memory.Models;

/// <summary>
/// 事件奖励记录（任务奖励、博物馆捐赠奖励、里程碑奖励）。
/// </summary>
internal sealed class DailyMemoryReward
{
    public string RewardType { get; init; } = string.Empty;

    public string? RewardId { get; init; }

    public string? RewardName { get; init; }

    public int Quantity { get; init; }

    public int Quality { get; init; }
}
