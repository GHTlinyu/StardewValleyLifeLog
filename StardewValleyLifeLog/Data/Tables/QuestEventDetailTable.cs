namespace StardewValleyLifeLog.Data.Tables;

/// <summary>任务事件详情表（quest_event_details）的定义。</summary>
public static class QuestEventDetailTable
{
    /// <summary>创建 quest_event_details 表的 SQL。</summary>
    public const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS quest_event_details (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        game_event_id INTEGER NOT NULL,
        quest_id TEXT NOT NULL,
        quest_name TEXT NOT NULL,
        quest_description TEXT NOT NULL,
        current_objective TEXT NOT NULL,
        npc_id TEXT,
        npc_name TEXT,
        status TEXT NOT NULL
    );";

    /// <summary>quest_event_details 表的索引 SQL；唯一索引保证一个通用事件只对应一条详情，任务 ID 索引用于按任务唯一 ID 关联查询。</summary>
    public static readonly string[] CreateIndexSqls =
    {
        "CREATE UNIQUE INDEX IF NOT EXISTS idx_quest_event_details_game_event_id ON quest_event_details (game_event_id);",
        "CREATE INDEX IF NOT EXISTS idx_quest_event_details_quest_id ON quest_event_details (quest_id);",
    };
}
