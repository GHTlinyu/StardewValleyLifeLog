namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 炸弹爆炸事件数据：保存炸弹分类、物品信息、半径、被摧毁物与掉落物。
/// </summary>
internal sealed class BombExplodedEventArgs : EventArgs
{
    /// <summary>创建炸弹爆炸事件数据。</summary>
    /// <param name="category">炸弹分类：cherry_bomb、bomb、mega_bomb。</param>
    /// <param name="bombId">炸弹物品 QualifiedItemId。</param>
    /// <param name="bombName">炸弹显示名称。</param>
    /// <param name="radius">爆炸半径（3 / 5 / 7）。</param>
    /// <param name="destroyedObjects">被摧毁物列表。</param>
    /// <param name="drops">实际掉落物品列表。</param>
    public BombExplodedEventArgs(
        string category,
        string bombId,
        string bombName,
        int radius,
        IReadOnlyList<BombDestroyedObjectEventArgs> destroyedObjects,
        IReadOnlyList<BombDropEventArgs> drops
    )
    {
        Category = category;
        BombId = bombId;
        BombName = bombName;
        Radius = radius;
        DestroyedObjects = destroyedObjects;
        Drops = drops;
    }

    /// <summary>炸弹分类：cherry_bomb、bomb、mega_bomb。</summary>
    public string Category { get; }

    /// <summary>炸弹物品 QualifiedItemId。</summary>
    public string BombId { get; }

    /// <summary>炸弹显示名称。</summary>
    public string BombName { get; }

    /// <summary>爆炸半径（3 / 5 / 7）。</summary>
    public int Radius { get; }

    /// <summary>被摧毁物列表。</summary>
    public IReadOnlyList<BombDestroyedObjectEventArgs> DestroyedObjects { get; }

    /// <summary>实际掉落物品列表。</summary>
    public IReadOnlyList<BombDropEventArgs> Drops { get; }
}
