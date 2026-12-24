using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// 伐木事件详情表（tree_chopped_event_details）的数据仓储。
/// </summary>
internal static class TreeChoppedEventDetailRepository
{
    /// <summary>插入一条伐木事件详情记录。</summary>
    /// <param name="detail">要插入的伐木事件详情。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>tree_chopped_event_details.id</c>；失败返回 0。</returns>
    public static int Insert(TreeChoppedEventDetail detail, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO tree_chopped_event_details (
                    game_event_id, tree_type
                ) VALUES (
                    $gameEventId, $treeType
                );";
                command.Parameters.AddWithValue("$gameEventId", detail.GameEventId);
                command.Parameters.AddWithValue("$treeType", detail.TreeType);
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
                $"TreeChoppedEventDetailRepository：写入 tree_chopped_event_details 失败（GameEventId={detail.GameEventId}，TreeType={detail.TreeType}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
