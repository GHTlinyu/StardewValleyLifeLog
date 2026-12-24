namespace StardewValleyLifeLog.Data.Tables;

/// <summary>玩家技能升级事件详情表（skill_level_up_event_details）的定义。</summary>
public static class SkillLevelUpEventDetailTable
{
    /// <summary>创建 skill_level_up_event_details 表的 SQL。</summary>
    public const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS skill_level_up_event_details (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        game_event_id INTEGER NOT NULL,
        skill_id TEXT NOT NULL,
        skill_name TEXT NOT NULL,
        level_before INTEGER NOT NULL,
        level_after INTEGER NOT NULL,
        profession_id INTEGER,
        profession_name TEXT
    );";

    /// <summary>skill_level_up_event_details 表的索引 SQL，用于按通用事件 ID 关联查询；唯一索引保证一个通用事件只对应一条详情。</summary>
    public static readonly string[] CreateIndexSqls =
    {
        "CREATE UNIQUE INDEX IF NOT EXISTS idx_skill_level_up_event_details_game_event_id ON skill_level_up_event_details (game_event_id);",
    };
}
