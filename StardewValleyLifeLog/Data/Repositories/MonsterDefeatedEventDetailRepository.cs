using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// 怪物击败事件详情表（monster_defeated_event_details）的数据仓储。
/// </summary>
internal static class MonsterDefeatedEventDetailRepository
{
    /// <summary>插入一条怪物击败事件详情记录。</summary>
    /// <param name="detail">要插入的怪物击败事件详情。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>monster_defeated_event_details.id</c>；失败返回 0。</returns>
    public static int Insert(MonsterDefeatedEventDetail detail, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO monster_defeated_event_details (
                    game_event_id, monster_id, monster_name, floor_level, weapon, weapon_id, weapon_level
                ) VALUES (
                    $gameEventId, $monsterId, $monsterName, $floorLevel, $weapon, $weaponId, $weaponLevel
                );";
                command.Parameters.AddWithValue("$gameEventId", detail.GameEventId);
                command.Parameters.AddWithValue("$monsterId", detail.MonsterId);
                command.Parameters.AddWithValue("$monsterName", detail.MonsterName);
                command.Parameters.AddWithValue(
                    "$floorLevel",
                    (object?)detail.FloorLevel ?? DBNull.Value
                );
                command.Parameters.AddWithValue(
                    "$weapon",
                    (object?)detail.Weapon ?? DBNull.Value
                );
                command.Parameters.AddWithValue(
                    "$weaponId",
                    (object?)detail.WeaponId ?? DBNull.Value
                );
                command.Parameters.AddWithValue("$weaponLevel", detail.WeaponLevel);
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
                $"MonsterDefeatedEventDetailRepository：写入 monster_defeated_event_details 失败（GameEventId={detail.GameEventId}，MonsterId={detail.MonsterId}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
