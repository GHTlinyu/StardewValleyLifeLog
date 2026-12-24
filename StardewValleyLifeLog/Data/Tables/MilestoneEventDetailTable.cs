namespace StardewValleyLifeLog.Data.Tables;

/// <summary>里程碑事件详情表（milestone_event_details）的定义。</summary>
public static class MilestoneEventDetailTable
{
    /// <summary>创建 milestone_event_details 表的 SQL。</summary>
    public const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS milestone_event_details (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        game_event_id INTEGER NOT NULL,
        bundle_id INTEGER,
        bundle_name TEXT,
        area_id INTEGER,
        area_name TEXT,
        project_id TEXT,
        project_name TEXT
    );";

    /// <summary>milestone_event_details 表的索引 SQL，用于按通用事件 ID 关联查询；唯一索引保证一个通用事件只对应一条详情。</summary>
    public static readonly string[] CreateIndexSqls =
    {
        "CREATE UNIQUE INDEX IF NOT EXISTS idx_milestone_event_details_game_event_id ON milestone_event_details (game_event_id);",
    };
}
