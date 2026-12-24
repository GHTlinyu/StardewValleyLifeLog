namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 社区中心区域完成数据：保存完成区域与是否同时完成整个社区中心。
/// </summary>
internal sealed class AreaCompletedEventArgs : EventArgs
{
    /// <summary>创建社区中心区域完成数据。</summary>
    /// <param name="areaId">区域编号（0~5）。</param>
    /// <param name="areaName">区域显示名称。</param>
    /// <param name="isAllAreasComplete">本次完成后是否所有区域均已完成。</param>
    /// <param name="rewards">区域完成解锁奖励列表。</param>
    public AreaCompletedEventArgs(
        int areaId,
        string areaName,
        bool isAllAreasComplete,
        IReadOnlyList<MilestoneRewardEventArgs> rewards
    )
    {
        AreaId = areaId;
        AreaName = areaName;
        IsAllAreasComplete = isAllAreasComplete;
        Rewards = rewards;
    }

    /// <summary>区域编号（0~5）。</summary>
    public int AreaId { get; }

    /// <summary>区域显示名称。</summary>
    public string AreaName { get; }

    /// <summary>本次完成后是否所有区域均已完成。</summary>
    public bool IsAllAreasComplete { get; }

    /// <summary>区域完成解锁奖励列表。</summary>
    public IReadOnlyList<MilestoneRewardEventArgs> Rewards { get; }
}
