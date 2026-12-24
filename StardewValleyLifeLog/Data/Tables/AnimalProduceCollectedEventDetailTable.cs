namespace StardewValleyLifeLog.Data.Tables;

/// <summary>家畜产物收集事件详情表（animal_produce_collected_event_details）的定义。</summary>
public static class AnimalProduceCollectedEventDetailTable
{
    /// <summary>创建 animal_produce_collected_event_details 表的 SQL。</summary>
    public const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS animal_produce_collected_event_details (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        game_event_id INTEGER NOT NULL,
        item_id TEXT NOT NULL,
        item_name TEXT NOT NULL,
        quantity INTEGER NOT NULL,
        quality INTEGER NOT NULL,
        animal_type_id TEXT,
        animal_type_name TEXT,
        animal_name TEXT,
        animal_unique_id TEXT
    );";

    /// <summary>animal_produce_collected_event_details 表的索引 SQL，用于按通用事件 ID 关联查询；唯一索引保证一个通用事件只对应一条详情。</summary>
    public static readonly string[] CreateIndexSqls =
    {
        "CREATE UNIQUE INDEX IF NOT EXISTS idx_animal_produce_collected_event_details_game_event_id ON animal_produce_collected_event_details (game_event_id);",
    };
}
