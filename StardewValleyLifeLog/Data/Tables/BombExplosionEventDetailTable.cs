namespace StardewValleyLifeLog.Data.Tables;

/// <summary>炸弹爆炸事件详情表（bomb_explosion_event_details）的定义。</summary>
public static class BombExplosionEventDetailTable
{
    /// <summary>创建 bomb_explosion_event_details 表的 SQL。</summary>
    public const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS bomb_explosion_event_details (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        game_event_id INTEGER NOT NULL,
        bomb_id TEXT NOT NULL,
        bomb_name TEXT NOT NULL,
        radius INTEGER NOT NULL
    );";

    /// <summary>bomb_explosion_event_details 表的索引 SQL，用于按通用事件 ID 关联查询；唯一索引保证一个通用事件只对应一条详情。</summary>
    public static readonly string[] CreateIndexSqls =
    {
        "CREATE UNIQUE INDEX IF NOT EXISTS idx_bomb_explosion_event_details_game_event_id ON bomb_explosion_event_details (game_event_id);",
    };
}
