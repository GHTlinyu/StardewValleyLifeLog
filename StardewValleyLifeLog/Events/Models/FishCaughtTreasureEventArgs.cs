namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 钓鱼宝箱物品数据：保存宝箱内单个物品的信息。
/// </summary>
internal sealed class FishCaughtTreasureEventArgs : EventArgs
{
    /// <summary>创建钓鱼宝箱物品数据。</summary>
    /// <param name="itemId">物品的 QualifiedItemId。</param>
    /// <param name="itemName">物品显示名称。</param>
    /// <param name="quantity">物品数量（同物品同品质合并）。</param>
    /// <param name="quality">物品品质（游戏实际品质，没有品质时为 0）。</param>
    public FishCaughtTreasureEventArgs(
        string itemId,
        string itemName,
        int quantity,
        int quality
    )
    {
        ItemId = itemId;
        ItemName = itemName;
        Quantity = quantity;
        Quality = quality;
    }

    /// <summary>物品的 QualifiedItemId。</summary>
    public string ItemId { get; }

    /// <summary>物品显示名称。</summary>
    public string ItemName { get; }

    /// <summary>物品数量（同物品同品质合并）。</summary>
    public int Quantity { get; }

    /// <summary>物品品质（游戏实际品质，没有品质时为 0）。</summary>
    public int Quality { get; }
}
