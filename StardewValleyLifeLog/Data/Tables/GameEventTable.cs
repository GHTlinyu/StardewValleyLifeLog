namespace StardewValleyLifeLog.Data.Tables;

/// <summary>游戏事件表（game_events）的定义。</summary>
public static class GameEventTable
{
    /// <summary>创建 game_events 表的 SQL。</summary>
    public const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS game_events (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        event_type TEXT NOT NULL,
        category TEXT NOT NULL,
        save_id TEXT NOT NULL,
        game_day TEXT NOT NULL,
        game_time TEXT NOT NULL,
        occurred_at DATETIME NOT NULL,
        which_farm TEXT NOT NULL DEFAULT '',
        location_name TEXT,
        tile_x INTEGER,
        tile_y INTEGER,
        weather TEXT,
        daily_luck REAL
    );";

    /// <summary>game_events 表的索引 SQL，用于按存档、时间、事件类型和分类查询。</summary>
    public static readonly string[] CreateIndexSqls =
    {
        "CREATE INDEX IF NOT EXISTS idx_game_events_save_id_occurred_at ON game_events (save_id, occurred_at);",
        "CREATE INDEX IF NOT EXISTS idx_game_events_save_id_game_day ON game_events (save_id, game_day);",
        "CREATE INDEX IF NOT EXISTS idx_game_events_event_type ON game_events (event_type);",
        "CREATE INDEX IF NOT EXISTS idx_game_events_category ON game_events (category);",
    };
}
