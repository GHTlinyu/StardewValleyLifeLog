namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 锄头挖掘事件中的一项物品掉落数据。
/// </summary>
internal sealed class HoeDiggingDropEventArgs
{
    /// <summary>创建一项挖掘物品掉落数据。</summary>
    /// <param name="itemId">物品的 QualifiedItemId。</param>
    /// <param name="itemName">物品显示名称。</param>
    /// <param name="quantity">物品数量。</param>
    /// <param name="quality">物品品质。</param>
    public HoeDiggingDropEventArgs(string itemId, string itemName, int quantity, int quality)
    {
        ItemId = itemId;
        ItemName = itemName;
        Quantity = quantity;
        Quality = quality;
    }

    /// <summary>物品的 QualifiedItemId（如 (O)390）。</summary>
    public string ItemId { get; }

    /// <summary>物品显示名称。</summary>
    public string ItemName { get; }

    /// <summary>物品数量。</summary>
    public int Quantity { get; }

    /// <summary>物品品质（游戏原始品质整数，如 0/1/2/4）。</summary>
    public int Quality { get; }
}
