namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 玩家穿搭事件数据：保存穿搭部位分类、新装备物品与被替换或脱下的旧物品。
/// </summary>
internal sealed class PlayerOutfitChangedEventArgs : EventArgs
{
    /// <summary>创建玩家穿搭事件数据。</summary>
    /// <param name="category">穿搭部位分类：hat、ring、clothes、shoes。</param>
    /// <param name="itemId">新装备物品 QualifiedItemId；脱下装备时为 <c>null</c>。</param>
    /// <param name="itemName">新装备物品显示名称；脱下装备时为 <c>null</c>。</param>
    /// <param name="previousItemId">被替换或脱下的旧物品 QualifiedItemId；原槽位为空时为 <c>null</c>。</param>
    /// <param name="previousItemName">旧物品显示名称；原槽位为空时为 <c>null</c>。</param>
    public PlayerOutfitChangedEventArgs(
        string category,
        string? itemId,
        string? itemName,
        string? previousItemId,
        string? previousItemName
    )
    {
        Category = category;
        ItemId = itemId;
        ItemName = itemName;
        PreviousItemId = previousItemId;
        PreviousItemName = previousItemName;
    }

    /// <summary>穿搭部位分类：hat、ring、clothes、shoes。</summary>
    public string Category { get; }

    /// <summary>新装备物品 QualifiedItemId；脱下装备时为 <c>null</c>。</summary>
    public string? ItemId { get; }

    /// <summary>新装备物品显示名称；脱下装备时为 <c>null</c>。</summary>
    public string? ItemName { get; }

    /// <summary>被替换或脱下的旧物品 QualifiedItemId；原槽位为空时为 <c>null</c>。</summary>
    public string? PreviousItemId { get; }

    /// <summary>旧物品显示名称；原槽位为空时为 <c>null</c>。</summary>
    public string? PreviousItemName { get; }
}
