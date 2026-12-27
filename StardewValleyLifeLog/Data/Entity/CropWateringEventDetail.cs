namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// 农作物浇水事件详情实体，对应数据库 crop_watering_event_details 表的一行记录。
/// </summary>
internal sealed class CropWateringEventDetail
{
    /// <summary>详情唯一 ID（对应 <c>id</c>）。新建尚未入库的详情为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>浇水瓦片上作物的收获物 QualifiedItemId（对应 <c>crop_item_id</c>）；无作物时为 <c>null</c>。</summary>
    public string? CropItemId { get; set; }

    /// <summary>浇水瓦片上作物的收获物显示名称（对应 <c>crop_item_name</c>）；无作物时为 <c>null</c>。</summary>
    public string? CropItemName { get; set; }

    /// <summary>浇水壶升级等级 0~4（对应 <c>can_level</c>）。</summary>
    public int CanLevel { get; set; }

    /// <summary>是否蓄力浇水（对应 <c>is_charged</c>）。</summary>
    public bool IsCharged { get; set; }

    /// <summary>本次使用水壶实际扣除的体力值（对应 <c>stamina_cost</c>）。</summary>
    public double StaminaCost { get; set; }

    /// <summary>是否在花盆中浇水（对应 <c>is_garden_pot</c>）。</summary>
    public bool IsGardenPot { get; set; }
}
