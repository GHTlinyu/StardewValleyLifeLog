using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// 炸弹爆炸掉落表（bomb_explosion_event_drops）的数据仓储。
/// </summary>
internal static class BombExplosionEventDropRepository
{
    /// <summary>插入一条炸弹爆炸掉落记录。</summary>
    /// <param name="drop">要插入的掉落记录。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>bomb_explosion_event_drops.id</c>；失败返回 0。</returns>
    public static int Insert(BombExplosionEventDrop drop, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO bomb_explosion_event_drops (
                    game_event_id, item_id, item_name, quantity
                ) VALUES (
                    $gameEventId, $itemId, $itemName, $quantity
                );";
                command.Parameters.AddWithValue("$gameEventId", drop.GameEventId);
                command.Parameters.AddWithValue("$itemId", drop.ItemId);
                command.Parameters.AddWithValue("$itemName", drop.ItemName);
                command.Parameters.AddWithValue("$quantity", drop.Quantity);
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
                $"BombExplosionEventDropRepository：写入 bomb_explosion_event_drops 失败（GameEventId={drop.GameEventId}，ItemId={drop.ItemId}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
