using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// 翻垃圾桶事件详情表（trash_can_search_event_details）的数据仓储。
/// </summary>
internal static class TrashCanSearchEventDetailRepository
{
    /// <summary>插入一条翻垃圾桶事件详情记录。</summary>
    /// <param name="detail">要插入的翻垃圾桶事件详情。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>trash_can_search_event_details.id</c>；失败返回 0。</returns>
    public static int Insert(TrashCanSearchEventDetail detail, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO trash_can_search_event_details (
                    game_event_id, trash_can_id, item_id, item_name, quantity, quality,
                    is_mega_success, is_double_mega_success, witness_npc_id, witness_npc_name,
                    friendship_change
                ) VALUES (
                    $gameEventId, $trashCanId, $itemId, $itemName, $quantity, $quality,
                    $isMegaSuccess, $isDoubleMegaSuccess, $witnessNpcId, $witnessNpcName,
                    $friendshipChange
                );";
                command.Parameters.AddWithValue("$gameEventId", detail.GameEventId);
                command.Parameters.AddWithValue("$trashCanId", detail.TrashCanId);
                command.Parameters.AddWithValue("$itemId", (object?)detail.ItemId ?? DBNull.Value);
                command.Parameters.AddWithValue("$itemName", (object?)detail.ItemName ?? DBNull.Value);
                command.Parameters.AddWithValue("$quantity", detail.Quantity);
                command.Parameters.AddWithValue("$quality", detail.Quality);
                command.Parameters.AddWithValue("$isMegaSuccess", detail.IsMegaSuccess ? 1 : 0);
                command.Parameters.AddWithValue(
                    "$isDoubleMegaSuccess",
                    detail.IsDoubleMegaSuccess ? 1 : 0
                );
                command.Parameters.AddWithValue(
                    "$witnessNpcId",
                    (object?)detail.WitnessNpcId ?? DBNull.Value
                );
                command.Parameters.AddWithValue(
                    "$witnessNpcName",
                    (object?)detail.WitnessNpcName ?? DBNull.Value
                );
                command.Parameters.AddWithValue(
                    "$friendshipChange",
                    (object?)detail.FriendshipChange ?? DBNull.Value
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
                $"TrashCanSearchEventDetailRepository：写入 trash_can_search_event_details 失败（GameEventId={detail.GameEventId}，TrashCanId={detail.TrashCanId}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
