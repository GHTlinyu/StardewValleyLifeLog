namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 炸弹爆炸被摧毁物数据：保存被摧毁物的类型、标识、名称与合并数量。
/// </summary>
internal sealed class BombDestroyedObjectEventArgs : EventArgs
{
    /// <summary>创建炸弹爆炸被摧毁物数据。</summary>
    /// <param name="targetType">被摧毁物类型：object、crop、tree、fruit_tree、grass、monster。</param>
    /// <param name="targetId">物品 QualifiedItemId 或地形/怪物标识。</param>
    /// <param name="targetName">物品、地形或怪物显示名称。</param>
    /// <param name="quantity">同类型同标识合并后的数量。</param>
    public BombDestroyedObjectEventArgs(
        string targetType,
        string targetId,
        string targetName,
        int quantity
    )
    {
        TargetType = targetType;
        TargetId = targetId;
        TargetName = targetName;
        Quantity = quantity;
    }

    /// <summary>被摧毁物类型：object、crop、tree、fruit_tree、grass、monster。</summary>
    public string TargetType { get; }

    /// <summary>物品 QualifiedItemId 或地形/怪物标识。</summary>
    public string TargetId { get; }

    /// <summary>物品、地形或怪物显示名称。</summary>
    public string TargetName { get; }

    /// <summary>同类型同标识合并后的数量。</summary>
    public int Quantity { get; }
}
