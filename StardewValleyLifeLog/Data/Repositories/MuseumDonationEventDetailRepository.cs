using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// 博物馆捐赠事件详情表（museum_donation_event_details）的数据仓储。
/// </summary>
internal static class MuseumDonationEventDetailRepository
{
    /// <summary>插入一条博物馆捐赠事件详情记录。</summary>
    /// <param name="detail">要插入的博物馆捐赠事件详情。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>museum_donation_event_details.id</c>；失败返回 0。</returns>
    public static int Insert(MuseumDonationEventDetail detail, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO museum_donation_event_details (
                    game_event_id, item_id, item_name
                ) VALUES (
                    $gameEventId, $itemId, $itemName
                );";
                command.Parameters.AddWithValue("$gameEventId", detail.GameEventId);
                command.Parameters.AddWithValue("$itemId", detail.ItemId);
                command.Parameters.AddWithValue("$itemName", detail.ItemName);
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
                $"MuseumDonationEventDetailRepository：写入 museum_donation_event_details 失败（GameEventId={detail.GameEventId}，ItemId={detail.ItemId}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
