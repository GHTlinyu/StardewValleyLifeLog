namespace StardewValleyLifeLog.Data.Tables;

/// <summary>NPC 红心事件详情表（npc_heart_event_details）的定义。</summary>
public static class NpcHeartEventDetailTable
{
    /// <summary>创建 npc_heart_event_details 表的 SQL。</summary>
    public const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS npc_heart_event_details (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        game_event_id INTEGER NOT NULL,
        npc_id TEXT NOT NULL,
        npc_name TEXT NOT NULL,
        heart_points INTEGER NOT NULL,
        heart_level_event INTEGER NOT NULL
    );";

    /// <summary>npc_heart_event_details 表的索引 SQL，用于按通用事件 ID 关联查询；多 NPC 群组事件一条通用事件可对应多条详情，因此使用非唯一索引。</summary>
    public static readonly string[] CreateIndexSqls =
    {
        "CREATE INDEX IF NOT EXISTS idx_npc_heart_event_details_game_event_id ON npc_heart_event_details (game_event_id);",
    };
}
