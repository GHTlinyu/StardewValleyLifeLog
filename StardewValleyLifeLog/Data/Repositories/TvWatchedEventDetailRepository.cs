using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// 看电视事件详情表（tv_watched_event_details）的数据仓储。
/// </summary>
internal static class TvWatchedEventDetailRepository
{
    /// <summary>插入一条看电视事件详情记录。</summary>
    /// <param name="detail">要插入的看电视事件详情。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>tv_watched_event_details.id</c>；失败返回 0。</returns>
    public static int Insert(TvWatchedEventDetail detail, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO tv_watched_event_details (
                    game_event_id, program_id, program_name
                ) VALUES (
                    $gameEventId, $programId, $programName
                );";
                command.Parameters.AddWithValue("$gameEventId", detail.GameEventId);
                command.Parameters.AddWithValue("$programId", detail.ProgramId);
                command.Parameters.AddWithValue("$programName", detail.ProgramName);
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
                $"TvWatchedEventDetailRepository：写入 tv_watched_event_details 失败（GameEventId={detail.GameEventId}，ProgramId={detail.ProgramId}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
