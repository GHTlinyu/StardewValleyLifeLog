namespace StardewValleyLifeLog.Data.Tables;

/// <summary>炸弹爆炸被摧毁物表（bomb_explosion_event_destroyed_objects）的定义。</summary>
public static class BombExplosionEventDestroyedObjectTable
{
    /// <summary>创建 bomb_explosion_event_destroyed_objects 表的 SQL。</summary>
    public const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS bomb_explosion_event_destroyed_objects (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        game_event_id INTEGER NOT NULL,
        target_type TEXT NOT NULL,
        target_id TEXT NOT NULL,
        target_name TEXT NOT NULL,
        quantity INTEGER NOT NULL
    );";

    /// <summary>bomb_explosion_event_destroyed_objects 表的索引 SQL，用于按通用事件 ID 关联查询；一条爆炸事件可对应多条被摧毁物记录。</summary>
    public static readonly string[] CreateIndexSqls =
    {
        "CREATE INDEX IF NOT EXISTS idx_bomb_explosion_event_destroyed_objects_game_event_id ON bomb_explosion_event_destroyed_objects (game_event_id);",
    };
}
