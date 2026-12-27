namespace StardewValleyLifeLog.Data.Tables;

/// <summary>NPC 好感度变化事件详情表（npc_friendship_changed_event_details）的定义。</summary>
public static class NpcFriendshipChangedEventDetailTable
{
    /// <summary>创建 npc_friendship_changed_event_details 表的 SQL。</summary>
    public const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS npc_friendship_changed_event_details (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        game_event_id INTEGER NOT NULL,
        npc_id TEXT NOT NULL,
        npc_name TEXT NOT NULL,
        friendship_before INTEGER NOT NULL,
        friendship_after INTEGER NOT NULL,
        friendship_change INTEGER NOT NULL,
        change_reason TEXT NOT NULL
    );";

    /// <summary>npc_friendship_changed_event_details 表的索引 SQL，用于按通用事件 ID 关联查询；唯一索引保证一个通用事件只对应一条详情。</summary>
    public static readonly string[] CreateIndexSqls =
    {
        "CREATE UNIQUE INDEX IF NOT EXISTS idx_npc_friendship_changed_event_details_game_event_id ON npc_friendship_changed_event_details (game_event_id);",
    };
}
