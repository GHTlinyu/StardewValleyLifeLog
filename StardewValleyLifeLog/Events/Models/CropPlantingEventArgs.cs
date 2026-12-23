namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 种植事件数据：保存实际使用的种子、是否种在花盆中与种植瓦片坐标。
/// </summary>
internal sealed class CropPlantingEventArgs : EventArgs
{
    /// <summary>创建种植事件数据。</summary>
    /// <param name="seedId">实际使用的种子 QualifiedItemId（混合种子等保留原种子 ID）。</param>
    /// <param name="seedName">种子显示名称。</param>
    /// <param name="isGardenPot">是否种在花盆中。</param>
    /// <param name="tileX">种植瓦片 X 坐标。</param>
    /// <param name="tileY">种植瓦片 Y 坐标。</param>
    public CropPlantingEventArgs(
        string seedId,
        string seedName,
        bool isGardenPot,
        int tileX,
        int tileY
    )
    {
        SeedId = seedId;
        SeedName = seedName;
        IsGardenPot = isGardenPot;
        TileX = tileX;
        TileY = tileY;
    }

    /// <summary>实际使用的种子 QualifiedItemId（混合种子等保留原种子 ID）。</summary>
    public string SeedId { get; }

    /// <summary>种子显示名称。</summary>
    public string SeedName { get; }

    /// <summary>是否种在花盆中。</summary>
    public bool IsGardenPot { get; }

    /// <summary>种植瓦片 X 坐标。</summary>
    public int TileX { get; }

    /// <summary>种植瓦片 Y 坐标。</summary>
    public int TileY { get; }
}
