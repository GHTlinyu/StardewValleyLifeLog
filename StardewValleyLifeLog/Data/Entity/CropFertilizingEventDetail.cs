namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// 农作物施肥事件详情实体，对应数据库 crop_fertilizing_event_details 表的一行记录。
/// </summary>
internal sealed class CropFertilizingEventDetail
{
    /// <summary>详情唯一 ID（对应 <c>id</c>）。新建尚未入库的详情为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>实际使用的肥料 QualifiedItemId（对应 <c>fertilizer_id</c>）。</summary>
    public string FertilizerId { get; set; } = string.Empty;

    /// <summary>肥料显示名称（对应 <c>fertilizer_name</c>）。</summary>
    public string FertilizerName { get; set; } = string.Empty;

    /// <summary>施肥瓦片上作物的收获物 QualifiedItemId（对应 <c>crop_item_id</c>）；无作物时为 <c>null</c>。</summary>
    public string? CropItemId { get; set; }

    /// <summary>施肥瓦片上作物的收获物显示名称（对应 <c>crop_item_name</c>）；无作物时为 <c>null</c>。</summary>
    public string? CropItemName { get; set; }

    /// <summary>是否在花盆中施肥（对应 <c>is_garden_pot</c>）。</summary>
    public bool IsGardenPot { get; set; }
}
