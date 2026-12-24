namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 博物馆捐赠事件数据：保存捐赠物品与本次捐赠触发/解锁的奖励列表。
/// </summary>
internal sealed class MuseumDonationEventArgs : EventArgs
{
    /// <summary>创建博物馆捐赠事件数据。</summary>
    /// <param name="itemId">捐赠物品的 QualifiedItemId。</param>
    /// <param name="itemName">捐赠物品显示名称。</param>
    /// <param name="rewards">本次捐赠触发/解锁的奖励列表。</param>
    public MuseumDonationEventArgs(
        string itemId,
        string itemName,
        IReadOnlyList<MuseumDonationRewardEventArgs> rewards
    )
    {
        ItemId = itemId;
        ItemName = itemName;
        Rewards = rewards;
    }

    /// <summary>捐赠物品的 QualifiedItemId。</summary>
    public string ItemId { get; }

    /// <summary>捐赠物品显示名称。</summary>
    public string ItemName { get; }

    /// <summary>本次捐赠触发/解锁的奖励列表。</summary>
    public IReadOnlyList<MuseumDonationRewardEventArgs> Rewards { get; }
}
