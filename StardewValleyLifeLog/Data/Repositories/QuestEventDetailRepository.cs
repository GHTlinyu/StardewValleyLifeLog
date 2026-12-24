using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// 任务事件详情表（quest_event_details）的数据仓储。
/// </summary>
internal static class QuestEventDetailRepository
{
    /// <summary>插入一条任务事件详情记录。</summary>
    /// <param name="detail">要插入的任务事件详情。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>quest_event_details.id</c>；失败返回 0。</returns>
    public static int Insert(QuestEventDetail detail, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO quest_event_details (
                    game_event_id, quest_id, quest_name, quest_description, current_objective, npc_id, npc_name, status
                ) VALUES (
                    $gameEventId, $questId, $questName, $questDescription, $currentObjective, $npcId, $npcName, $status
                );";
                command.Parameters.AddWithValue("$gameEventId", detail.GameEventId);
                command.Parameters.AddWithValue("$questId", detail.QuestId);
                command.Parameters.AddWithValue("$questName", detail.QuestName);
                command.Parameters.AddWithValue("$questDescription", detail.QuestDescription);
                command.Parameters.AddWithValue("$currentObjective", detail.CurrentObjective);
                command.Parameters.AddWithValue(
                    "$npcId",
                    (object?)detail.NpcId ?? DBNull.Value
                );
                command.Parameters.AddWithValue(
                    "$npcName",
                    (object?)detail.NpcName ?? DBNull.Value
                );
                command.Parameters.AddWithValue("$status", detail.Status);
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
                $"QuestEventDetailRepository：写入 quest_event_details 失败（GameEventId={detail.GameEventId}，QuestId={detail.QuestId}，Status={detail.Status}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
