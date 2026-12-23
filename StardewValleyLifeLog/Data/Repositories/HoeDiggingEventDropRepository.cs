using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// 锄头挖掘物品掉落表（hoe_digging_event_drops）的数据仓储。
/// </summary>
internal static class HoeDiggingEventDropRepository
{
    /// <summary>插入一条锄头挖掘物品掉落记录。</summary>
    /// <param name="drop">要插入的挖掘物品掉落记录。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>hoe_digging_event_drops.id</c>；失败返回 0。</returns>
    public static int Insert(HoeDiggingEventDrop drop, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO hoe_digging_event_drops (
                    hoe_digging_event_detail_id, item_id, item_name, quantity, quality
                ) VALUES (
                    $detailId, $itemId, $itemName, $quantity, $quality
                );";
                command.Parameters.AddWithValue("$detailId", drop.HoeDiggingEventDetailId);
                command.Parameters.AddWithValue("$itemId", drop.ItemId);
                command.Parameters.AddWithValue("$itemName", drop.ItemName);
                command.Parameters.AddWithValue("$quantity", drop.Quantity);
                command.Parameters.AddWithValue("$quality", drop.Quality);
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
                $"HoeDiggingEventDropRepository：写入 hoe_digging_event_drops 失败（HoeDiggingEventDetailId={drop.HoeDiggingEventDetailId}，ItemId={drop.ItemId}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
