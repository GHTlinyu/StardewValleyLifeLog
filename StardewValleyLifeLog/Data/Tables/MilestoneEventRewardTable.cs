namespace StardewValleyLifeLog.Data.Tables;

/// <summary>里程碑奖励表（milestone_event_rewards）的定义。</summary>
public static class MilestoneEventRewardTable
{
    /// <summary>创建 milestone_event_rewards 表的 SQL。</summary>
    public const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS milestone_event_rewards (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        game_event_id INTEGER NOT NULL,
        reward_type TEXT NOT NULL,
        reward_id TEXT NOT NULL,
        reward_name TEXT NOT NULL,
        quantity INTEGER NOT NULL,
        quality INTEGER NOT NULL
    );";

    /// <summary>milestone_event_rewards 表的索引 SQL，用于按通用事件 ID 关联查询；一条里程碑事件可对应多条奖励记录。</summary>
    public static readonly string[] CreateIndexSqls =
    {
        "CREATE INDEX IF NOT EXISTS idx_milestone_event_rewards_game_event_id ON milestone_event_rewards (game_event_id);",
    };
}
