using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// 玩家穿搭事件详情表（player_outfit_changed_event_details）的数据仓储。
/// </summary>
internal static class PlayerOutfitChangedEventDetailRepository
{
    /// <summary>插入一条玩家穿搭事件详情记录。</summary>
    /// <param name="detail">要插入的玩家穿搭事件详情。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>player_outfit_changed_event_details.id</c>；失败返回 0。</returns>
    public static int Insert(PlayerOutfitChangedEventDetail detail, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO player_outfit_changed_event_details (
                    game_event_id, item_id, item_name, previous_item_id, previous_item_name
                ) VALUES (
                    $gameEventId, $itemId, $itemName, $previousItemId, $previousItemName
                );";
                command.Parameters.AddWithValue("$gameEventId", detail.GameEventId);
                command.Parameters.AddWithValue("$itemId", (object?)detail.ItemId ?? DBNull.Value);
                command.Parameters.AddWithValue("$itemName", (object?)detail.ItemName ?? DBNull.Value);
                command.Parameters.AddWithValue(
                    "$previousItemId",
                    (object?)detail.PreviousItemId ?? DBNull.Value
                );
                command.Parameters.AddWithValue(
                    "$previousItemName",
                    (object?)detail.PreviousItemName ?? DBNull.Value
                );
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
                $"PlayerOutfitChangedEventDetailRepository：写入 player_outfit_changed_event_details 失败（GameEventId={detail.GameEventId}，ItemId={detail.ItemId ?? "(null)"}，PreviousItemId={detail.PreviousItemId ?? "(null)"}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
