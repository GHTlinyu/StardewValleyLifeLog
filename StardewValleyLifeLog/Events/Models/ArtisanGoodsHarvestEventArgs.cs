namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 手工制品收获事件数据：保存实际获得的加工产物、数量、品质与来源机器信息。
/// </summary>
internal sealed class ArtisanGoodsHarvestEventArgs : EventArgs
{
    /// <summary>创建手工制品收获事件数据。</summary>
    /// <param name="itemId">实际收入背包物品的 QualifiedItemId。</param>
    /// <param name="itemName">物品显示名称。</param>
    /// <param name="quantity">实际收入背包数量。</param>
    /// <param name="quality">实际收入背包品质（游戏原始品质整数）。</param>
    /// <param name="machineId">来源机器 QualifiedItemId 或建筑类型标识。</param>
    /// <param name="machineName">来源机器显示名称。</param>
    public ArtisanGoodsHarvestEventArgs(
        string itemId,
        string itemName,
        int quantity,
        int quality,
        string machineId,
        string machineName
    )
    {
        ItemId = itemId;
        ItemName = itemName;
        Quantity = quantity;
        Quality = quality;
        MachineId = machineId;
        MachineName = machineName;
    }

    /// <summary>实际收入背包物品的 QualifiedItemId。</summary>
    public string ItemId { get; }

    /// <summary>物品显示名称。</summary>
    public string ItemName { get; }

    /// <summary>实际收入背包数量。</summary>
    public int Quantity { get; }

    /// <summary>实际收入背包品质（游戏原始品质整数）。</summary>
    public int Quality { get; }

    /// <summary>来源机器 QualifiedItemId 或建筑类型标识。</summary>
    public string MachineId { get; }

    /// <summary>来源机器显示名称。</summary>
    public string MachineName { get; }
}
