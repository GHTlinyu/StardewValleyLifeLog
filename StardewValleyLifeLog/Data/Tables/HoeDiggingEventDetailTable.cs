namespace StardewValleyLifeLog.Data.Tables;

/// <summary>锄头挖掘事件详情表（hoe_digging_event_details）的定义。</summary>
public static class HoeDiggingEventDetailTable
{
    /// <summary>创建 hoe_digging_event_details 表的 SQL。</summary>
    public const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS hoe_digging_event_details (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        game_event_id INTEGER NOT NULL,
        hoe_level INTEGER NOT NULL,
        stamina_cost REAL NOT NULL,
        is_charged INTEGER NOT NULL
    );";

    /// <summary>hoe_digging_event_details 表的索引 SQL，用于按通用事件 ID 关联查询；唯一索引保证一个通用事件只对应一条详情。</summary>
    public static readonly string[] CreateIndexSqls =
    {
        "CREATE UNIQUE INDEX IF NOT EXISTS idx_hoe_digging_event_details_game_event_id ON hoe_digging_event_details (game_event_id);",
    };
}
