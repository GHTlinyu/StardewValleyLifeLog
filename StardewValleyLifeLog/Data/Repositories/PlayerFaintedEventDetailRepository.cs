using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// 玩家晕倒/击倒事件详情表（player_fainted_event_details）的数据仓储。
/// </summary>
internal static class PlayerFaintedEventDetailRepository
{
    /// <summary>插入一条玩家晕倒/击倒事件详情记录。</summary>
    /// <param name="detail">要插入的玩家晕倒/击倒事件详情。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>player_fainted_event_details.id</c>；失败返回 0。</returns>
    public static int Insert(PlayerFaintedEventDetail detail, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO player_fainted_event_details (
                    game_event_id, floor_level, monster_id, monster_name, stamina, health
                ) VALUES (
                    $gameEventId, $floorLevel, $monsterId, $monsterName, $stamina, $health
                );";
                command.Parameters.AddWithValue("$gameEventId", detail.GameEventId);
                command.Parameters.AddWithValue(
                    "$floorLevel",
                    (object?)detail.FloorLevel ?? DBNull.Value
                );
                command.Parameters.AddWithValue(
                    "$monsterId",
                    (object?)detail.MonsterId ?? DBNull.Value
                );
                command.Parameters.AddWithValue(
                    "$monsterName",
                    (object?)detail.MonsterName ?? DBNull.Value
                );
                command.Parameters.AddWithValue("$stamina", detail.Stamina);
                command.Parameters.AddWithValue("$health", detail.Health);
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
                $"PlayerFaintedEventDetailRepository：写入 player_fainted_event_details 失败（GameEventId={detail.GameEventId}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
