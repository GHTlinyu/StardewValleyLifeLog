using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// 炸弹爆炸事件详情表（bomb_explosion_event_details）的数据仓储。
/// </summary>
internal static class BombExplosionEventDetailRepository
{
    /// <summary>插入一条炸弹爆炸事件详情记录。</summary>
    /// <param name="detail">要插入的炸弹爆炸事件详情。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>bomb_explosion_event_details.id</c>；失败返回 0。</returns>
    public static int Insert(BombExplosionEventDetail detail, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO bomb_explosion_event_details (
                    game_event_id, bomb_id, bomb_name, radius
                ) VALUES (
                    $gameEventId, $bombId, $bombName, $radius
                );";
                command.Parameters.AddWithValue("$gameEventId", detail.GameEventId);
                command.Parameters.AddWithValue("$bombId", detail.BombId);
                command.Parameters.AddWithValue("$bombName", detail.BombName);
                command.Parameters.AddWithValue("$radius", detail.Radius);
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
                $"BombExplosionEventDetailRepository：写入 bomb_explosion_event_details 失败（GameEventId={detail.GameEventId}，BombId={detail.BombId}，Radius={detail.Radius}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
