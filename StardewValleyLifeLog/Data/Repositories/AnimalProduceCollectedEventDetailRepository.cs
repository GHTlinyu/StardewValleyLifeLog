using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// 家畜产物收集事件详情表（animal_produce_collected_event_details）的数据仓储。
/// </summary>
internal static class AnimalProduceCollectedEventDetailRepository
{
    /// <summary>插入一条家畜产物收集事件详情记录。</summary>
    /// <param name="detail">要插入的家畜产物收集事件详情。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>animal_produce_collected_event_details.id</c>；失败返回 0。</returns>
    public static int Insert(AnimalProduceCollectedEventDetail detail, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO animal_produce_collected_event_details (
                    game_event_id, item_id, item_name, quantity, quality, animal_type_id, animal_type_name, animal_name, animal_unique_id
                ) VALUES (
                    $gameEventId, $itemId, $itemName, $quantity, $quality, $animalTypeId, $animalTypeName, $animalName, $animalUniqueId
                );";
                command.Parameters.AddWithValue("$gameEventId", detail.GameEventId);
                command.Parameters.AddWithValue("$itemId", detail.ItemId);
                command.Parameters.AddWithValue("$itemName", detail.ItemName);
                command.Parameters.AddWithValue("$quantity", detail.Quantity);
                command.Parameters.AddWithValue("$quality", detail.Quality);
                command.Parameters.AddWithValue(
                    "$animalTypeId",
                    (object?)detail.AnimalTypeId ?? DBNull.Value
                );
                command.Parameters.AddWithValue(
                    "$animalTypeName",
                    (object?)detail.AnimalTypeName ?? DBNull.Value
                );
                command.Parameters.AddWithValue(
                    "$animalName",
                    (object?)detail.AnimalName ?? DBNull.Value
                );
                command.Parameters.AddWithValue(
                    "$animalUniqueId",
                    (object?)detail.AnimalUniqueId ?? DBNull.Value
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
                $"AnimalProduceCollectedEventDetailRepository：写入 animal_produce_collected_event_details 失败（GameEventId={detail.GameEventId}，ItemId={detail.ItemId}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
