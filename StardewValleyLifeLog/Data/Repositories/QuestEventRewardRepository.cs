using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// 任务奖励表（quest_event_rewards）的数据仓储。
/// </summary>
internal static class QuestEventRewardRepository
{
    /// <summary>插入一条任务奖励记录。</summary>
    /// <param name="reward">要插入的任务奖励。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>quest_event_rewards.id</c>；失败返回 0。</returns>
    public static int Insert(QuestEventReward reward, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO quest_event_rewards (
                    game_event_id, reward_type, reward_id, reward_name, quantity
                ) VALUES (
                    $gameEventId, $rewardType, $rewardId, $rewardName, $quantity
                );";
                command.Parameters.AddWithValue("$gameEventId", reward.GameEventId);
                command.Parameters.AddWithValue("$rewardType", reward.RewardType);
                command.Parameters.AddWithValue(
                    "$rewardId",
                    (object?)reward.RewardId ?? DBNull.Value
                );
                command.Parameters.AddWithValue(
                    "$rewardName",
                    (object?)reward.RewardName ?? DBNull.Value
                );
                command.Parameters.AddWithValue("$quantity", reward.Quantity);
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
                $"QuestEventRewardRepository：写入 quest_event_rewards 失败（GameEventId={reward.GameEventId}，RewardType={reward.RewardType}，RewardId={reward.RewardId ?? "(null)"}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
