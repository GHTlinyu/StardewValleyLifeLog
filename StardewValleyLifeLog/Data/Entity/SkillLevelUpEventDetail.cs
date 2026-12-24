namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// 玩家技能升级事件详情实体，对应数据库 skill_level_up_event_details 表的一行记录。
/// </summary>
internal sealed class SkillLevelUpEventDetail
{
    /// <summary>详情唯一 ID（对应 <c>id</c>）。新建尚未入库的详情为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>技能内部标识（对应 <c>skill_id</c>）：0~4 字符串。</summary>
    public string SkillId { get; set; } = string.Empty;

    /// <summary>技能显示名称（对应 <c>skill_name</c>）。</summary>
    public string SkillName { get; set; } = string.Empty;

    /// <summary>升级前等级（对应 <c>level_before</c>）。</summary>
    public int LevelBefore { get; set; }

    /// <summary>升级后等级（对应 <c>level_after</c>）。</summary>
    public int LevelAfter { get; set; }

    /// <summary>选择的职业 ID（对应 <c>profession_id</c>）；非职业等级或未选择职业时为 <c>null</c>。</summary>
    public int? ProfessionId { get; set; }

    /// <summary>选择的职业名称（对应 <c>profession_name</c>）；非职业等级或未选择职业时为 <c>null</c>。</summary>
    public string? ProfessionName { get; set; }
}
