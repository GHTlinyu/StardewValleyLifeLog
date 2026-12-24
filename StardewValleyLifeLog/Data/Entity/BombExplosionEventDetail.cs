namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// 炸弹爆炸事件详情实体，对应数据库 bomb_explosion_event_details 表的一行记录。
/// </summary>
internal sealed class BombExplosionEventDetail
{
    /// <summary>详情唯一 ID（对应 <c>id</c>）。新建尚未入库的详情为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>炸弹物品 QualifiedItemId（对应 <c>bomb_id</c>）。</summary>
    public string BombId { get; set; } = string.Empty;

    /// <summary>炸弹显示名称（对应 <c>bomb_name</c>）。</summary>
    public string BombName { get; set; } = string.Empty;

    /// <summary>爆炸半径（对应 <c>radius</c>）。</summary>
    public int Radius { get; set; }
}
