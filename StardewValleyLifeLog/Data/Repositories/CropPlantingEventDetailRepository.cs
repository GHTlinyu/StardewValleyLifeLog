using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// 种植事件详情表（crop_planting_event_details）的数据仓储。
/// </summary>
internal static class CropPlantingEventDetailRepository
{
    /// <summary>插入一条种植事件详情记录。</summary>
    /// <param name="detail">要插入的种植事件详情。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>crop_planting_event_details.id</c>；失败返回 0。</returns>
    public static int Insert(CropPlantingEventDetail detail, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO crop_planting_event_details (
                    game_event_id, seed_id, seed_name, is_garden_pot
                ) VALUES (
                    $gameEventId, $seedId, $seedName, $isGardenPot
                );";
                command.Parameters.AddWithValue("$gameEventId", detail.GameEventId);
                command.Parameters.AddWithValue("$seedId", detail.SeedId);
                command.Parameters.AddWithValue("$seedName", detail.SeedName);
                command.Parameters.AddWithValue(
                    "$isGardenPot",
                    detail.IsGardenPot ? 1 : 0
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
                $"CropPlantingEventDetailRepository：写入 crop_planting_event_details 失败（GameEventId={detail.GameEventId}，SeedId={detail.SeedId}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
