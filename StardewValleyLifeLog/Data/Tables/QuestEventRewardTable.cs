namespace StardewValleyLifeLog.Data.Tables;

/// <summary>任务奖励表（quest_event_rewards）的定义。</summary>
public static class QuestEventRewardTable
{
    /// <summary>创建 quest_event_rewards 表的 SQL。</summary>
    public const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS quest_event_rewards (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        game_event_id INTEGER NOT NULL,
        reward_type TEXT NOT NULL,
        reward_id TEXT,
        reward_name TEXT,
        quantity INTEGER NOT NULL
    );";

    /// <summary>quest_event_rewards 表的索引 SQL，用于按通用事件 ID 关联查询；一条任务完成事件可对应多条奖励记录。</summary>
    public static readonly string[] CreateIndexSqls =
    {
        "CREATE INDEX IF NOT EXISTS idx_quest_event_rewards_game_event_id ON quest_event_rewards (game_event_id);",
    };
}
