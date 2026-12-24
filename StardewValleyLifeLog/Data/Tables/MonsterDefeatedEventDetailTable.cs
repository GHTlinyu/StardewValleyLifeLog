namespace StardewValleyLifeLog.Data.Tables;

/// <summary>怪物击败事件详情表（monster_defeated_event_details）的定义。</summary>
public static class MonsterDefeatedEventDetailTable
{
    /// <summary>创建 monster_defeated_event_details 表的 SQL。</summary>
    public const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS monster_defeated_event_details (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        game_event_id INTEGER NOT NULL,
        monster_id TEXT NOT NULL,
        monster_name TEXT NOT NULL,
        floor_level INTEGER,
        weapon TEXT,
        weapon_id TEXT,
        weapon_level INTEGER NOT NULL
    );";

    /// <summary>monster_defeated_event_details 表的索引 SQL，用于按通用事件 ID 关联查询；唯一索引保证一个通用事件只对应一条详情。</summary>
    public static readonly string[] CreateIndexSqls =
    {
        "CREATE UNIQUE INDEX IF NOT EXISTS idx_monster_defeated_event_details_game_event_id ON monster_defeated_event_details (game_event_id);",
    };
}
