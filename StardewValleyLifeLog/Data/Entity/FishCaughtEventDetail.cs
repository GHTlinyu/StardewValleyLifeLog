namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// 钓鱼事件详情模型，对应数据库 fish_caught_event_details 表的一行记录。
/// </summary>
internal sealed class FishCaughtEventDetail
{
    /// <summary>详情唯一 ID（对应 <c>id</c>）。新建尚未入库的详情为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>钓起物品的 QualifiedItemId（对应 <c>item_id</c>）；失败或逃脱时为 <c>null</c>。</summary>
    public string? ItemId { get; set; }

    /// <summary>物品显示名称（对应 <c>item_name</c>）；失败或逃脱时为 <c>null</c>。</summary>
    public string? ItemName { get; set; }

    /// <summary>实际获得数量（对应 <c>quantity</c>）；失败或逃脱时为 0。</summary>
    public int Quantity { get; set; }

    /// <summary>实际品质（对应 <c>quality</c>）；失败或逃脱时为 0。</summary>
    public int Quality { get; set; }

    /// <summary>鱼的尺寸，单位为厘米（对应 <c>fish_size</c>）；非鱼类、失败或逃脱时为 <c>null</c>。</summary>
    public int? FishSize { get; set; }

    /// <summary>是否完美钓鱼（对应 <c>is_perfect</c>）。</summary>
    public bool IsPerfect { get; set; }

    /// <summary>是否获得宝箱（对应 <c>has_treasure</c>）。</summary>
    public bool HasTreasure { get; set; }

    /// <summary>从抛竿到成功钓起的耗时秒数（对应 <c>duration_seconds</c>）；失败或逃脱时为 <c>null</c>。</summary>
    public double? DurationSeconds { get; set; }
}
