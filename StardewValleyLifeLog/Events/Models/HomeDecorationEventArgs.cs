namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 装修事件数据：保存装修分类与放置的装饰品信息。
/// </summary>
internal sealed class HomeDecorationEventArgs : EventArgs
{
    /// <summary>创建装修事件数据。</summary>
    /// <param name="category">装修分类：furniture、wallpaper 或 flooring。</param>
    /// <param name="itemId">装饰品 QualifiedItemId。</param>
    /// <param name="itemName">装饰品显示名称。</param>
    public HomeDecorationEventArgs(string category, string itemId, string itemName)
    {
        Category = category;
        ItemId = itemId;
        ItemName = itemName;
    }

    /// <summary>装修分类：furniture、wallpaper 或 flooring。</summary>
    public string Category { get; }

    /// <summary>装饰品 QualifiedItemId。</summary>
    public string ItemId { get; }

    /// <summary>装饰品显示名称。</summary>
    public string ItemName { get; }
}
