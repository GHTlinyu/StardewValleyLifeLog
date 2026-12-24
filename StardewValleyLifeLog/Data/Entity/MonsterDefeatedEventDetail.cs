namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// 怪物击败事件详情实体，对应数据库 monster_defeated_event_details 表的一行记录。
/// </summary>
internal sealed class MonsterDefeatedEventDetail
{
    /// <summary>详情唯一 ID（对应 <c>id</c>）。新建尚未入库的详情为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>怪物内部名称（对应 <c>monster_id</c>）。</summary>
    public string MonsterId { get; set; } = string.Empty;

    /// <summary>怪物显示名称（对应 <c>monster_name</c>）。</summary>
    public string MonsterName { get; set; } = string.Empty;

    /// <summary>洞穴层数（对应 <c>floor_level</c>）；非洞穴地点为 <c>null</c>。</summary>
    public int? FloorLevel { get; set; }

    /// <summary>武器显示名称（对应 <c>weapon</c>）；未使用近战武器或弹弓时为 <c>null</c>。</summary>
    public string? Weapon { get; set; }

    /// <summary>武器 QualifiedItemId（对应 <c>weapon_id</c>）；未使用近战武器或弹弓时为 <c>null</c>。</summary>
    public string? WeaponId { get; set; }

    /// <summary>武器内部物品等级（对应 <c>weapon_level</c>）；无等级时为 0。</summary>
    public int WeaponLevel { get; set; }
}
