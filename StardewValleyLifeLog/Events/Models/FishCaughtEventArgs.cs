namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 钓鱼事件数据：保存钓鱼结果分类、钓起物品、数量、品质、尺寸、完美与宝箱信息、耗时及宝箱物品。
/// </summary>
internal sealed class FishCaughtEventArgs : EventArgs
{
    /// <summary>创建钓鱼事件数据。</summary>
    /// <param name="category">钓鱼结果分类：success、escaped、failed。</param>
    /// <param name="itemId">钓起物品的 QualifiedItemId；失败或逃脱时为 <c>null</c>。</param>
    /// <param name="itemName">物品显示名称；失败或逃脱时为 <c>null</c>。</param>
    /// <param name="quantity">实际获得数量；失败或逃脱时为 0。</param>
    /// <param name="quality">实际品质；失败或逃脱时为 0。</param>
    /// <param name="fishSize">鱼的尺寸（厘米，按游戏内公制显示换算并四舍五入）；非鱼类、失败或逃脱时为 <c>null</c>。</param>
    /// <param name="isPerfect">是否完美钓鱼。</param>
    /// <param name="hasTreasure">是否获得宝箱。</param>
    /// <param name="durationSeconds">从抛竿到成功钓起的耗时（秒）；失败或逃脱时为 <c>null</c>。</param>
    /// <param name="treasures">宝箱内物品列表。</param>
    public FishCaughtEventArgs(
        string category,
        string? itemId,
        string? itemName,
        int quantity,
        int quality,
        int? fishSize,
        bool isPerfect,
        bool hasTreasure,
        double? durationSeconds,
        IReadOnlyList<FishCaughtTreasureEventArgs> treasures
    )
    {
        Category = category;
        ItemId = itemId;
        ItemName = itemName;
        Quantity = quantity;
        Quality = quality;
        FishSize = fishSize;
        IsPerfect = isPerfect;
        HasTreasure = hasTreasure;
        DurationSeconds = durationSeconds;
        Treasures = treasures;
    }

    /// <summary>钓鱼结果分类：success、escaped、failed。</summary>
    public string Category { get; }

    /// <summary>钓起物品的 QualifiedItemId；失败或逃脱时为 <c>null</c>。</summary>
    public string? ItemId { get; }

    /// <summary>物品显示名称；失败或逃脱时为 <c>null</c>。</summary>
    public string? ItemName { get; }

    /// <summary>实际获得数量；失败或逃脱时为 0。</summary>
    public int Quantity { get; }

    /// <summary>实际品质；失败或逃脱时为 0。</summary>
    public int Quality { get; }

    /// <summary>鱼的尺寸（厘米，按游戏内公制显示换算并四舍五入）；非鱼类、失败或逃脱时为 <c>null</c>。</summary>
    public int? FishSize { get; }

    /// <summary>是否完美钓鱼。</summary>
    public bool IsPerfect { get; }

    /// <summary>是否获得宝箱。</summary>
    public bool HasTreasure { get; }

    /// <summary>从抛竿到成功钓起的耗时（秒）；失败或逃脱时为 <c>null</c>。</summary>
    public double? DurationSeconds { get; }

    /// <summary>宝箱内物品列表。</summary>
    public IReadOnlyList<FishCaughtTreasureEventArgs> Treasures { get; }
}
