namespace StardewValleyLifeLog.Data.Tables;

/// <summary>钓鱼事件详情表（fish_caught_event_details）的定义。</summary>
public static class FishCaughtEventDetailTable
{
    /// <summary>创建 fish_caught_event_details 表的 SQL。</summary>
    public const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS fish_caught_event_details (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        game_event_id INTEGER NOT NULL,
        item_id TEXT,
        item_name TEXT,
        quantity INTEGER NOT NULL,
        quality INTEGER NOT NULL,
        fish_size INTEGER,
        is_perfect INTEGER NOT NULL,
        has_treasure INTEGER NOT NULL,
        duration_seconds REAL
    );";

    /// <summary>fish_caught_event_details 表的索引 SQL，用于按通用事件 ID 关联查询；唯一索引保证一个通用事件只对应一条详情。</summary>
    public static readonly string[] CreateIndexSqls =
    {
        "CREATE UNIQUE INDEX IF NOT EXISTS idx_fish_caught_event_details_game_event_id ON fish_caught_event_details (game_event_id);",
    };
}
