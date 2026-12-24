using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// 玩家技能升级事件详情表（skill_level_up_event_details）的数据仓储。
/// </summary>
internal static class SkillLevelUpEventDetailRepository
{
    /// <summary>插入一条玩家技能升级事件详情记录。</summary>
    /// <param name="detail">要插入的玩家技能升级事件详情。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>skill_level_up_event_details.id</c>；失败返回 0。</returns>
    public static int Insert(SkillLevelUpEventDetail detail, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO skill_level_up_event_details (
                    game_event_id, skill_id, skill_name, level_before, level_after, profession_id, profession_name
                ) VALUES (
                    $gameEventId, $skillId, $skillName, $levelBefore, $levelAfter, $professionId, $professionName
                );";
                command.Parameters.AddWithValue("$gameEventId", detail.GameEventId);
                command.Parameters.AddWithValue("$skillId", detail.SkillId);
                command.Parameters.AddWithValue("$skillName", detail.SkillName);
                command.Parameters.AddWithValue("$levelBefore", detail.LevelBefore);
                command.Parameters.AddWithValue("$levelAfter", detail.LevelAfter);
                command.Parameters.AddWithValue(
                    "$professionId",
                    (object?)detail.ProfessionId ?? DBNull.Value
                );
                command.Parameters.AddWithValue(
                    "$professionName",
                    (object?)detail.ProfessionName ?? DBNull.Value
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
                $"SkillLevelUpEventDetailRepository：写入 skill_level_up_event_details 失败（GameEventId={detail.GameEventId}，SkillId={detail.SkillId}，LevelAfter={detail.LevelAfter}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
