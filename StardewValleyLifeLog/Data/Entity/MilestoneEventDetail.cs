namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// 里程碑事件详情实体，对应数据库 milestone_event_details 表的一行记录。
/// </summary>
internal sealed class MilestoneEventDetail
{
    /// <summary>详情唯一 ID（对应 <c>id</c>）。新建尚未入库的详情为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>贡献包序号（对应 <c>bundle_id</c>）；非贡献包完成时为 <c>null</c>。</summary>
    public int? BundleId { get; set; }

    /// <summary>贡献包显示名称（对应 <c>bundle_name</c>）；非贡献包完成时为 <c>null</c>。</summary>
    public string? BundleName { get; set; }

    /// <summary>区域编号（对应 <c>area_id</c>）；非区域完成或贡献包完成时为 <c>null</c>。</summary>
    public int? AreaId { get; set; }

    /// <summary>区域显示名称（对应 <c>area_name</c>）；非区域完成或贡献包完成时为 <c>null</c>。</summary>
    public string? AreaName { get; set; }

    /// <summary>Joja 里程碑标识（对应 <c>project_id</c>）；非 Joja 事件时为 <c>null</c>。</summary>
    public string? ProjectId { get; set; }

    /// <summary>Joja 里程碑显示名称（对应 <c>project_name</c>）；非 Joja 事件时为 <c>null</c>。</summary>
    public string? ProjectName { get; set; }
}
