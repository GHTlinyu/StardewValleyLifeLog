namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 里程碑事件数据：保存事件分类、贡献包、区域、Joja 项目信息与奖励列表。
/// </summary>
internal sealed class MilestoneEventArgs : EventArgs
{
    internal const string CategoryCommunityCenter = "community_center";
    internal const string CategoryJoja = "joja";

    /// <summary>创建里程碑事件数据。</summary>
    /// <param name="category">事件分类：community_center、joja。</param>
    /// <param name="bundleId">贡献包序号；非贡献包完成时为 <c>null</c>。</param>
    /// <param name="bundleName">贡献包显示名称；非贡献包完成时为 <c>null</c>。</param>
    /// <param name="areaId">区域编号；非区域完成或贡献包完成时为 <c>null</c>。</param>
    /// <param name="areaName">区域显示名称；非区域完成或贡献包完成时为 <c>null</c>。</param>
    /// <param name="projectId">Joja 里程碑标识；非 Joja 事件时为 <c>null</c>。</param>
    /// <param name="projectName">Joja 里程碑显示名称；非 Joja 事件时为 <c>null</c>。</param>
    /// <param name="rewards">本次里程碑的奖励列表。</param>
    public MilestoneEventArgs(
        string category,
        int? bundleId,
        string? bundleName,
        int? areaId,
        string? areaName,
        string? projectId,
        string? projectName,
        IReadOnlyList<MilestoneRewardEventArgs> rewards
    )
    {
        Category = category;
        BundleId = bundleId;
        BundleName = bundleName;
        AreaId = areaId;
        AreaName = areaName;
        ProjectId = projectId;
        ProjectName = projectName;
        Rewards = rewards;
    }

    /// <summary>事件分类：community_center、joja。</summary>
    public string Category { get; }

    /// <summary>贡献包序号；非贡献包完成时为 <c>null</c>。</summary>
    public int? BundleId { get; }

    /// <summary>贡献包显示名称；非贡献包完成时为 <c>null</c>。</summary>
    public string? BundleName { get; }

    /// <summary>区域编号；非区域完成或贡献包完成时为 <c>null</c>。</summary>
    public int? AreaId { get; }

    /// <summary>区域显示名称；非区域完成或贡献包完成时为 <c>null</c>。</summary>
    public string? AreaName { get; }

    /// <summary>Joja 里程碑标识；非 Joja 事件时为 <c>null</c>。</summary>
    public string? ProjectId { get; }

    /// <summary>Joja 里程碑显示名称；非 Joja 事件时为 <c>null</c>。</summary>
    public string? ProjectName { get; }

    /// <summary>本次里程碑的奖励列表。</summary>
    public IReadOnlyList<MilestoneRewardEventArgs> Rewards { get; }
}
