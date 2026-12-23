using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// 农作物收获事件详情表（crop_harvest_event_details）的数据仓储。
/// </summary>
internal static class CropHarvestEventDetailRepository
{
    /// <summary>插入一条农作物收获事件详情记录。</summary>
    /// <param name="detail">要插入的农作物收获事件详情。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>crop_harvest_event_details.id</c>；失败返回 0。</returns>
    public static int Insert(CropHarvestEventDetail detail, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO crop_harvest_event_details (
                    game_event_id, harvest_type, item_id, item_name, quantity, quality
                ) VALUES (
                    $gameEventId, $harvestType, $itemId, $itemName, $quantity, $quality
                );";
                command.Parameters.AddWithValue("$gameEventId", detail.GameEventId);
                command.Parameters.AddWithValue("$harvestType", detail.HarvestType);
                command.Parameters.AddWithValue("$itemId", detail.ItemId);
                command.Parameters.AddWithValue("$itemName", detail.ItemName);
                command.Parameters.AddWithValue("$quantity", detail.Quantity);
                command.Parameters.AddWithValue("$quality", detail.Quality);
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
                $"CropHarvestEventDetailRepository：写入 crop_harvest_event_details 失败（GameEventId={detail.GameEventId}，HarvestType={detail.HarvestType}，ItemId={detail.ItemId}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
