using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;

namespace StardewValleyLifeLog.Data.Repositories;

/// <summary>
/// 物品购买事件详情表（item_purchased_event_details）的数据仓储。
/// </summary>
internal static class ItemPurchasedEventDetailRepository
{
    /// <summary>插入一条物品购买事件详情记录。</summary>
    /// <param name="detail">要插入的物品购买事件详情。</param>
    /// <param name="monitor">用于输出错误日志。</param>
    /// <returns>插入成功返回新的 <c>item_purchased_event_details.id</c>；失败返回 0。</returns>
    public static int Insert(ItemPurchasedEventDetail detail, IMonitor monitor)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText = @"INSERT INTO item_purchased_event_details (
                    game_event_id, item_id, item_name, quantity, quality,
                    unit_price, total_price, shop_id, shop_name
                ) VALUES (
                    $gameEventId, $itemId, $itemName, $quantity, $quality,
                    $unitPrice, $totalPrice, $shopId, $shopName
                );";
                command.Parameters.AddWithValue("$gameEventId", detail.GameEventId);
                command.Parameters.AddWithValue("$itemId", detail.ItemId);
                command.Parameters.AddWithValue("$itemName", detail.ItemName);
                command.Parameters.AddWithValue("$quantity", detail.Quantity);
                command.Parameters.AddWithValue("$quality", detail.Quality);
                command.Parameters.AddWithValue("$unitPrice", detail.UnitPrice);
                command.Parameters.AddWithValue("$totalPrice", detail.TotalPrice);
                command.Parameters.AddWithValue("$shopId", detail.ShopId);
                command.Parameters.AddWithValue("$shopName", detail.ShopName);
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
                $"ItemPurchasedEventDetailRepository：写入 item_purchased_event_details 失败（GameEventId={detail.GameEventId}，ItemId={detail.ItemId}，ShopId={detail.ShopId}）：{ex}",
                LogLevel.Error
            );
            return 0;
        }
    }
}
