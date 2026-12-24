using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// 锄头挖掘事件详情表（hoe_digging_event_details）的数据仓储。
/// </summary>
internal static class HoeDiggingEventDetailRepository
{
    /// <summary>插入一条锄头挖掘事件详情记录。</summary>
    /// <param name="detail">要插入的锄头挖掘事件详情。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>hoe_digging_event_details.id</c>；失败返回 0。</returns>
    public static int Insert(HoeDiggingEventDetail detail, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO hoe_digging_event_details (
                    game_event_id, hoe_level, stamina_cost, is_charged
                ) VALUES (
                    $gameEventId, $hoeLevel, $staminaCost, $isCharged
                );";
                command.Parameters.AddWithValue("$gameEventId", detail.GameEventId);
                command.Parameters.AddWithValue("$hoeLevel", detail.HoeLevel);
                command.Parameters.AddWithValue("$staminaCost", detail.StaminaCost);
                command.Parameters.AddWithValue("$isCharged", detail.IsCharged ? 1 : 0);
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
                $"HoeDiggingEventDetailRepository：写入 hoe_digging_event_details 失败（GameEventId={detail.GameEventId}，HoeLevel={detail.HoeLevel}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
