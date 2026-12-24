namespace StardewValleyLifeLog.Data.Tables;

/// <summary>挖矿物品掉落表（ore_mined_event_drops）的定义。</summary>
public static class OreMinedEventDropTable
{
    /// <summary>创建 ore_mined_event_drops 表的 SQL。</summary>
    public const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS ore_mined_event_drops (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        game_event_id INTEGER NOT NULL,
        item_id TEXT NOT NULL,
        item_name TEXT NOT NULL,
        quantity INTEGER NOT NULL,
        quality INTEGER NOT NULL
    );";

    /// <summary>ore_mined_event_drops 表的索引 SQL，用于按通用事件 ID 关联查询；一条挖矿事件可对应多条掉落记录。</summary>
    public static readonly string[] CreateIndexSqls =
    {
        "CREATE INDEX IF NOT EXISTS idx_ore_mined_event_drops_game_event_id ON ore_mined_event_drops (game_event_id);",
    };
}
