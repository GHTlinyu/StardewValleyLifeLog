namespace StardewValleyLifeLog.Data.Tables;

/// <summary>通电话事件详情表（phone_call_event_details）的定义。</summary>
public static class PhoneCallEventDetailTable
{
    /// <summary>创建 phone_call_event_details 表的 SQL。</summary>
    public const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS phone_call_event_details (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        game_event_id INTEGER NOT NULL,
        npc_id TEXT,
        npc_name TEXT,
        action_id TEXT NOT NULL,
        action_name TEXT NOT NULL
    );";

    /// <summary>phone_call_event_details 表的索引 SQL，用于按通用事件 ID 关联查询；唯一索引保证一个通用事件只对应一条详情。</summary>
    public static readonly string[] CreateIndexSqls =
    {
        "CREATE UNIQUE INDEX IF NOT EXISTS idx_phone_call_event_details_game_event_id ON phone_call_event_details (game_event_id);",
    };
}
