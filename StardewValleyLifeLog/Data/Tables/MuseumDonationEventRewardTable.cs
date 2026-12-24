namespace StardewValleyLifeLog.Data.Tables;

/// <summary>博物馆捐赠奖励表（museum_donation_event_reward）的定义。</summary>
public static class MuseumDonationEventRewardTable
{
    /// <summary>创建 museum_donation_event_reward 表的 SQL。</summary>
    public const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS museum_donation_event_reward (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        game_event_id INTEGER NOT NULL,
        reward_id TEXT NOT NULL,
        reward_item_id TEXT,
        reward_item_name TEXT,
        quantity INTEGER NOT NULL
    );";

    /// <summary>museum_donation_event_reward 表的索引 SQL，用于按通用事件 ID 关联查询；一条捐赠事件可对应多条奖励记录。</summary>
    public static readonly string[] CreateIndexSqls =
    {
        "CREATE INDEX IF NOT EXISTS idx_museum_donation_event_reward_game_event_id ON museum_donation_event_reward (game_event_id);",
    };
}
