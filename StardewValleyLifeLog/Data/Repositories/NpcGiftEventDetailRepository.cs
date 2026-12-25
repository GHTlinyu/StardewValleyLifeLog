using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// NPC 送礼事件详情表（npc_gift_event_details）的数据仓储。
/// </summary>
internal static class NpcGiftEventDetailRepository
{
    /// <summary>插入一条 NPC 送礼事件详情记录。</summary>
    /// <param name="detail">要插入的 NPC 送礼事件详情。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>npc_gift_event_details.id</c>；失败返回 0。</returns>
    public static int Insert(NpcGiftEventDetail detail, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO npc_gift_event_details (
                    game_event_id, npc_id, npc_name, item_id, item_name, quality, reaction, response_text
                ) VALUES (
                    $gameEventId, $npcId, $npcName, $itemId, $itemName, $quality, $reaction, $responseText
                );";
                command.Parameters.AddWithValue("$gameEventId", detail.GameEventId);
                command.Parameters.AddWithValue("$npcId", detail.NpcId);
                command.Parameters.AddWithValue("$npcName", detail.NpcName);
                command.Parameters.AddWithValue("$itemId", detail.ItemId);
                command.Parameters.AddWithValue("$itemName", detail.ItemName);
                command.Parameters.AddWithValue("$quality", detail.Quality);
                command.Parameters.AddWithValue("$reaction", detail.Reaction);
                command.Parameters.AddWithValue(
                    "$responseText",
                    (object?)detail.ResponseText ?? DBNull.Value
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
                $"NpcGiftEventDetailRepository：写入 npc_gift_event_details 失败（GameEventId={detail.GameEventId}，NpcId={detail.NpcId}，ItemId={detail.ItemId}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
