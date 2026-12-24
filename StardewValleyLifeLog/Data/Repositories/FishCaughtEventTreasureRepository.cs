using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// 钓鱼宝箱物品表（fish_caught_event_treasures）的数据仓储。
/// </summary>
internal static class FishCaughtEventTreasureRepository
{
    /// <summary>插入一条钓鱼宝箱物品记录。</summary>
    /// <param name="treasure">要插入的宝箱物品。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>fish_caught_event_treasures.id</c>；失败返回 0。</returns>
    public static int Insert(FishCaughtEventTreasure treasure, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO fish_caught_event_treasures (
                    game_event_id, item_id, item_name, quantity, quality
                ) VALUES (
                    $gameEventId, $itemId, $itemName, $quantity, $quality
                );";
                command.Parameters.AddWithValue("$gameEventId", treasure.GameEventId);
                command.Parameters.AddWithValue("$itemId", treasure.ItemId);
                command.Parameters.AddWithValue("$itemName", treasure.ItemName);
                command.Parameters.AddWithValue("$quantity", treasure.Quantity);
                command.Parameters.AddWithValue("$quality", treasure.Quality);
                if (command.ExecuteNonQuery() == 0)
                {
                    return 0;
                }

                using SqliteCommand idCommand = connection.CreateCommand();
                idCommand.CommandText = "SELECT last_insert_rowid();";
                return Convert.ToInt32(idCommand.ExecuteScalar());
            });
        }
        catch (Exception ex)
        {
            monitor.Log(
                $"FishCaughtEventTreasureRepository：写入 fish_caught_event_treasures 失败（GameEventId={treasure.GameEventId}，ItemId={treasure.ItemId}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
