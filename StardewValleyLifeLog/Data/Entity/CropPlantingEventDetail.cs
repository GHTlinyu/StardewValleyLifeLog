namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// 种植事件详情模型，对应数据库 crop_planting_event_details 表的一行记录。
/// </summary>
internal sealed class CropPlantingEventDetail
{
    /// <summary>详情唯一 ID（对应 <c>id</c>）。新建尚未入库的详情为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>实际使用的种子 QualifiedItemId（对应 <c>seed_id</c>）。</summary>
    public string SeedId { get; set; } = string.Empty;

    /// <summary>种子显示名称（对应 <c>seed_name</c>）。</summary>
    public string SeedName { get; set; } = string.Empty;

    /// <summary>是否种在花盆中（对应 <c>is_garden_pot</c>）。</summary>
    public bool IsGardenPot { get; set; }
}
