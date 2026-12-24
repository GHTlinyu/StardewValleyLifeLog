using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// 炸弹爆炸被摧毁物表（bomb_explosion_event_destroyed_objects）的数据仓储。
/// </summary>
internal static class BombExplosionEventDestroyedObjectRepository
{
    /// <summary>插入一条炸弹爆炸被摧毁物记录。</summary>
    /// <param name="destroyedObject">要插入的被摧毁物记录。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>bomb_explosion_event_destroyed_objects.id</c>；失败返回 0。</returns>
    public static int Insert(BombExplosionEventDestroyedObject destroyedObject, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO bomb_explosion_event_destroyed_objects (
                    game_event_id, target_type, target_id, target_name, quantity
                ) VALUES (
                    $gameEventId, $targetType, $targetId, $targetName, $quantity
                );";
                command.Parameters.AddWithValue("$gameEventId", destroyedObject.GameEventId);
                command.Parameters.AddWithValue("$targetType", destroyedObject.TargetType);
                command.Parameters.AddWithValue("$targetId", destroyedObject.TargetId);
                command.Parameters.AddWithValue("$targetName", destroyedObject.TargetName);
                command.Parameters.AddWithValue("$quantity", destroyedObject.Quantity);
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
                $"BombExplosionEventDestroyedObjectRepository：写入 bomb_explosion_event_destroyed_objects 失败（GameEventId={destroyedObject.GameEventId}，TargetType={destroyedObject.TargetType}，TargetId={destroyedObject.TargetId}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
