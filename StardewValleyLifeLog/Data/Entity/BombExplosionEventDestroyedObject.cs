namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// 炸弹爆炸被摧毁物实体，对应数据库 bomb_explosion_event_destroyed_objects 表的一行记录。
/// </summary>
internal sealed class BombExplosionEventDestroyedObject
{
    /// <summary>记录唯一 ID（对应 <c>id</c>）。新建尚未入库的记录为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>被摧毁物类型（对应 <c>target_type</c>）。</summary>
    public string TargetType { get; set; } = string.Empty;

    /// <summary>被摧毁物标识（对应 <c>target_id</c>）。</summary>
    public string TargetId { get; set; } = string.Empty;

    /// <summary>被摧毁物显示名称（对应 <c>target_name</c>）。</summary>
    public string TargetName { get; set; } = string.Empty;

    /// <summary>同类型同标识合并数量（对应 <c>quantity</c>）。</summary>
    public int Quantity { get; set; }
}
