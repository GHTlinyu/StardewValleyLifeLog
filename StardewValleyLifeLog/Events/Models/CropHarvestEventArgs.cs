namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 农作物收获事件数据：保存收获类型（映射到 <see cref="GameEvent.Category"/>）、主要收获物、数量、品质与收获瓦片坐标。
/// </summary>
internal sealed class CropHarvestEventArgs : EventArgs
{
    /// <summary>创建农作物收获事件数据。</summary>
    /// <param name="category">收获类型（映射到 <see cref="GameEvent.Category"/>）：crop、fruit、mushroom。</param>
    /// <param name="itemId">实际获得物品的 QualifiedItemId。</param>
    /// <param name="itemName">物品显示名称。</param>
    /// <param name="quantity">本次操作实际获得数量。</param>
    /// <param name="quality">游戏原始品质整数；没有品质时为 0。</param>
    /// <param name="tileX">收获来源瓦片 X 坐标。</param>
    /// <param name="tileY">收获来源瓦片 Y 坐标。</param>
    public CropHarvestEventArgs(
        string category,
        string itemId,
        string itemName,
        int quantity,
        int quality,
        int tileX,
        int tileY
    )
    {
        Category = category;
        ItemId = itemId;
        ItemName = itemName;
        Quantity = quantity;
        Quality = quality;
        TileX = tileX;
        TileY = tileY;
    }

    /// <summary>收获类型（映射到 <see cref="GameEvent.Category"/>）：crop、fruit、mushroom。</summary>
    public string Category { get; }

    /// <summary>实际获得物品的 QualifiedItemId。</summary>
    public string ItemId { get; }

    /// <summary>物品显示名称。</summary>
    public string ItemName { get; }

    /// <summary>本次操作实际获得数量。</summary>
    public int Quantity { get; }

    /// <summary>游戏原始品质整数；没有品质时为 0。</summary>
    public int Quality { get; }

    /// <summary>收获来源瓦片 X 坐标。</summary>
    public int TileX { get; }

    /// <summary>收获来源瓦片 Y 坐标。</summary>
    public int TileY { get; }
}
