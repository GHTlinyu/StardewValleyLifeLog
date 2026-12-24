namespace StardewValleyLifeLog.Data.Tables;

/// <summary>炸弹爆炸掉落表（bomb_explosion_event_drops）的定义。</summary>
public static class BombExplosionEventDropTable
{
    /// <summary>创建 bomb_explosion_event_drops 表的 SQL。</summary>
    public const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS bomb_explosion_event_drops (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        game_event_id INTEGER NOT NULL,
        item_id TEXT NOT NULL,
        item_name TEXT NOT NULL,
        quantity INTEGER NOT NULL
    );";

    /// <summary>bomb_explosion_event_drops 表的索引 SQL，用于按通用事件 ID 关联查询；一条爆炸事件可对应多条掉落记录。</summary>
    public static readonly string[] CreateIndexSqls =
    {
        "CREATE INDEX IF NOT EXISTS idx_bomb_explosion_event_drops_game_event_id ON bomb_explosion_event_drops (game_event_id);",
    };
}
