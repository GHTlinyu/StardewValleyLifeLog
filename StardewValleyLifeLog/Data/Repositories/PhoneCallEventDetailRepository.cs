using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// 通电话事件详情表（phone_call_event_details）的数据仓储。
/// </summary>
internal static class PhoneCallEventDetailRepository
{
    /// <summary>插入一条通电话事件详情记录。</summary>
    /// <param name="detail">要插入的通电话事件详情。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>phone_call_event_details.id</c>；失败返回 0。</returns>
    public static int Insert(PhoneCallEventDetail detail, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO phone_call_event_details (
                    game_event_id, npc_id, npc_name, action_id, action_name
                ) VALUES (
                    $gameEventId, $npcId, $npcName, $actionId, $actionName
                );";
                command.Parameters.AddWithValue("$gameEventId", detail.GameEventId);
                command.Parameters.AddWithValue("$npcId", (object?)detail.NpcId ?? DBNull.Value);
                command.Parameters.AddWithValue("$npcName", (object?)detail.NpcName ?? DBNull.Value);
                command.Parameters.AddWithValue("$actionId", detail.ActionId);
                command.Parameters.AddWithValue("$actionName", detail.ActionName);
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
                $"PhoneCallEventDetailRepository：写入 phone_call_event_details 失败（GameEventId={detail.GameEventId}，NpcId={detail.NpcId ?? "(null)"}，ActionId={detail.ActionId}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
