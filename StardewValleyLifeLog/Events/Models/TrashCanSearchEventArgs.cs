namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 翻垃圾桶事件数据：保存垃圾桶 ID、找到的物品、超级成功状态、目击 NPC 与好感度变化及垃圾桶瓦片坐标。
/// </summary>
internal sealed class TrashCanSearchEventArgs : EventArgs
{
    /// <summary>创建翻垃圾桶事件数据。</summary>
    /// <param name="trashCanId">垃圾桶 ID。</param>
    /// <param name="itemId">找到物品的 QualifiedItemId，未找到时为 <c>null</c>。</param>
    /// <param name="itemName">物品显示名称，未找到时为 <c>null</c>。</param>
    /// <param name="quantity">物品数量，未找到时为 0。</param>
    /// <param name="quality">物品品质，未找到时为 0。</param>
    /// <param name="isMegaSuccess">是否超级成功。</param>
    /// <param name="isDoubleMegaSuccess">是否双重超级成功。</param>
    /// <param name="witnessNpcId">目击 NPC 内部名，未发现时为 <c>null</c>。</param>
    /// <param name="witnessNpcName">目击 NPC 显示名称，未发现时为 <c>null</c>。</param>
    /// <param name="friendshipChange">实际好感度变化值，未发现时为 <c>null</c>。</param>
    /// <param name="tileX">垃圾桶瓦片 X 坐标。</param>
    /// <param name="tileY">垃圾桶瓦片 Y 坐标。</param>
    public TrashCanSearchEventArgs(
        string trashCanId,
        string? itemId,
        string? itemName,
        int quantity,
        int quality,
        bool isMegaSuccess,
        bool isDoubleMegaSuccess,
        string? witnessNpcId,
        string? witnessNpcName,
        int? friendshipChange,
        int tileX,
        int tileY
    )
    {
        TrashCanId = trashCanId;
        ItemId = itemId;
        ItemName = itemName;
        Quantity = quantity;
        Quality = quality;
        IsMegaSuccess = isMegaSuccess;
        IsDoubleMegaSuccess = isDoubleMegaSuccess;
        WitnessNpcId = witnessNpcId;
        WitnessNpcName = witnessNpcName;
        FriendshipChange = friendshipChange;
        TileX = tileX;
        TileY = tileY;
    }

    /// <summary>垃圾桶 ID。</summary>
    public string TrashCanId { get; }

    /// <summary>找到物品的 QualifiedItemId，未找到时为 <c>null</c>。</summary>
    public string? ItemId { get; }

    /// <summary>物品显示名称，未找到时为 <c>null</c>。</summary>
    public string? ItemName { get; }

    /// <summary>物品数量，未找到时为 0。</summary>
    public int Quantity { get; }

    /// <summary>物品品质，未找到时为 0。</summary>
    public int Quality { get; }

    /// <summary>是否超级成功。</summary>
    public bool IsMegaSuccess { get; }

    /// <summary>是否双重超级成功。</summary>
    public bool IsDoubleMegaSuccess { get; }

    /// <summary>目击 NPC 内部名，未发现时为 <c>null</c>。</summary>
    public string? WitnessNpcId { get; }

    /// <summary>目击 NPC 显示名称，未发现时为 <c>null</c>。</summary>
    public string? WitnessNpcName { get; }

    /// <summary>实际好感度变化值，未发现时为 <c>null</c>。</summary>
    public int? FriendshipChange { get; }

    /// <summary>垃圾桶瓦片 X 坐标。</summary>
    public int TileX { get; }

    /// <summary>垃圾桶瓦片 Y 坐标。</summary>
    public int TileY { get; }
}
