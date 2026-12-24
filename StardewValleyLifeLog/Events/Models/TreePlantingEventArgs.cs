namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 树苗种植事件数据：保存种植的树苗、是否种在花盆中与种植瓦片坐标。
/// </summary>
internal sealed class TreePlantingEventArgs : EventArgs
{
    /// <summary>创建树苗种植事件数据。</summary>
    /// <param name="itemId">实际使用的树苗 QualifiedItemId。</param>
    /// <param name="itemName">树苗显示名称。</param>
    /// <param name="isGardenPot">是否种在花盆中。</param>
    /// <param name="tileX">种植瓦片 X 坐标。</param>
    /// <param name="tileY">种植瓦片 Y 坐标。</param>
    public TreePlantingEventArgs(
        string itemId,
        string itemName,
        bool isGardenPot,
        int tileX,
        int tileY
    )
    {
        ItemId = itemId;
        ItemName = itemName;
        IsGardenPot = isGardenPot;
        TileX = tileX;
        TileY = tileY;
    }

    /// <summary>实际使用的树苗 QualifiedItemId。</summary>
    public string ItemId { get; }

    /// <summary>树苗显示名称。</summary>
    public string ItemName { get; }

    /// <summary>是否种在花盆中。</summary>
    public bool IsGardenPot { get; }

    /// <summary>种植瓦片 X 坐标。</summary>
    public int TileX { get; }

    /// <summary>种植瓦片 Y 坐标。</summary>
    public int TileY { get; }
}
