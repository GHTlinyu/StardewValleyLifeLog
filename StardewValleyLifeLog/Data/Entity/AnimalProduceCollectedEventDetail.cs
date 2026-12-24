namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// 家畜产物收集事件详情实体，对应数据库 animal_produce_collected_event_details 表的一行记录。
/// </summary>
internal sealed class AnimalProduceCollectedEventDetail
{
    /// <summary>详情唯一 ID（对应 <c>id</c>）。新建尚未入库的详情为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>实际获得物品的 QualifiedItemId（对应 <c>item_id</c>）。</summary>
    public string ItemId { get; set; } = string.Empty;

    /// <summary>物品显示名称（对应 <c>item_name</c>）。</summary>
    public string ItemName { get; set; } = string.Empty;

    /// <summary>实际获得数量（对应 <c>quantity</c>）。</summary>
    public int Quantity { get; set; }

    /// <summary>实际品质（对应 <c>quality</c>）。</summary>
    public int Quality { get; set; }

    /// <summary>来源动物类型内部名（对应 <c>animal_type_id</c>）；无法获取时为 <c>null</c>。</summary>
    public string? AnimalTypeId { get; set; }

    /// <summary>来源动物类型显示名称（对应 <c>animal_type_name</c>）；无法获取时为 <c>null</c>。</summary>
    public string? AnimalTypeName { get; set; }

    /// <summary>来源动物个体名字（对应 <c>animal_name</c>）；无法获取时为 <c>null</c>。</summary>
    public string? AnimalName { get; set; }

    /// <summary>来源动物个体唯一 ID（对应 <c>animal_unique_id</c>）；无法获取时为 <c>null</c>。</summary>
    public string? AnimalUniqueId { get; set; }
}
