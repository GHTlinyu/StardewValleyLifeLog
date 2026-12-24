namespace StardewValleyLifeLog.Data.Tables;

/// <summary>玩家晕倒/击倒事件详情表（player_fainted_event_details）的定义。</summary>
public static class PlayerFaintedEventDetailTable
{
    /// <summary>创建 player_fainted_event_details 表的 SQL。</summary>
    public const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS player_fainted_event_details (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        game_event_id INTEGER NOT NULL,
        floor_level INTEGER,
        monster_id TEXT,
        monster_name TEXT,
        stamina REAL NOT NULL,
        health INTEGER NOT NULL
    );";

    /// <summary>player_fainted_event_details 表的索引 SQL，用于按通用事件 ID 关联查询；唯一索引保证一个通用事件只对应一条详情。</summary>
    public static readonly string[] CreateIndexSqls =
    {
        "CREATE UNIQUE INDEX IF NOT EXISTS idx_player_fainted_event_details_game_event_id ON player_fainted_event_details (game_event_id);",
    };
}
