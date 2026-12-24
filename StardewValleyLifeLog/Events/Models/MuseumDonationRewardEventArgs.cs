namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 博物馆捐赠奖励数据：保存单个奖励的 ID、奖励物品信息与数量。
/// </summary>
internal sealed class MuseumDonationRewardEventArgs : EventArgs
{
    /// <summary>创建博物馆捐赠奖励数据。</summary>
    /// <param name="rewardId">游戏 MuseumRewards 奖励 ID。</param>
    /// <param name="rewardItemId">奖励物品的 QualifiedItemId；非物品奖励为 <c>null</c>。</param>
    /// <param name="rewardItemName">奖励物品显示名称；非物品奖励为 <c>null</c>。</param>
    /// <param name="quantity">奖励物品数量；非物品奖励为 0。</param>
    public MuseumDonationRewardEventArgs(
        string rewardId,
        string? rewardItemId,
        string? rewardItemName,
        int quantity
    )
    {
        RewardId = rewardId;
        RewardItemId = rewardItemId;
        RewardItemName = rewardItemName;
        Quantity = quantity;
    }

    /// <summary>游戏 MuseumRewards 奖励 ID。</summary>
    public string RewardId { get; }

    /// <summary>奖励物品的 QualifiedItemId；非物品奖励为 <c>null</c>。</summary>
    public string? RewardItemId { get; }

    /// <summary>奖励物品显示名称；非物品奖励为 <c>null</c>。</summary>
    public string? RewardItemName { get; }

    /// <summary>奖励物品数量；非物品奖励为 0。</summary>
    public int Quantity { get; }
}
