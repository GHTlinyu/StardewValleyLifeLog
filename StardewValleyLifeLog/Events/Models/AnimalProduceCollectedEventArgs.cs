namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 家畜产物收集事件数据：保存实际获得的动物产品及可获取的来源动物信息。
/// </summary>
internal sealed class AnimalProduceCollectedEventArgs : EventArgs
{
    /// <summary>创建家畜产物收集事件数据。</summary>
    /// <param name="itemId">实际获得物品的 QualifiedItemId。</param>
    /// <param name="itemName">物品显示名称。</param>
    /// <param name="quantity">实际获得数量。</param>
    /// <param name="quality">实际品质（游戏原始品质整数）。</param>
    /// <param name="animalTypeId">来源动物类型内部名；无法获取时为 <c>null</c>。</param>
    /// <param name="animalTypeName">来源动物类型显示名称；无法获取时为 <c>null</c>。</param>
    /// <param name="animalName">来源动物个体名字；无法获取时为 <c>null</c>。</param>
    /// <param name="animalUniqueId">来源动物个体唯一 ID；无法获取时为 <c>null</c>。</param>
    public AnimalProduceCollectedEventArgs(
        string itemId,
        string itemName,
        int quantity,
        int quality,
        string? animalTypeId,
        string? animalTypeName,
        string? animalName,
        string? animalUniqueId
    )
    {
        ItemId = itemId;
        ItemName = itemName;
        Quantity = quantity;
        Quality = quality;
        AnimalTypeId = animalTypeId;
        AnimalTypeName = animalTypeName;
        AnimalName = animalName;
        AnimalUniqueId = animalUniqueId;
    }

    /// <summary>实际获得物品的 QualifiedItemId。</summary>
    public string ItemId { get; }

    /// <summary>物品显示名称。</summary>
    public string ItemName { get; }

    /// <summary>实际获得数量。</summary>
    public int Quantity { get; }

    /// <summary>实际品质（游戏原始品质整数）。</summary>
    public int Quality { get; }

    /// <summary>来源动物类型内部名；无法获取时为 <c>null</c>。</summary>
    public string? AnimalTypeId { get; }

    /// <summary>来源动物类型显示名称；无法获取时为 <c>null</c>。</summary>
    public string? AnimalTypeName { get; }

    /// <summary>来源动物个体名字；无法获取时为 <c>null</c>。</summary>
    public string? AnimalName { get; }

    /// <summary>来源动物个体唯一 ID；无法获取时为 <c>null</c>。</summary>
    public string? AnimalUniqueId { get; }
}
