namespace StardewValleyLifeLog.Data.Tables;

/// <summary>翻垃圾桶事件详情表（trash_can_search_event_details）的定义。</summary>
public static class TrashCanSearchEventDetailTable
{
    /// <summary>创建 trash_can_search_event_details 表的 SQL。</summary>
    public const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS trash_can_search_event_details (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        game_event_id INTEGER NOT NULL,
        trash_can_id TEXT NOT NULL,
        item_id TEXT,
        item_name TEXT,
        quantity INTEGER NOT NULL,
        quality INTEGER NOT NULL,
        is_mega_success INTEGER NOT NULL,
        is_double_mega_success INTEGER NOT NULL,
        witness_npc_id TEXT,
        witness_npc_name TEXT,
        friendship_change INTEGER
    );";

    /// <summary>trash_can_search_event_details 表的索引 SQL，用于按通用事件 ID 关联查询；唯一索引保证一个通用事件只对应一条详情。</summary>
    public static readonly string[] CreateIndexSqls =
    {
        "CREATE UNIQUE INDEX IF NOT EXISTS idx_trash_can_search_event_details_game_event_id ON trash_can_search_event_details (game_event_id);",
    };
}
