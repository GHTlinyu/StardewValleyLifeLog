namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 草籽种植事件数据：保存放置的草籽与放置瓦片坐标。
/// </summary>
internal sealed class GrassPlantingEventArgs : EventArgs
{
    /// <summary>创建草籽种植事件数据。</summary>
    /// <param name="itemId">实际使用的草籽 QualifiedItemId。</param>
    /// <param name="itemName">草籽显示名称。</param>
    /// <param name="tileX">放置瓦片 X 坐标。</param>
    /// <param name="tileY">放置瓦片 Y 坐标。</param>
    public GrassPlantingEventArgs(string itemId, string itemName, int tileX, int tileY)
    {
        ItemId = itemId;
        ItemName = itemName;
        TileX = tileX;
        TileY = tileY;
    }

    /// <summary>实际使用的草籽 QualifiedItemId。</summary>
    public string ItemId { get; }

    /// <summary>草籽显示名称。</summary>
    public string ItemName { get; }

    /// <summary>放置瓦片 X 坐标。</summary>
    public int TileX { get; }

    /// <summary>放置瓦片 Y 坐标。</summary>
    public int TileY { get; }
}
