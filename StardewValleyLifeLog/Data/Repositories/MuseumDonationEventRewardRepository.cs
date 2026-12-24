using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// 博物馆捐赠奖励表（museum_donation_event_reward）的数据仓储。
/// </summary>
internal static class MuseumDonationEventRewardRepository
{
    /// <summary>插入一条博物馆捐赠奖励记录。</summary>
    /// <param name="reward">要插入的博物馆捐赠奖励。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>museum_donation_event_reward.id</c>；失败返回 0。</returns>
    public static int Insert(MuseumDonationEventReward reward, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO museum_donation_event_reward (
                    game_event_id, reward_id, reward_item_id, reward_item_name, quantity
                ) VALUES (
                    $gameEventId, $rewardId, $rewardItemId, $rewardItemName, $quantity
                );";
                command.Parameters.AddWithValue("$gameEventId", reward.GameEventId);
                command.Parameters.AddWithValue("$rewardId", reward.RewardId);
                command.Parameters.AddWithValue(
                    "$rewardItemId",
                    (object?)reward.RewardItemId ?? DBNull.Value
                );
                command.Parameters.AddWithValue(
                    "$rewardItemName",
                    (object?)reward.RewardItemName ?? DBNull.Value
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
                $"MuseumDonationEventRewardRepository：写入 museum_donation_event_reward 失败（GameEventId={reward.GameEventId}，RewardId={reward.RewardId}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
