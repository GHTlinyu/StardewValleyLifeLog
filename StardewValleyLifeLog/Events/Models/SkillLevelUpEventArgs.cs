namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 玩家技能升级事件数据：保存技能、等级变化与职业信息。
/// </summary>
internal sealed class SkillLevelUpEventArgs : EventArgs
{
    /// <summary>创建玩家技能升级事件数据。</summary>
    /// <param name="category">技能分类：farming、fishing、foraging、mining、combat。</param>
    /// <param name="skillId">技能内部标识（0~4 字符串）。</param>
    /// <param name="skillName">技能显示名称。</param>
    /// <param name="levelBefore">升级前等级。</param>
    /// <param name="levelAfter">升级后等级。</param>
    /// <param name="professionId">选择的职业 ID；非职业等级或未选择职业时为 <c>null</c>。</param>
    /// <param name="professionName">选择的职业名称；非职业等级或未选择职业时为 <c>null</c>。</param>
    public SkillLevelUpEventArgs(
        string category,
        string skillId,
        string skillName,
        int levelBefore,
        int levelAfter,
        int? professionId,
        string? professionName
    )
    {
        Category = category;
        SkillId = skillId;
        SkillName = skillName;
        LevelBefore = levelBefore;
        LevelAfter = levelAfter;
        ProfessionId = professionId;
        ProfessionName = professionName;
    }

    /// <summary>技能分类：farming、fishing、foraging、mining、combat。</summary>
    public string Category { get; }

    /// <summary>技能内部标识（0~4 字符串）。</summary>
    public string SkillId { get; }

    /// <summary>技能显示名称。</summary>
    public string SkillName { get; }

    /// <summary>升级前等级。</summary>
    public int LevelBefore { get; }

    /// <summary>升级后等级。</summary>
    public int LevelAfter { get; }

    /// <summary>选择的职业 ID；非职业等级或未选择职业时为 <c>null</c>。</summary>
    public int? ProfessionId { get; }

    /// <summary>选择的职业名称；非职业等级或未选择职业时为 <c>null</c>。</summary>
    public string? ProfessionName { get; }
}
