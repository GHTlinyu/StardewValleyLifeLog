namespace StardewValleyLifeLog.Memory.Models;

/// <summary>
/// 物品及数量（事件详情中的单个物品或掉落物 / 宝箱物品记录）。
/// </summary>
internal sealed class DailyMemoryItemStack
{
    public string ItemId { get; init; } = string.Empty;

    public string ItemName { get; init; } = string.Empty;

    public int Quantity { get; init; }

    public int Quality { get; init; }
}
