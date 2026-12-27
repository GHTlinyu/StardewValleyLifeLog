using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// 农作物浇水事件详情表（crop_watering_event_details）的数据仓储。
/// </summary>
internal static class CropWateringEventDetailRepository
{
    /// <summary>插入一条农作物浇水事件详情记录。</summary>
    /// <param name="detail">要插入的农作物浇水事件详情。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>crop_watering_event_details.id</c>；失败返回 0。</returns>
    public static int Insert(CropWateringEventDetail detail, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO crop_watering_event_details (
                    game_event_id, crop_item_id, crop_item_name, can_level, is_charged, stamina_cost, is_garden_pot
                ) VALUES (
                    $gameEventId, $cropItemId, $cropItemName, $canLevel, $isCharged, $staminaCost, $isGardenPot
                );";
                command.Parameters.AddWithValue("$gameEventId", detail.GameEventId);
                command.Parameters.AddWithValue(
                    "$cropItemId",
                    (object?)detail.CropItemId ?? DBNull.Value
                );
                command.Parameters.AddWithValue(
                    "$cropItemName",
                    (object?)detail.CropItemName ?? DBNull.Value
                );
                command.Parameters.AddWithValue("$canLevel", detail.CanLevel);
                command.Parameters.AddWithValue(
                    "$isCharged",
                    detail.IsCharged ? 1 : 0
                );
                command.Parameters.AddWithValue("$staminaCost", detail.StaminaCost);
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
                $"CropWateringEventDetailRepository：写入 crop_watering_event_details 失败（GameEventId={detail.GameEventId}，CropItemId={detail.CropItemId ?? "(null)"}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
