namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 手工制作事件数据：保存制作分类、实际产出物品与数量。
/// </summary>
internal sealed class ItemCraftedEventArgs : EventArgs
{
    /// <summary>创建手工制作事件数据。</summary>
    /// <param name="category">制作分类：backpack（背包制作）或 workbench（工作台制作）。</param>
    /// <param name="itemId">实际产出物品的 QualifiedItemId。</param>
    /// <param name="itemName">实际产出物品的显示名称。</param>
    /// <param name="quantity">一次点击中本次实际产出数量。</param>
    public ItemCraftedEventArgs(string category, string itemId, string itemName, int quantity)
    {
        Category = category;
        ItemId = itemId;
        ItemName = itemName;
        Quantity = quantity;
    }

    /// <summary>制作分类：backpack（背包制作）或 workbench（工作台制作）。</summary>
    public string Category { get; }

    /// <summary>实际产出物品的 QualifiedItemId。</summary>
    public string ItemId { get; }

    /// <summary>实际产出物品的显示名称。</summary>
    public string ItemName { get; }

    /// <summary>一次点击中本次实际产出数量。</summary>
    public int Quantity { get; }
}
