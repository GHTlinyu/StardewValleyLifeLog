using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// 挖矿事件详情表（ore_mined_event_details）的数据仓储。
/// </summary>
internal static class OreMinedEventDetailRepository
{
    /// <summary>插入一条挖矿事件详情记录。</summary>
    /// <param name="detail">要插入的挖矿事件详情。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>ore_mined_event_details.id</c>；失败返回 0。</returns>
    public static int Insert(OreMinedEventDetail detail, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO ore_mined_event_details (
                    game_event_id, stone_id, stone_type, pickaxe_level
                ) VALUES (
                    $gameEventId, $stoneId, $stoneType, $pickaxeLevel
                );";
                command.Parameters.AddWithValue("$gameEventId", detail.GameEventId);
                command.Parameters.AddWithValue("$stoneId", detail.StoneId);
                command.Parameters.AddWithValue("$stoneType", detail.StoneType);
                command.Parameters.AddWithValue("$pickaxeLevel", detail.PickaxeLevel);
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
                $"OreMinedEventDetailRepository：写入 ore_mined_event_details 失败（GameEventId={detail.GameEventId}，StoneId={detail.StoneId}，StoneType={detail.StoneType}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
