using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// 钓鱼事件详情表（fish_caught_event_details）的数据仓储。
/// </summary>
internal static class FishCaughtEventDetailRepository
{
    /// <summary>插入一条钓鱼事件详情记录。</summary>
    /// <param name="detail">要插入的钓鱼事件详情。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>fish_caught_event_details.id</c>；失败返回 0。</returns>
    public static int Insert(FishCaughtEventDetail detail, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO fish_caught_event_details (
                    game_event_id, item_id, item_name, quantity, quality,
                    fish_size, is_perfect, has_treasure, duration_seconds
                ) VALUES (
                    $gameEventId, $itemId, $itemName, $quantity, $quality,
                    $fishSize, $isPerfect, $hasTreasure, $durationSeconds
                );";
                command.Parameters.AddWithValue("$gameEventId", detail.GameEventId);
                command.Parameters.AddWithValue("$itemId", (object?)detail.ItemId ?? DBNull.Value);
                command.Parameters.AddWithValue("$itemName", (object?)detail.ItemName ?? DBNull.Value);
                command.Parameters.AddWithValue("$quantity", detail.Quantity);
                command.Parameters.AddWithValue("$quality", detail.Quality);
                command.Parameters.AddWithValue("$fishSize", (object?)detail.FishSize ?? DBNull.Value);
                command.Parameters.AddWithValue("$isPerfect", detail.IsPerfect ? 1 : 0);
                command.Parameters.AddWithValue("$hasTreasure", detail.HasTreasure ? 1 : 0);
                command.Parameters.AddWithValue(
                    "$durationSeconds",
                    (object?)detail.DurationSeconds ?? DBNull.Value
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
                $"FishCaughtEventDetailRepository：写入 fish_caught_event_details 失败（GameEventId={detail.GameEventId}，ItemId={detail.ItemId ?? "(null)"}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
