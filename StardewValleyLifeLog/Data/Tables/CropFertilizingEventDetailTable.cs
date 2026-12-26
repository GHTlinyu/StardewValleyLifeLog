namespace StardewValleyLifeLog.Data.Tables;

/// <summary>农作物施肥事件详情表（crop_fertilizing_event_details）的定义。</summary>
public static class CropFertilizingEventDetailTable
{
    /// <summary>创建 crop_fertilizing_event_details 表的 SQL。</summary>
    public const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS crop_fertilizing_event_details (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        game_event_id INTEGER NOT NULL,
        fertilizer_id TEXT NOT NULL,
        fertilizer_name TEXT NOT NULL,
        crop_item_id TEXT,
        crop_item_name TEXT,
        is_garden_pot INTEGER NOT NULL
    );";

    /// <summary>crop_fertilizing_event_details 表的索引 SQL，用于按通用事件 ID 关联查询；唯一索引保证一个通用事件只对应一条详情。</summary>
    public static readonly string[] CreateIndexSqls =
    {
        "CREATE UNIQUE INDEX IF NOT EXISTS idx_crop_fertilizing_event_details_game_event_id ON crop_fertilizing_event_details (game_event_id);",
    };
}
