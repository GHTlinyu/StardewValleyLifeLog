namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 伐木事件数据：保存行为分类、树木类型名称与本次砍伐获得的全部掉落。
/// </summary>
internal sealed class TreeChoppedEventArgs : EventArgs
{
    /// <summary>创建伐木事件数据。</summary>
    /// <param name="category">行为分类：tree、stump、sapling、fruit_tree、log、moss、twig。</param>
    /// <param name="treeType">树木类型中文名称。</param>
    /// <param name="drops">本次砍伐实际获得的物品掉落列表。</param>
    public TreeChoppedEventArgs(
        string category,
        string treeType,
        IReadOnlyList<TreeChoppedDropEventArgs> drops
    )
    {
        Category = category;
        TreeType = treeType;
        Drops = drops;
    }

    /// <summary>行为分类：tree、stump、sapling、fruit_tree、log、moss、twig。</summary>
    public string Category { get; }

    /// <summary>树木类型中文名称。</summary>
    public string TreeType { get; }

    /// <summary>本次砍伐实际获得的物品掉落列表。</summary>
    public IReadOnlyList<TreeChoppedDropEventArgs> Drops { get; }
}
