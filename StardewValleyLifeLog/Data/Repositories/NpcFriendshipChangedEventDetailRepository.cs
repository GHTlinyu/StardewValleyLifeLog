using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// NPC 好感度变化事件详情表（npc_friendship_changed_event_details）的数据仓储。
/// </summary>
internal static class NpcFriendshipChangedEventDetailRepository
{
    /// <summary>插入一条 NPC 好感度变化事件详情记录。</summary>
    /// <param name="detail">要插入的 NPC 好感度变化事件详情。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>npc_friendship_changed_event_details.id</c>；失败返回 0。</returns>
    public static int Insert(NpcFriendshipChangedEventDetail detail, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO npc_friendship_changed_event_details (
                    game_event_id, npc_id, npc_name, friendship_before, friendship_after, friendship_change, change_reason
                ) VALUES (
                    $gameEventId, $npcId, $npcName, $friendshipBefore, $friendshipAfter, $friendshipChange, $changeReason
                );";
                command.Parameters.AddWithValue("$gameEventId", detail.GameEventId);
                command.Parameters.AddWithValue("$npcId", detail.NpcId);
                command.Parameters.AddWithValue("$npcName", detail.NpcName);
                command.Parameters.AddWithValue("$friendshipBefore", detail.FriendshipBefore);
                command.Parameters.AddWithValue("$friendshipAfter", detail.FriendshipAfter);
                command.Parameters.AddWithValue("$friendshipChange", detail.FriendshipChange);
                command.Parameters.AddWithValue("$changeReason", detail.ChangeReason);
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
                $"NpcFriendshipChangedEventDetailRepository：写入 npc_friendship_changed_event_details 失败（GameEventId={detail.GameEventId}，NpcId={detail.NpcId}，ChangeReason={detail.ChangeReason}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
