using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// 玩家晕倒/击倒损失物品表（player_fainted_event_lost_items）的数据仓储。
/// </summary>
internal static class PlayerFaintedEventLostItemRepository
{
    /// <summary>插入一条玩家晕倒/击倒损失记录。</summary>
    /// <param name="lostItem">要插入的损失物品记录。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>player_fainted_event_lost_items.id</c>；失败返回 0。</returns>
    public static int Insert(PlayerFaintedEventLostItem lostItem, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO player_fainted_event_lost_items (
                    game_event_id, item_id, item_name, quantity, quality
                ) VALUES (
                    $gameEventId, $itemId, $itemName, $quantity, $quality
                );";
                command.Parameters.AddWithValue("$gameEventId", lostItem.GameEventId);
                command.Parameters.AddWithValue("$itemId", lostItem.ItemId);
                command.Parameters.AddWithValue("$itemName", lostItem.ItemName);
                command.Parameters.AddWithValue("$quantity", lostItem.Quantity);
                command.Parameters.AddWithValue("$quality", lostItem.Quality);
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
                $"PlayerFaintedEventLostItemRepository：写入 player_fainted_event_lost_items 失败（GameEventId={lostItem.GameEventId}，ItemId={lostItem.ItemId}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
