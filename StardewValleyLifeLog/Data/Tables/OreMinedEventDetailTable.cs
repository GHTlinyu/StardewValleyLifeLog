namespace StardewValleyLifeLog.Data.Tables;

/// <summary>挖矿事件详情表（ore_mined_event_details）的定义。</summary>
public static class OreMinedEventDetailTable
{
    /// <summary>创建 ore_mined_event_details 表的 SQL。</summary>
    public const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS ore_mined_event_details (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        game_event_id INTEGER NOT NULL,
        stone_id TEXT NOT NULL,
        stone_type TEXT NOT NULL,
        pickaxe_level INTEGER NOT NULL
    );";

    /// <summary>ore_mined_event_details 表的索引 SQL，用于按通用事件 ID 关联查询；唯一索引保证一个通用事件只对应一条详情。</summary>
    public static readonly string[] CreateIndexSqls =
    {
        "CREATE UNIQUE INDEX IF NOT EXISTS idx_ore_mined_event_details_game_event_id ON ore_mined_event_details (game_event_id);",
    };
}
