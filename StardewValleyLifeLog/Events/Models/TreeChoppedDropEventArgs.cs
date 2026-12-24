namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 伐木物品掉落数据：保存单条掉落的物品、数量与品质。
/// </summary>
internal sealed class TreeChoppedDropEventArgs : EventArgs
{
    /// <summary>创建伐木物品掉落数据。</summary>
    /// <param name="itemId">实际获得物品的 QualifiedItemId。</param>
    /// <param name="itemName">物品显示名称。</param>
    /// <param name="quantity">本次实际获得数量。</param>
    /// <param name="quality">游戏原始品质整数；没有品质时为 0。</param>
    public TreeChoppedDropEventArgs(string itemId, string itemName, int quantity, int quality)
    {
        ItemId = itemId;
        ItemName = itemName;
        Quantity = quantity;
        Quality = quality;
    }

    /// <summary>实际获得物品的 QualifiedItemId。</summary>
    public string ItemId { get; }

    /// <summary>物品显示名称。</summary>
    public string ItemName { get; }

    /// <summary>本次实际获得数量。</summary>
    public int Quantity { get; }

    /// <summary>游戏原始品质整数；没有品质时为 0。</summary>
    public int Quality { get; }
}
