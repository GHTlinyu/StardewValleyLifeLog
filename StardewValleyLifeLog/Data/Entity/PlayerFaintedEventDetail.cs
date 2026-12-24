namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// 玩家晕倒/击倒事件详情实体，对应数据库 player_fainted_event_details 表的一行记录。
/// </summary>
internal sealed class PlayerFaintedEventDetail
{
    /// <summary>详情唯一 ID（对应 <c>id</c>）。新建尚未入库的详情为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>洞穴层数（对应 <c>floor_level</c>）；非洞穴地点为 <c>null</c>。</summary>
    public int? FloorLevel { get; set; }

    /// <summary>导致击倒的怪物内部名称（对应 <c>monster_id</c>）；非怪物伤害时为 <c>null</c>。</summary>
    public string? MonsterId { get; set; }

    /// <summary>导致击倒的怪物显示名称（对应 <c>monster_name</c>）；非怪物伤害时为 <c>null</c>。</summary>
    public string? MonsterName { get; set; }

    /// <summary>晕倒/击倒时的实际体力值（对应 <c>stamina</c>）。</summary>
    public float Stamina { get; set; }

    /// <summary>晕倒/击倒时的实际生命值（对应 <c>health</c>）。</summary>
    public int Health { get; set; }
}
