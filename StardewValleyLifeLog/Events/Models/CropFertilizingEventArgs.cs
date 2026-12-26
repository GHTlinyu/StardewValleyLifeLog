namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 农作物施肥事件数据：保存使用的肥料、施肥瓦片上的作物与是否花盆施肥。
/// </summary>
internal sealed class CropFertilizingEventArgs : EventArgs
{
    /// <summary>创建农作物施肥事件数据。</summary>
    /// <param name="fertilizerId">实际使用的肥料 QualifiedItemId。</param>
    /// <param name="fertilizerName">肥料显示名称。</param>
    /// <param name="cropItemId">施肥瓦片上作物的收获物 QualifiedItemId；无作物时为 null。</param>
    /// <param name="cropItemName">施肥瓦片上作物的收获物显示名称；无作物时为 null。</param>
    /// <param name="isGardenPot">是否在花盆中施肥。</param>
    /// <param name="tileX">施肥瓦片 X 坐标。</param>
    /// <param name="tileY">施肥瓦片 Y 坐标。</param>
    public CropFertilizingEventArgs(
        string fertilizerId,
        string fertilizerName,
        string? cropItemId,
        string? cropItemName,
        bool isGardenPot,
        int tileX,
        int tileY
    )
    {
        FertilizerId = fertilizerId;
        FertilizerName = fertilizerName;
        CropItemId = cropItemId;
        CropItemName = cropItemName;
        IsGardenPot = isGardenPot;
        TileX = tileX;
        TileY = tileY;
    }

    /// <summary>实际使用的肥料 QualifiedItemId。</summary>
    public string FertilizerId { get; }

    /// <summary>肥料显示名称。</summary>
    public string FertilizerName { get; }

    /// <summary>施肥瓦片上作物的收获物 QualifiedItemId；无作物时为 <c>null</c>。</summary>
    public string? CropItemId { get; }

    /// <summary>施肥瓦片上作物的收获物显示名称；无作物时为 <c>null</c>。</summary>
    public string? CropItemName { get; }

    /// <summary>是否在花盆中施肥。</summary>
    public bool IsGardenPot { get; }

    /// <summary>施肥瓦片 X 坐标。</summary>
    public int TileX { get; }

    /// <summary>施肥瓦片 Y 坐标。</summary>
    public int TileY { get; }
}
