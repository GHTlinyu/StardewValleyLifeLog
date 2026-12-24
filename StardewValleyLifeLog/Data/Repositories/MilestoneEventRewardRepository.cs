using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// 里程碑奖励表（milestone_event_rewards）的数据仓储。
/// </summary>
internal static class MilestoneEventRewardRepository
{
    /// <summary>插入一条里程碑奖励记录。</summary>
    /// <param name="reward">要插入的里程碑奖励。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>milestone_event_rewards.id</c>；失败返回 0。</returns>
    public static int Insert(MilestoneEventReward reward, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO milestone_event_rewards (
                    game_event_id, reward_type, reward_id, reward_name, quantity, quality
                ) VALUES (
                    $gameEventId, $rewardType, $rewardId, $rewardName, $quantity, $quality
                );";
                command.Parameters.AddWithValue("$gameEventId", reward.GameEventId);
                command.Parameters.AddWithValue("$rewardType", reward.RewardType);
                command.Parameters.AddWithValue("$rewardId", reward.RewardId);
                command.Parameters.AddWithValue("$rewardName", reward.RewardName);
                command.Parameters.AddWithValue("$quantity", reward.Quantity);
                command.Parameters.AddWithValue("$quality", reward.Quality);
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
                $"MilestoneEventRewardRepository：写入 milestone_event_rewards 失败（GameEventId={reward.GameEventId}，RewardType={reward.RewardType}，RewardId={reward.RewardId}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
