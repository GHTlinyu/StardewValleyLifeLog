using StardewValleyLifeLog.Memory.Models;

namespace StardewValleyLifeLog.Memory.Rules;

/// <summary>
/// 当日收获统计：汇总直接获得物品、出售金币、其他金币收入与购买支出。
/// </summary>
internal static class DailyMemoryGainExtractor
{
    public static DailyGains Extract(IEnumerable<DailyMemoryEvent> events)
    {
        DailyGains gains = new();
        Dictionary<string, int> itemTotals = new(StringComparer.Ordinal);
        List<string> itemOrder = new();

        foreach (DailyMemoryEvent ev in events)
        {
            switch (ev.EventType)
            {
                case "crop_harvest":
                case "forage_collected":
                case "animal_produce_collected":
                case "artisan_goods_harvest":
                case "item_crafted":
                case "item_cooked":
                    AddItem(itemTotals, itemOrder, ev.ItemName, ev.Quantity);
                    break;
                case "fish_caught":
                    if (ev.Category == "success")
                    {
                        AddItem(itemTotals, itemOrder, ev.ItemName, ev.Quantity);
                        foreach (DailyMemoryItemStack treasure in ev.Treasures)
                        {
                            AddItem(itemTotals, itemOrder, treasure.ItemName, treasure.Quantity);
                        }
                    }
                    break;
                case "hoe_digging":
                case "tree_chopped":
                case "ore_mined":
                case "monster_defeated":
                case "bomb_exploded":
                    foreach (DailyMemoryItemStack drop in ev.Drops)
                    {
                        AddItem(itemTotals, itemOrder, drop.ItemName, drop.Quantity);
                    }
                    break;
                case "trash_can_search":
                    AddItem(itemTotals, itemOrder, ev.ItemName, ev.Quantity);
                    break;
                case "quest_event":
                    if (ev.QuestStatus == "completed")
                    {
                        foreach (DailyMemoryReward reward in ev.Rewards)
                        {
                            if (reward.RewardType == "item")
                            {
                                AddItem(itemTotals, itemOrder, reward.RewardName, reward.Quantity);
                            }
                            else if (reward.RewardType == "money")
                            {
                                gains.OtherGoldIncome += reward.Quantity;
                            }
                        }
                    }
                    break;
                case "museum_donation_event":
                    foreach (DailyMemoryReward reward in ev.Rewards)
                    {
                        if (reward.RewardType == "item")
                        {
                            AddItem(itemTotals, itemOrder, reward.RewardName, reward.Quantity);
                        }
                    }
                    break;
                case "milestone_event":
                    foreach (DailyMemoryReward reward in ev.Rewards)
                    {
                        if (reward.RewardType == "item")
                        {
                            AddItem(itemTotals, itemOrder, reward.RewardName, reward.Quantity);
                        }
                    }
                    break;
                case "item_sold":
                    gains.SoldEvents++;
                    gains.SoldQuantity += ev.Quantity;
                    gains.SoldGold += ev.TotalPrice ?? 0;
                    break;
                case "item_purchased":
                    gains.PurchaseEvents++;
                    gains.PurchaseQuantity += ev.Quantity;
                    gains.Spending += ev.TotalPrice ?? 0;
                    break;
            }
        }

        foreach (string name in itemOrder)
        {
            gains.DirectItems.Add(new DailyGainItem(name, itemTotals[name]));
        }

        return gains;
    }

    private static void AddItem(
        Dictionary<string, int> totals,
        List<string> order,
        string? name,
        int quantity
    )
    {
        if (string.IsNullOrWhiteSpace(name) || quantity <= 0)
        {
            return;
        }

        string key = name;
        if (totals.TryGetValue(key, out int current))
        {
            totals[key] = current + quantity;
        }
        else
        {
            totals[key] = quantity;
            order.Add(key);
        }
    }
}
