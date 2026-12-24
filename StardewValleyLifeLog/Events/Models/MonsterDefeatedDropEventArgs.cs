namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 怪物击败掉落数据：保存单条掉落的物品、数量与品质。
/// </summary>
internal sealed class MonsterDefeatedDropEventArgs : EventArgs
{
    /// <summary>创建怪物击败掉落数据。</summary>
    /// <param name="itemId">实际掉落物品的 QualifiedItemId。</param>
    /// <param name="itemName">物品显示名称。</param>
    /// <param name="quantity">同物品同品质合并后的掉落数量。</param>
    /// <param name="quality">游戏原始品质整数；没有品质时为 0。</param>
    public MonsterDefeatedDropEventArgs(
        string itemId,
        string itemName,
        int quantity,
        int quality
    )
    {
        ItemId = itemId;
        ItemName = itemName;
        Quantity = quantity;
        Quality = quality;
    }

    /// <summary>实际掉落物品的 QualifiedItemId。</summary>
    public string ItemId { get; }

    /// <summary>物品显示名称。</summary>
    public string ItemName { get; }

    /// <summary>同物品同品质合并后的掉落数量。</summary>
    public int Quantity { get; }

    /// <summary>游戏原始品质整数；没有品质时为 0。</summary>
    public int Quality { get; }
}
