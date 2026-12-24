namespace StardewValleyLifeLog.Data.Tables;

/// <summary>钓鱼宝箱物品表（fish_caught_event_treasures）的定义。</summary>
public static class FishCaughtEventTreasureTable
{
    /// <summary>创建 fish_caught_event_treasures 表的 SQL。</summary>
    public const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS fish_caught_event_treasures (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        game_event_id INTEGER NOT NULL,
        item_id TEXT NOT NULL,
        item_name TEXT NOT NULL,
        quantity INTEGER NOT NULL,
        quality INTEGER NOT NULL
    );";

    /// <summary>fish_caught_event_treasures 表的索引 SQL，用于按通用事件 ID 关联查询；非唯一索引允许一个通用事件对应多条宝箱物品记录。</summary>
    public static readonly string[] CreateIndexSqls =
    {
        "CREATE INDEX IF NOT EXISTS idx_fish_caught_event_treasures_game_event_id ON fish_caught_event_treasures (game_event_id);",
    };
}
