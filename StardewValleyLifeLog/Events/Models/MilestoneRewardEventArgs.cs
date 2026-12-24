namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 里程碑奖励数据：保存单条奖励的类型、标识、名称、数量与品质。
/// </summary>
internal sealed class MilestoneRewardEventArgs : EventArgs
{
    internal const string RewardTypeItem = "item";
    internal const string RewardTypeUnlock = "unlock";

    /// <summary>创建里程碑奖励数据。</summary>
    /// <param name="rewardType">奖励类型：item（物品奖励）、unlock（解锁类奖励）。</param>
    /// <param name="rewardId">物品 QualifiedItemId 或解锁标识（如 ccPantry、ccMovieTheater）。</param>
    /// <param name="rewardName">物品显示名称或解锁显示名称。</param>
    /// <param name="quantity">物品数量；解锁类固定为 1。</param>
    /// <param name="quality">物品品质；解锁类固定为 0。</param>
    public MilestoneRewardEventArgs(
        string rewardType,
        string rewardId,
        string rewardName,
        int quantity,
        int quality
    )
    {
        RewardType = rewardType;
        RewardId = rewardId;
        RewardName = rewardName;
        Quantity = quantity;
        Quality = quality;
    }

    /// <summary>奖励类型：item、unlock。</summary>
    public string RewardType { get; }

    /// <summary>物品 QualifiedItemId 或解锁标识。</summary>
    public string RewardId { get; }

    /// <summary>物品显示名称或解锁显示名称。</summary>
    public string RewardName { get; }

    /// <summary>物品数量；解锁类固定为 1。</summary>
    public int Quantity { get; }

    /// <summary>物品品质；解锁类固定为 0。</summary>
    public int Quality { get; }
}
