namespace StardewValleyLifeLog.Data.Tables;

/// <summary>物品出售事件详情表（item_sold_event_details）的定义。</summary>
public static class ItemSoldEventDetailTable
{
    /// <summary>创建 item_sold_event_details 表的 SQL。</summary>
    public const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS item_sold_event_details (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        game_event_id INTEGER NOT NULL,
        item_id TEXT NOT NULL,
        item_name TEXT NOT NULL,
        quantity INTEGER NOT NULL,
        quality INTEGER NOT NULL,
        unit_price INTEGER NOT NULL,
        total_price INTEGER NOT NULL,
        channel TEXT NOT NULL,
        shop_id TEXT,
        shop_name TEXT
    );";

    /// <summary>item_sold_event_details 表的索引 SQL，用于按通用事件 ID 关联查询；唯一索引保证一个通用事件只对应一条详情。</summary>
    public static readonly string[] CreateIndexSqls =
    {
        "CREATE UNIQUE INDEX IF NOT EXISTS idx_item_sold_event_details_game_event_id ON item_sold_event_details (game_event_id);",
    };
}
