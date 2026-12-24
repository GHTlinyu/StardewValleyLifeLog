using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// 里程碑事件详情表（milestone_event_details）的数据仓储。
/// </summary>
internal static class MilestoneEventDetailRepository
{
    /// <summary>插入一条里程碑事件详情记录。</summary>
    /// <param name="detail">要插入的里程碑事件详情。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>milestone_event_details.id</c>；失败返回 0。</returns>
    public static int Insert(MilestoneEventDetail detail, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO milestone_event_details (
                    game_event_id, bundle_id, bundle_name, area_id, area_name, project_id, project_name
                ) VALUES (
                    $gameEventId, $bundleId, $bundleName, $areaId, $areaName, $projectId, $projectName
                );";
                command.Parameters.AddWithValue("$gameEventId", detail.GameEventId);
                command.Parameters.AddWithValue(
                    "$bundleId",
                    (object?)detail.BundleId ?? DBNull.Value
                );
                command.Parameters.AddWithValue(
                    "$bundleName",
                    (object?)detail.BundleName ?? DBNull.Value
                );
                command.Parameters.AddWithValue(
                    "$areaId",
                    (object?)detail.AreaId ?? DBNull.Value
                );
                command.Parameters.AddWithValue(
                    "$areaName",
                    (object?)detail.AreaName ?? DBNull.Value
                );
                command.Parameters.AddWithValue(
                    "$projectId",
                    (object?)detail.ProjectId ?? DBNull.Value
                );
                command.Parameters.AddWithValue(
                    "$projectName",
                    (object?)detail.ProjectName ?? DBNull.Value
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
                $"MilestoneEventDetailRepository：写入 milestone_event_details 失败（GameEventId={detail.GameEventId}，BundleId={detail.BundleId?.ToString() ?? "(null)"}，AreaId={detail.AreaId?.ToString() ?? "(null)"}，ProjectId={detail.ProjectId ?? "(null)"}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
