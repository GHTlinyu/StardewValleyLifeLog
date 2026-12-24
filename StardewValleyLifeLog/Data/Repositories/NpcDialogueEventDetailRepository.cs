using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// NPC 对话事件详情表（npc_dialogue_event_details）的数据仓储。
/// </summary>
internal static class NpcDialogueEventDetailRepository
{
    /// <summary>插入一条 NPC 对话事件详情记录。</summary>
    /// <param name="detail">要插入的对话事件详情。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>npc_dialogue_event_details.id</c>；失败返回 0。</returns>
    public static int Insert(NpcDialogueEventDetail detail, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO npc_dialogue_event_details (
                    game_event_id, npc_name, npc_display_name, dialogue_text
                ) VALUES (
                    $gameEventId, $npcName, $npcDisplayName, $dialogueText
                );";
                command.Parameters.AddWithValue("$gameEventId", detail.GameEventId);
                command.Parameters.AddWithValue("$npcName", detail.NpcName);
                command.Parameters.AddWithValue("$npcDisplayName", detail.NpcDisplayName);
                command.Parameters.AddWithValue("$dialogueText", detail.DialogueText);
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
                $"NpcDialogueEventDetailRepository：写入 npc_dialogue_event_details 失败（GameEventId={detail.GameEventId}，NpcName={detail.NpcName}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
