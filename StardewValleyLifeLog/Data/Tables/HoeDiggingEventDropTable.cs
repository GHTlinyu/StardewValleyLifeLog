namespace StardewValleyLifeLog.Data.Tables;

/// <summary>锄头挖掘物品掉落表（hoe_digging_event_drops）的定义。</summary>
public static class HoeDiggingEventDropTable
{
    /// <summary>创建 hoe_digging_event_drops 表的 SQL。</summary>
    public const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS hoe_digging_event_drops (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        hoe_digging_event_detail_id INTEGER NOT NULL,
        item_id TEXT NOT NULL,
        item_name TEXT NOT NULL,
        quantity INTEGER NOT NULL,
        quality INTEGER NOT NULL
    );";

    /// <summary>hoe_digging_event_drops 表的索引 SQL，用于按锄头挖掘事件详情 ID 关联查询。</summary>
    public static readonly string[] CreateIndexSqls =
    {
        "CREATE INDEX IF NOT EXISTS idx_hoe_digging_event_drops_detail_id ON hoe_digging_event_drops (hoe_digging_event_detail_id);",
    };
}
