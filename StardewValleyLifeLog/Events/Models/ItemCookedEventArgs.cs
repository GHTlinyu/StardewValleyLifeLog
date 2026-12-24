namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 烹饪事件数据：保存烹饪方式、实际产出物品与数量。
/// </summary>
internal sealed class ItemCookedEventArgs : EventArgs
{
    /// <summary>创建烹饪事件数据。</summary>
    /// <param name="category">烹饪方式：kitchen（厨房）或 cookout_kit（便携炊具）。</param>
    /// <param name="itemId">实际产出物品的 QualifiedItemId。</param>
    /// <param name="itemName">实际产出物品的显示名称。</param>
    /// <param name="quantity">一次点击中本次实际产出数量。</param>
    public ItemCookedEventArgs(string category, string itemId, string itemName, int quantity)
    {
        Category = category;
        ItemId = itemId;
        ItemName = itemName;
        Quantity = quantity;
    }

    /// <summary>烹饪方式：kitchen（厨房）或 cookout_kit（便携炊具）。</summary>
    public string Category { get; }

    /// <summary>实际产出物品的 QualifiedItemId。</summary>
    public string ItemId { get; }

    /// <summary>实际产出物品的显示名称。</summary>
    public string ItemName { get; }

    /// <summary>一次点击中本次实际产出数量。</summary>
    public int Quantity { get; }
}
