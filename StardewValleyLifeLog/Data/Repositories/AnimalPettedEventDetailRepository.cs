using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// 家畜摸摸事件详情表（animal_petted_event_details）的数据仓储。
/// </summary>
internal static class AnimalPettedEventDetailRepository
{
    /// <summary>插入一条家畜摸摸事件详情记录。</summary>
    /// <param name="detail">要插入的家畜摸摸事件详情。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>animal_petted_event_details.id</c>；失败返回 0。</returns>
    public static int Insert(AnimalPettedEventDetail detail, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO animal_petted_event_details (
                    game_event_id, animal_type_id, animal_type_name, animal_name, animal_unique_id, friendship_before, friendship_after
                ) VALUES (
                    $gameEventId, $animalTypeId, $animalTypeName, $animalName, $animalUniqueId, $friendshipBefore, $friendshipAfter
                );";
                command.Parameters.AddWithValue("$gameEventId", detail.GameEventId);
                command.Parameters.AddWithValue("$animalTypeId", detail.AnimalTypeId);
                command.Parameters.AddWithValue("$animalTypeName", detail.AnimalTypeName);
                command.Parameters.AddWithValue("$animalName", detail.AnimalName);
                command.Parameters.AddWithValue("$animalUniqueId", detail.AnimalUniqueId);
                command.Parameters.AddWithValue("$friendshipBefore", detail.FriendshipBefore);
                command.Parameters.AddWithValue("$friendshipAfter", detail.FriendshipAfter);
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
                $"AnimalPettedEventDetailRepository：写入 animal_petted_event_details 失败（GameEventId={detail.GameEventId}，AnimalTypeId={detail.AnimalTypeId}，AnimalUniqueId={detail.AnimalUniqueId}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
