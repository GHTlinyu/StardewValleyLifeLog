using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// 手工制品收获事件详情表（artisan_goods_harvest_event_details）的数据仓储。
/// </summary>
internal static class ArtisanGoodsHarvestEventDetailRepository
{
    /// <summary>插入一条手工制品收获事件详情记录。</summary>
    /// <param name="detail">要插入的手工制品收获事件详情。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>artisan_goods_harvest_event_details.id</c>；失败返回 0。</returns>
    public static int Insert(ArtisanGoodsHarvestEventDetail detail, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO artisan_goods_harvest_event_details (
                    game_event_id, item_id, item_name, quantity, quality, machine_id, machine_name
                ) VALUES (
                    $gameEventId, $itemId, $itemName, $quantity, $quality, $machineId, $machineName
                );";
                command.Parameters.AddWithValue("$gameEventId", detail.GameEventId);
                command.Parameters.AddWithValue("$itemId", detail.ItemId);
                command.Parameters.AddWithValue("$itemName", detail.ItemName);
                command.Parameters.AddWithValue("$quantity", detail.Quantity);
                command.Parameters.AddWithValue("$quality", detail.Quality);
                command.Parameters.AddWithValue("$machineId", detail.MachineId);
                command.Parameters.AddWithValue("$machineName", detail.MachineName);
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
                $"ArtisanGoodsHarvestEventDetailRepository：写入 artisan_goods_harvest_event_details 失败（GameEventId={detail.GameEventId}，ItemId={detail.ItemId}，MachineId={detail.MachineId}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
