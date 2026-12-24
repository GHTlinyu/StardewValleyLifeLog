namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 炸弹爆炸掉落物品数据：保存实际掉落物品、显示名称与合并数量。
/// </summary>
internal sealed class BombDropEventArgs : EventArgs
{
    /// <summary>创建炸弹爆炸掉落物品数据。</summary>
    /// <param name="itemId">实际掉落物品的 QualifiedItemId。</param>
    /// <param name="itemName">物品显示名称。</param>
    /// <param name="quantity">同物品合并后的掉落数量。</param>
    public BombDropEventArgs(string itemId, string itemName, int quantity)
    {
        ItemId = itemId;
        ItemName = itemName;
        Quantity = quantity;
    }

    /// <summary>实际掉落物品的 QualifiedItemId。</summary>
    public string ItemId { get; }

    /// <summary>物品显示名称。</summary>
    public string ItemName { get; }

    /// <summary>同物品合并后的掉落数量。</summary>
    public int Quantity { get; }
}
