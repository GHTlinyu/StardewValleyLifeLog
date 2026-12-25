namespace StardewValleyLifeLog.Data.Tables;

/// <summary>NPC 送礼事件详情表（npc_gift_event_details）的定义。</summary>
public static class NpcGiftEventDetailTable
{
    /// <summary>创建 npc_gift_event_details 表的 SQL。</summary>
    public const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS npc_gift_event_details (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        game_event_id INTEGER NOT NULL,
        npc_id TEXT NOT NULL,
        npc_name TEXT NOT NULL,
        item_id TEXT NOT NULL,
        item_name TEXT NOT NULL,
        quality INTEGER NOT NULL,
        reaction TEXT NOT NULL,
        response_text TEXT
    );";

    /// <summary>npc_gift_event_details 表的索引 SQL，用于按通用事件 ID 关联查询；唯一索引保证一个通用事件只对应一条详情。</summary>
    public static readonly string[] CreateIndexSqls =
    {
        "CREATE UNIQUE INDEX IF NOT EXISTS idx_npc_gift_event_details_game_event_id ON npc_gift_event_details (game_event_id);",
    };
}
