namespace StardewValleyLifeLog.Data.Tables;

/// <summary>伐木物品掉落表（tree_chopped_event_drops）的定义。</summary>
public static class TreeChoppedEventDropTable
{
    /// <summary>创建 tree_chopped_event_drops 表的 SQL。</summary>
    public const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS tree_chopped_event_drops (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        game_event_id INTEGER NOT NULL,
        item_id TEXT NOT NULL,
        item_name TEXT NOT NULL,
        quantity INTEGER NOT NULL,
        quality INTEGER NOT NULL
    );";

    /// <summary>tree_chopped_event_drops 表的索引 SQL，用于按通用事件 ID 关联查询；一条伐木事件可对应多条掉落记录。</summary>
    public static readonly string[] CreateIndexSqls =
    {
        "CREATE INDEX IF NOT EXISTS idx_tree_chopped_event_drops_game_event_id ON tree_chopped_event_drops (game_event_id);",
    };
}
