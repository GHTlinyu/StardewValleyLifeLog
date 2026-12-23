namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// 锄头挖掘事件详情模型，对应数据库 hoe_digging_event_details 表的一行记录。
/// </summary>
internal sealed class HoeDiggingEventDetail
{
    /// <summary>详情唯一 ID（对应 <c>id</c>）。新建尚未入库的详情为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>锄头升级等级（对应 <c>hoe_level</c>，0~4）。</summary>
    public int HoeLevel { get; set; }

    /// <summary>本次挖掘实际扣除的体力值（对应 <c>stamina_cost</c>）。</summary>
    public double StaminaCost { get; set; }

    /// <summary>是否蓄力（对应 <c>is_charged</c>）。</summary>
    public bool IsCharged { get; set; }
}
