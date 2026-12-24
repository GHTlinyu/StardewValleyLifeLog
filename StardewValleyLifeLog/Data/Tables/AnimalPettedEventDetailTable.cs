namespace StardewValleyLifeLog.Data.Tables;

/// <summary>家畜摸摸事件详情表（animal_petted_event_details）的定义。</summary>
public static class AnimalPettedEventDetailTable
{
    /// <summary>创建 animal_petted_event_details 表的 SQL。</summary>
    public const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS animal_petted_event_details (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        game_event_id INTEGER NOT NULL,
        animal_type_id TEXT NOT NULL,
        animal_type_name TEXT NOT NULL,
        animal_name TEXT NOT NULL,
        animal_unique_id TEXT NOT NULL,
        friendship_before INTEGER NOT NULL,
        friendship_after INTEGER NOT NULL
    );";

    /// <summary>animal_petted_event_details 表的索引 SQL，用于按通用事件 ID 关联查询；唯一索引保证一个通用事件只对应一条详情。</summary>
    public static readonly string[] CreateIndexSqls =
    {
        "CREATE UNIQUE INDEX IF NOT EXISTS idx_animal_petted_event_details_game_event_id ON animal_petted_event_details (game_event_id);",
    };
}
