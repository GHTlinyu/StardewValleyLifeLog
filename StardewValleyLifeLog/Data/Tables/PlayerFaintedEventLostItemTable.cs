namespace StardewValleyLifeLog.Data.Tables;

/// <summary>玩家晕倒/击倒损失物品表（player_fainted_event_lost_items）的定义。</summary>
public static class PlayerFaintedEventLostItemTable
{
    /// <summary>创建 player_fainted_event_lost_items 表的 SQL。</summary>
    public const string CreateTableSql = @"CREATE TABLE IF NOT EXISTS player_fainted_event_lost_items (
        id INTEGER PRIMARY KEY AUTOINCREMENT,
        game_event_id INTEGER NOT NULL,
        item_id TEXT NOT NULL,
        item_name TEXT NOT NULL,
        quantity INTEGER NOT NULL,
        quality INTEGER NOT NULL
    );";

    /// <summary>player_fainted_event_lost_items 表的索引 SQL，用于按通用事件 ID 关联查询；一条晕倒/击倒事件可对应多条损失记录。</summary>
    public static readonly string[] CreateIndexSqls =
    {
        "CREATE INDEX IF NOT EXISTS idx_player_fainted_event_lost_items_game_event_id ON player_fainted_event_lost_items (game_event_id);",
    };
}
