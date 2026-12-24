namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 任务奖励数据：保存单条任务奖励的类型、标识、名称与数量。
/// </summary>
internal sealed class QuestRewardEventArgs : EventArgs
{
    /// <summary>创建任务奖励数据。</summary>
    /// <param name="rewardType">奖励类型：money、item、friendship、gems、mail、reset_event。</param>
    /// <param name="rewardId">奖励标识（如物品 QualifiedItemId、NPC 内部名、邮件 ID、事件 ID）；可为 <c>null</c>。</param>
    /// <param name="rewardName">奖励显示名称（如物品显示名、NPC 显示名）；可为 <c>null</c>。</param>
    /// <param name="quantity">奖励数量（金币金额、物品数量、好感度点数、宝石数量；邮件与事件为 1）。</param>
    public QuestRewardEventArgs(
        string rewardType,
        string? rewardId,
        string? rewardName,
        int quantity
    )
    {
        RewardType = rewardType;
        RewardId = rewardId;
        RewardName = rewardName;
        Quantity = quantity;
    }

    /// <summary>奖励类型：money、item、friendship、gems、mail、reset_event。</summary>
    public string RewardType { get; }

    /// <summary>奖励标识（如物品 QualifiedItemId、NPC 内部名、邮件 ID、事件 ID）；可为 <c>null</c>。</summary>
    public string? RewardId { get; }

    /// <summary>奖励显示名称（如物品显示名、NPC 显示名）；可为 <c>null</c>。</summary>
    public string? RewardName { get; }

    /// <summary>奖励数量（金币金额、物品数量、好感度点数、宝石数量；邮件与事件为 1）。</summary>
    public int Quantity { get; }
}
