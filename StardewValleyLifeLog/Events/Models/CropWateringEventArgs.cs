namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 农作物浇水事件数据：保存浇水瓦片上的作物、水壶等级、是否蓄力、体力消耗与是否花盆浇水。
/// </summary>
internal sealed class CropWateringEventArgs : EventArgs
{
    /// <summary>创建农作物浇水事件数据。</summary>
    /// <param name="cropItemId">浇水瓦片上作物的收获物 QualifiedItemId；无作物时为 null。</param>
    /// <param name="cropItemName">浇水瓦片上作物的收获物显示名称；无作物时为 null。</param>
    /// <param name="canLevel">浇水壶升级等级 0~4。</param>
    /// <param name="isCharged">是否蓄力浇水。</param>
    /// <param name="staminaCost">本次使用水壶实际扣除的体力值。</param>
    /// <param name="isGardenPot">是否在花盆中浇水。</param>
    /// <param name="tileX">浇水瓦片 X 坐标。</param>
    /// <param name="tileY">浇水瓦片 Y 坐标。</param>
    public CropWateringEventArgs(
        string? cropItemId,
        string? cropItemName,
        int canLevel,
        bool isCharged,
        double staminaCost,
        bool isGardenPot,
        int tileX,
        int tileY
    )
    {
        CropItemId = cropItemId;
        CropItemName = cropItemName;
        CanLevel = canLevel;
        IsCharged = isCharged;
        StaminaCost = staminaCost;
        IsGardenPot = isGardenPot;
        TileX = tileX;
        TileY = tileY;
    }

    /// <summary>浇水瓦片上作物的收获物 QualifiedItemId；无作物时为 <c>null</c>。</summary>
    public string? CropItemId { get; }

    /// <summary>浇水瓦片上作物的收获物显示名称；无作物时为 <c>null</c>。</summary>
    public string? CropItemName { get; }

    /// <summary>浇水壶升级等级 0~4。</summary>
    public int CanLevel { get; }

    /// <summary>是否蓄力浇水。</summary>
    public bool IsCharged { get; }

    /// <summary>本次使用水壶实际扣除的体力值。</summary>
    public double StaminaCost { get; }

    /// <summary>是否在花盆中浇水。</summary>
    public bool IsGardenPot { get; }

    /// <summary>浇水瓦片 X 坐标。</summary>
    public int TileX { get; }

    /// <summary>浇水瓦片 Y 坐标。</summary>
    public int TileY { get; }
}
