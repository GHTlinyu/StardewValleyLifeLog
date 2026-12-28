using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// 通用事件表（game_events）的数据仓储。
/// </summary>
internal static class GameEventRepository
{
    /// <summary>插入一条通用事件记录。</summary>
    /// <param name="gameEvent">要插入的通用事件。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>game_events.id</c>；失败返回 0。</returns>
    public static int Insert(GameEvent gameEvent, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO game_events (
                    event_type, category, save_id, game_day, game_time,
                    occurred_at, which_farm, location_name, tile_x, tile_y, weather, daily_luck
                ) VALUES (
                    $eventType, $category, $saveId, $gameDay, $gameTime,
                    $occurredAt, $whichFarm, $locationName, $tileX, $tileY, $weather, $dailyLuck
                );";
                command.Parameters.AddWithValue("$eventType", gameEvent.EventType);
                command.Parameters.AddWithValue("$category", gameEvent.Category);
                command.Parameters.AddWithValue("$saveId", gameEvent.SaveId);
                command.Parameters.AddWithValue("$gameDay", gameEvent.GameDay);
                command.Parameters.AddWithValue("$gameTime", gameEvent.GameTime);
                command.Parameters.AddWithValue("$occurredAt", gameEvent.OccurredAt);
                command.Parameters.AddWithValue("$whichFarm", gameEvent.WhichFarm);
                command.Parameters.AddWithValue("$locationName", (object?)gameEvent.LocationName ?? DBNull.Value);
                command.Parameters.AddWithValue("$tileX", (object?)gameEvent.TileX ?? DBNull.Value);
                command.Parameters.AddWithValue("$tileY", (object?)gameEvent.TileY ?? DBNull.Value);
                command.Parameters.AddWithValue("$weather", (object?)gameEvent.Weather ?? DBNull.Value);
                command.Parameters.AddWithValue("$dailyLuck", (object?)gameEvent.DailyLuck ?? DBNull.Value);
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
                $"GameEventRepository：写入 game_events 失败（EventType={gameEvent.EventType}，SaveId={gameEvent.SaveId}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
