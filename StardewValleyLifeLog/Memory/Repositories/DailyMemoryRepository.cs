using Microsoft.Data.Sqlite;
using StardewModdingAPI;
using StardewValleyLifeLog.Data;
using StardewValleyLifeLog.Memory.Models;
using StardewValleyLifeLog.Memory.Utils;

namespace StardewValleyLifeLog.Memory.Repositories;

/// <summary>
/// 每日记忆数据查询：按存档与游戏日期只读查询 life_log.db 的 game_events 及所需详情表 / 子表。
/// </summary>
internal static class DailyMemoryRepository
{
    /// <summary>判断指定存档是否存在任意日志记录；读取失败时记录错误并返回 <c>false</c>。</summary>
    public static bool HasAnyLogData(string saveId, IMonitor monitor)
    {
        if (string.IsNullOrWhiteSpace(saveId))
        {
            return false;
        }

        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText =
                    "SELECT EXISTS(SELECT 1 FROM game_events WHERE save_id = $saveId LIMIT 1);";
                command.Parameters.AddWithValue("$saveId", saveId);
                return Convert.ToInt32(command.ExecuteScalar()) != 0;
            });
        }
        catch (Exception ex)
        {
            monitor.Log(
                $"DailyMemoryRepository：检查存档日志是否存在失败（SaveId={saveId}）：{ex}",
                LogLevel.Error
            );
            return false;
        }
    }

    /// <summary>查询存档有记录的游戏日期列表（最近有事件的日期在前）。</summary>
    public static List<string> LoadDates(string saveId)
    {
        try
        {
            return Database.Execute(connection =>
            {
                using SqliteCommand command = connection.CreateCommand();
                command.CommandText =
                    @"SELECT game_day
                      FROM game_events
                      WHERE save_id = $saveId AND game_day IS NOT NULL AND game_day <> ''
                      GROUP BY game_day
                      ORDER BY MAX(occurred_at) DESC, MAX(id) DESC;";
                command.Parameters.AddWithValue("$saveId", saveId);
                List<string> dates = new();
                using SqliteDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    dates.Add(reader.GetString(0));
                }
                return dates;
            });
        }
        catch (InvalidOperationException ex)
        {
            throw new DailyMemoryException(DailyMemoryError.DatabaseUnavailable, ex);
        }
        catch (Exception ex)
        {
            throw new DailyMemoryException(DailyMemoryError.ReadFailed, ex);
        }
    }

    /// <summary>加载指定存档与游戏日期的全部事件及所需详情。</summary>
    public static List<DailyMemoryEvent> LoadDay(string saveId, string gameDay)
    {
        try
        {
            return Database.Execute(connection => LoadDayCore(connection, saveId, gameDay));
        }
        catch (InvalidOperationException ex)
        {
            throw new DailyMemoryException(DailyMemoryError.DatabaseUnavailable, ex);
        }
        catch (Exception ex)
        {
            throw new DailyMemoryException(DailyMemoryError.ReadFailed, ex);
        }
    }

    private static List<DailyMemoryEvent> LoadDayCore(
        SqliteConnection connection,
        string saveId,
        string gameDay
    )
    {
        List<DailyMemoryEvent> events = new();
        Dictionary<int, DailyMemoryEvent> eventById = new();
        HashSet<string> types = new(StringComparer.Ordinal);

        using (SqliteCommand command = connection.CreateCommand())
        {
            command.CommandText =
                @"SELECT id, event_type, category, game_day, game_time, location_name, weather, daily_luck
                  FROM game_events
                  WHERE save_id = $saveId AND game_day = $gameDay
                  ORDER BY id ASC;";
            command.Parameters.AddWithValue("$saveId", saveId);
            command.Parameters.AddWithValue("$gameDay", gameDay);
            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                DailyMemoryEvent ev = new()
                {
                    Id = reader.GetInt32(0),
                    EventType = reader.GetString(1),
                    Category = reader.GetString(2),
                    GameDay = reader.GetString(3),
                    GameTime = reader.GetString(4),
                    LocationName = GetNullableString(reader, 5),
                    Weather = GetNullableString(reader, 6),
                    DailyLuck = reader.IsDBNull(7) ? null : reader.GetDouble(7),
                };
                events.Add(ev);
                eventById[ev.Id] = ev;
                types.Add(ev.EventType);
            }
        }

        if (events.Count == 0)
        {
            return events;
        }

        if (types.Contains("npc_dialogue"))
        {
            LoadNpcDialogue(connection, saveId, gameDay, eventById);
        }
        if (types.Contains("npc_gift"))
        {
            LoadNpcGift(connection, saveId, gameDay, eventById);
        }
        if (types.Contains("npc_heart_event"))
        {
            LoadHeartEventDetails(connection, saveId, gameDay, eventById);
        }
        if (types.Contains("phone_call"))
        {
            LoadPhoneCallDetails(connection, saveId, gameDay, eventById);
        }
        if (types.Contains("npc_friendship_changed"))
        {
            LoadFriendshipDetails(connection, saveId, gameDay, eventById);
        }
        if (types.Contains("item_purchased"))
        {
            LoadPurchasedDetails(connection, saveId, gameDay, eventById);
        }
        if (types.Contains("item_sold"))
        {
            LoadSoldDetails(connection, saveId, gameDay, eventById);
        }
        if (types.Contains("crop_harvest"))
        {
            LoadItemDetailTable(connection, "crop_harvest_event_details", saveId, gameDay, eventById);
        }
        if (types.Contains("forage_collected"))
        {
            LoadItemDetailTable(
                connection,
                "forage_collected_event_details",
                saveId,
                gameDay,
                eventById
            );
        }
        if (types.Contains("animal_produce_collected"))
        {
            LoadItemDetailTable(
                connection,
                "animal_produce_collected_event_details",
                saveId,
                gameDay,
                eventById
            );
        }
        if (types.Contains("artisan_goods_harvest"))
        {
            LoadItemDetailTable(
                connection,
                "artisan_goods_harvest_event_details",
                saveId,
                gameDay,
                eventById
            );
        }
        if (types.Contains("fish_caught"))
        {
            LoadFishCaught(connection, saveId, gameDay, eventById);
        }
        if (types.Contains("hoe_digging"))
        {
            LoadDrops(connection, "hoe_digging_event_drops", saveId, gameDay, eventById);
        }
        if (types.Contains("tree_chopped"))
        {
            LoadTreeChopped(connection, saveId, gameDay, eventById);
        }
        if (types.Contains("ore_mined"))
        {
            LoadDrops(connection, "ore_mined_event_drops", saveId, gameDay, eventById);
        }
        if (types.Contains("monster_defeated"))
        {
            LoadMonsterDefeated(connection, saveId, gameDay, eventById);
        }
        if (types.Contains("bomb_exploded"))
        {
            LoadDrops(
                connection,
                "bomb_explosion_event_drops",
                saveId,
                gameDay,
                eventById,
                hasQuality: false
            );
        }
        if (types.Contains("trash_can_search"))
        {
            LoadTrashCanDetails(connection, saveId, gameDay, eventById);
        }
        if (types.Contains("item_crafted"))
        {
            LoadCraftedOrCooked(connection, "item_crafted_event_details", saveId, gameDay, eventById);
        }
        if (types.Contains("item_cooked"))
        {
            LoadCraftedOrCooked(connection, "item_cooked_event_details", saveId, gameDay, eventById);
        }
        if (types.Contains("quest_event"))
        {
            LoadQuestDetails(connection, saveId, gameDay, eventById);
        }
        if (types.Contains("museum_donation_event"))
        {
            LoadMuseumDetails(connection, saveId, gameDay, eventById);
        }
        if (types.Contains("milestone_event"))
        {
            LoadMilestoneDetails(connection, saveId, gameDay, eventById);
        }
        if (types.Contains("skill_level_up"))
        {
            LoadSkillDetails(connection, saveId, gameDay, eventById);
        }
        if (types.Contains("player_fainted"))
        {
            LoadFaintedDetails(connection, saveId, gameDay, eventById);
        }
        if (types.Contains("tv_watched"))
        {
            LoadTvDetails(connection, saveId, gameDay, eventById);
        }
        if (types.Contains("home_decoration"))
        {
            LoadHomeDecorationDetails(connection, saveId, gameDay, eventById);
        }
        if (types.Contains("player_outfit_changed"))
        {
            LoadOutfitDetails(connection, saveId, gameDay, eventById);
        }

        return events;
    }

    private static void LoadNpcDialogue(
        SqliteConnection connection,
        string saveId,
        string gameDay,
        Dictionary<int, DailyMemoryEvent> eventById
    )
    {
        LoadRows(
            connection,
            @"SELECT d.game_event_id, d.npc_name, d.npc_display_name
              FROM npc_dialogue_event_details d
              JOIN game_events e ON e.id = d.game_event_id
              WHERE e.save_id = $saveId AND e.game_day = $gameDay;",
            saveId,
            gameDay,
            reader =>
            {
                if (eventById.TryGetValue(reader.GetInt32(0), out DailyMemoryEvent? ev))
                {
                    ev.NpcId = GetNullableString(reader, 1);
                    ev.NpcName = GetNullableString(reader, 1);
                    ev.NpcDisplayName = GetNullableString(reader, 2);
                }
            }
        );
    }

    private static void LoadNpcGift(
        SqliteConnection connection,
        string saveId,
        string gameDay,
        Dictionary<int, DailyMemoryEvent> eventById
    )
    {
        LoadRows(
            connection,
            @"SELECT d.game_event_id, d.npc_id, d.npc_name, d.item_id, d.item_name, d.quality, d.reaction
              FROM npc_gift_event_details d
              JOIN game_events e ON e.id = d.game_event_id
              WHERE e.save_id = $saveId AND e.game_day = $gameDay;",
            saveId,
            gameDay,
            reader =>
            {
                if (eventById.TryGetValue(reader.GetInt32(0), out DailyMemoryEvent? ev))
                {
                    ev.NpcId = GetNullableString(reader, 1);
                    ev.NpcName = GetNullableString(reader, 2);
                    ev.ItemId = GetNullableString(reader, 3);
                    ev.ItemName = GetNullableString(reader, 4);
                    ev.Quality = reader.IsDBNull(5) ? 0 : reader.GetInt32(5);
                    ev.Reaction = GetNullableString(reader, 6);
                }
            }
        );
    }

    private static void LoadHeartEventDetails(
        SqliteConnection connection,
        string saveId,
        string gameDay,
        Dictionary<int, DailyMemoryEvent> eventById
    )
    {
        LoadRows(
            connection,
            @"SELECT d.game_event_id, d.npc_id, d.npc_name, d.heart_points, d.heart_level_event
              FROM npc_heart_event_details d
              JOIN game_events e ON e.id = d.game_event_id
              WHERE e.save_id = $saveId AND e.game_day = $gameDay
              ORDER BY d.id ASC;",
            saveId,
            gameDay,
            reader =>
            {
                if (eventById.TryGetValue(reader.GetInt32(0), out DailyMemoryEvent? ev))
                {
                    ev.HeartNpcs.Add(
                        new DailyMemoryHeartNpc
                        {
                            NpcId = GetNullableString(reader, 1) ?? string.Empty,
                            NpcName = GetNullableString(reader, 2) ?? string.Empty,
                            HeartPoints = GetNullableInt(reader, 3) ?? 0,
                            HeartLevelEvent = GetNullableInt(reader, 4) ?? 0,
                        }
                    );
                }
            }
        );
    }

    private static void LoadPhoneCallDetails(
        SqliteConnection connection,
        string saveId,
        string gameDay,
        Dictionary<int, DailyMemoryEvent> eventById
    )
    {
        LoadRows(
            connection,
            @"SELECT d.game_event_id, d.npc_id, d.npc_name, d.action_id, d.action_name
              FROM phone_call_event_details d
              JOIN game_events e ON e.id = d.game_event_id
              WHERE e.save_id = $saveId AND e.game_day = $gameDay;",
            saveId,
            gameDay,
            reader =>
            {
                if (eventById.TryGetValue(reader.GetInt32(0), out DailyMemoryEvent? ev))
                {
                    ev.NpcId = GetNullableString(reader, 1);
                    ev.NpcName = GetNullableString(reader, 2);
                    ev.PhoneActionId = GetNullableString(reader, 3);
                    ev.PhoneActionName = GetNullableString(reader, 4);
                }
            }
        );
    }

    private static void LoadFriendshipDetails(
        SqliteConnection connection,
        string saveId,
        string gameDay,
        Dictionary<int, DailyMemoryEvent> eventById
    )
    {
        LoadRows(
            connection,
            @"SELECT d.game_event_id, d.npc_id, d.npc_name, d.friendship_before,
                     d.friendship_after, d.friendship_change, d.change_reason
              FROM npc_friendship_changed_event_details d
              JOIN game_events e ON e.id = d.game_event_id
              WHERE e.save_id = $saveId AND e.game_day = $gameDay;",
            saveId,
            gameDay,
            reader =>
            {
                if (eventById.TryGetValue(reader.GetInt32(0), out DailyMemoryEvent? ev))
                {
                    ev.NpcId = GetNullableString(reader, 1);
                    ev.NpcName = GetNullableString(reader, 2);
                    ev.FriendshipBefore = GetNullableInt(reader, 3);
                    ev.FriendshipAfter = GetNullableInt(reader, 4);
                    ev.FriendshipChange = GetNullableInt(reader, 5);
                    ev.ChangeReason = GetNullableString(reader, 6);
                }
            }
        );
    }

    private static void LoadPurchasedDetails(
        SqliteConnection connection,
        string saveId,
        string gameDay,
        Dictionary<int, DailyMemoryEvent> eventById
    )
    {
        LoadRows(
            connection,
            @"SELECT d.game_event_id, d.item_id, d.item_name, d.quantity, d.quality,
                     d.unit_price, d.total_price, d.shop_id, d.shop_name
              FROM item_purchased_event_details d
              JOIN game_events e ON e.id = d.game_event_id
              WHERE e.save_id = $saveId AND e.game_day = $gameDay;",
            saveId,
            gameDay,
            reader =>
            {
                if (eventById.TryGetValue(reader.GetInt32(0), out DailyMemoryEvent? ev))
                {
                    ev.ItemId = GetNullableString(reader, 1);
                    ev.ItemName = GetNullableString(reader, 2);
                    ev.Quantity = GetNullableInt(reader, 3) ?? 0;
                    ev.Quality = GetNullableInt(reader, 4) ?? 0;
                    ev.UnitPrice = GetNullableLong(reader, 5);
                    ev.TotalPrice = GetNullableLong(reader, 6);
                    ev.ShopId = GetNullableString(reader, 7);
                    ev.ShopName = GetNullableString(reader, 8);
                }
            }
        );
    }

    private static void LoadSoldDetails(
        SqliteConnection connection,
        string saveId,
        string gameDay,
        Dictionary<int, DailyMemoryEvent> eventById
    )
    {
        LoadRows(
            connection,
            @"SELECT d.game_event_id, d.item_id, d.item_name, d.quantity, d.quality,
                     d.unit_price, d.total_price, d.channel, d.shop_id, d.shop_name
              FROM item_sold_event_details d
              JOIN game_events e ON e.id = d.game_event_id
              WHERE e.save_id = $saveId AND e.game_day = $gameDay;",
            saveId,
            gameDay,
            reader =>
            {
                if (eventById.TryGetValue(reader.GetInt32(0), out DailyMemoryEvent? ev))
                {
                    ev.ItemId = GetNullableString(reader, 1);
                    ev.ItemName = GetNullableString(reader, 2);
                    ev.Quantity = GetNullableInt(reader, 3) ?? 0;
                    ev.Quality = GetNullableInt(reader, 4) ?? 0;
                    ev.UnitPrice = GetNullableLong(reader, 5);
                    ev.TotalPrice = GetNullableLong(reader, 6);
                    ev.Channel = GetNullableString(reader, 7);
                    ev.ShopId = GetNullableString(reader, 8);
                    ev.ShopName = GetNullableString(reader, 9);
                }
            }
        );
    }

    private static void LoadItemDetailTable(
        SqliteConnection connection,
        string table,
        string saveId,
        string gameDay,
        Dictionary<int, DailyMemoryEvent> eventById
    )
    {
        LoadRows(
            connection,
            $@"SELECT d.game_event_id, d.item_id, d.item_name, d.quantity, d.quality
                FROM {table} d
                JOIN game_events e ON e.id = d.game_event_id
                WHERE e.save_id = $saveId AND e.game_day = $gameDay;",
            saveId,
            gameDay,
            reader =>
            {
                if (eventById.TryGetValue(reader.GetInt32(0), out DailyMemoryEvent? ev))
                {
                    ev.ItemId = GetNullableString(reader, 1);
                    ev.ItemName = GetNullableString(reader, 2);
                    ev.Quantity = GetNullableInt(reader, 3) ?? 0;
                    ev.Quality = GetNullableInt(reader, 4) ?? 0;
                }
            }
        );
    }

    private static void LoadFishCaught(
        SqliteConnection connection,
        string saveId,
        string gameDay,
        Dictionary<int, DailyMemoryEvent> eventById
    )
    {
        LoadRows(
            connection,
            @"SELECT d.game_event_id, d.item_id, d.item_name, d.quantity, d.quality, d.is_perfect
              FROM fish_caught_event_details d
              JOIN game_events e ON e.id = d.game_event_id
              WHERE e.save_id = $saveId AND e.game_day = $gameDay;",
            saveId,
            gameDay,
            reader =>
            {
                if (eventById.TryGetValue(reader.GetInt32(0), out DailyMemoryEvent? ev))
                {
                    ev.ItemId = GetNullableString(reader, 1);
                    ev.ItemName = GetNullableString(reader, 2);
                    ev.Quantity = GetNullableInt(reader, 3) ?? 0;
                    ev.Quality = GetNullableInt(reader, 4) ?? 0;
                    ev.IsPerfect = (GetNullableInt(reader, 5) ?? 0) != 0;
                }
            }
        );
        LoadStacks(
            connection,
            "fish_caught_event_treasures",
            saveId,
            gameDay,
            eventById,
            (ev, stack) => ev.Treasures.Add(stack)
        );
    }

    private static void LoadTreeChopped(
        SqliteConnection connection,
        string saveId,
        string gameDay,
        Dictionary<int, DailyMemoryEvent> eventById
    )
    {
        LoadRows(
            connection,
            @"SELECT d.game_event_id, d.tree_type
              FROM tree_chopped_event_details d
              JOIN game_events e ON e.id = d.game_event_id
              WHERE e.save_id = $saveId AND e.game_day = $gameDay;",
            saveId,
            gameDay,
            reader =>
            {
                if (eventById.TryGetValue(reader.GetInt32(0), out DailyMemoryEvent? ev))
                {
                    ev.TreeType = GetNullableString(reader, 1);
                }
            }
        );
        LoadDrops(connection, "tree_chopped_event_drops", saveId, gameDay, eventById);
    }

    private static void LoadMonsterDefeated(
        SqliteConnection connection,
        string saveId,
        string gameDay,
        Dictionary<int, DailyMemoryEvent> eventById
    )
    {
        LoadRows(
            connection,
            @"SELECT d.game_event_id, d.monster_id, d.monster_name, d.floor_level
              FROM monster_defeated_event_details d
              JOIN game_events e ON e.id = d.game_event_id
              WHERE e.save_id = $saveId AND e.game_day = $gameDay;",
            saveId,
            gameDay,
            reader =>
            {
                if (eventById.TryGetValue(reader.GetInt32(0), out DailyMemoryEvent? ev))
                {
                    ev.MonsterId = GetNullableString(reader, 1);
                    ev.MonsterName = GetNullableString(reader, 2);
                    ev.FloorLevel = GetNullableInt(reader, 3);
                }
            }
        );
        LoadDrops(connection, "monster_defeated_event_drops", saveId, gameDay, eventById);
    }

    private static void LoadTrashCanDetails(
        SqliteConnection connection,
        string saveId,
        string gameDay,
        Dictionary<int, DailyMemoryEvent> eventById
    )
    {
        LoadRows(
            connection,
            @"SELECT d.game_event_id, d.item_id, d.item_name, d.quantity, d.quality
              FROM trash_can_search_event_details d
              JOIN game_events e ON e.id = d.game_event_id
              WHERE e.save_id = $saveId AND e.game_day = $gameDay;",
            saveId,
            gameDay,
            reader =>
            {
                if (eventById.TryGetValue(reader.GetInt32(0), out DailyMemoryEvent? ev))
                {
                    ev.ItemId = GetNullableString(reader, 1);
                    ev.ItemName = GetNullableString(reader, 2);
                    ev.Quantity = GetNullableInt(reader, 3) ?? 0;
                    ev.Quality = GetNullableInt(reader, 4) ?? 0;
                }
            }
        );
    }

    private static void LoadCraftedOrCooked(
        SqliteConnection connection,
        string table,
        string saveId,
        string gameDay,
        Dictionary<int, DailyMemoryEvent> eventById
    )
    {
        LoadRows(
            connection,
            $@"SELECT d.game_event_id, d.item_id, d.item_name, d.quantity
                FROM {table} d
                JOIN game_events e ON e.id = d.game_event_id
                WHERE e.save_id = $saveId AND e.game_day = $gameDay;",
            saveId,
            gameDay,
            reader =>
            {
                if (eventById.TryGetValue(reader.GetInt32(0), out DailyMemoryEvent? ev))
                {
                    ev.ItemId = GetNullableString(reader, 1);
                    ev.ItemName = GetNullableString(reader, 2);
                    ev.Quantity = GetNullableInt(reader, 3) ?? 0;
                }
            }
        );
    }

    private static void LoadQuestDetails(
        SqliteConnection connection,
        string saveId,
        string gameDay,
        Dictionary<int, DailyMemoryEvent> eventById
    )
    {
        LoadRows(
            connection,
            @"SELECT d.game_event_id, d.quest_id, d.quest_name, d.status
              FROM quest_event_details d
              JOIN game_events e ON e.id = d.game_event_id
              WHERE e.save_id = $saveId AND e.game_day = $gameDay;",
            saveId,
            gameDay,
            reader =>
            {
                if (eventById.TryGetValue(reader.GetInt32(0), out DailyMemoryEvent? ev))
                {
                    ev.QuestId = GetNullableString(reader, 1);
                    ev.QuestName = GetNullableString(reader, 2);
                    ev.QuestStatus = GetNullableString(reader, 3);
                }
            }
        );
        LoadRows(
            connection,
            @"SELECT d.game_event_id, d.reward_type, d.reward_id, d.reward_name, d.quantity
              FROM quest_event_rewards d
              JOIN game_events e ON e.id = d.game_event_id
              WHERE e.save_id = $saveId AND e.game_day = $gameDay
              ORDER BY d.id ASC;",
            saveId,
            gameDay,
            reader =>
            {
                if (eventById.TryGetValue(reader.GetInt32(0), out DailyMemoryEvent? ev))
                {
                    ev.Rewards.Add(
                        new DailyMemoryReward
                        {
                            RewardType = GetNullableString(reader, 1) ?? string.Empty,
                            RewardId = GetNullableString(reader, 2),
                            RewardName = GetNullableString(reader, 3),
                            Quantity = GetNullableInt(reader, 4) ?? 0,
                        }
                    );
                }
            }
        );
    }

    private static void LoadMuseumDetails(
        SqliteConnection connection,
        string saveId,
        string gameDay,
        Dictionary<int, DailyMemoryEvent> eventById
    )
    {
        LoadRows(
            connection,
            @"SELECT d.game_event_id, d.item_id, d.item_name
              FROM museum_donation_event_details d
              JOIN game_events e ON e.id = d.game_event_id
              WHERE e.save_id = $saveId AND e.game_day = $gameDay;",
            saveId,
            gameDay,
            reader =>
            {
                if (eventById.TryGetValue(reader.GetInt32(0), out DailyMemoryEvent? ev))
                {
                    ev.ItemId = GetNullableString(reader, 1);
                    ev.ItemName = GetNullableString(reader, 2);
                    ev.Quantity = 1;
                }
            }
        );
        LoadRows(
            connection,
            @"SELECT d.game_event_id, d.reward_id, d.reward_item_id, d.reward_item_name, d.quantity
              FROM museum_donation_event_reward d
              JOIN game_events e ON e.id = d.game_event_id
              WHERE e.save_id = $saveId AND e.game_day = $gameDay
              ORDER BY d.id ASC;",
            saveId,
            gameDay,
            reader =>
            {
                if (eventById.TryGetValue(reader.GetInt32(0), out DailyMemoryEvent? ev))
                {
                    string? rewardItemId = GetNullableString(reader, 2);
                    string? rewardItemName = GetNullableString(reader, 3);
                    ev.Rewards.Add(
                        new DailyMemoryReward
                        {
                            RewardType =
                                string.IsNullOrWhiteSpace(rewardItemName)
                                && string.IsNullOrWhiteSpace(rewardItemId)
                                    ? "other"
                                    : "item",
                            RewardId = GetNullableString(reader, 1) ?? rewardItemId,
                            RewardName = rewardItemName,
                            Quantity = GetNullableInt(reader, 4) ?? 0,
                        }
                    );
                }
            }
        );
    }

    private static void LoadMilestoneDetails(
        SqliteConnection connection,
        string saveId,
        string gameDay,
        Dictionary<int, DailyMemoryEvent> eventById
    )
    {
        LoadRows(
            connection,
            @"SELECT d.game_event_id, d.bundle_name, d.area_name, d.project_id, d.project_name
              FROM milestone_event_details d
              JOIN game_events e ON e.id = d.game_event_id
              WHERE e.save_id = $saveId AND e.game_day = $gameDay;",
            saveId,
            gameDay,
            reader =>
            {
                if (eventById.TryGetValue(reader.GetInt32(0), out DailyMemoryEvent? ev))
                {
                    ev.BundleName = GetNullableString(reader, 1);
                    ev.AreaName = GetNullableString(reader, 2);
                    ev.ProjectId = GetNullableString(reader, 3);
                    ev.ProjectName = GetNullableString(reader, 4);
                }
            }
        );
        LoadRows(
            connection,
            @"SELECT d.game_event_id, d.reward_type, d.reward_id, d.reward_name, d.quantity, d.quality
              FROM milestone_event_rewards d
              JOIN game_events e ON e.id = d.game_event_id
              WHERE e.save_id = $saveId AND e.game_day = $gameDay
              ORDER BY d.id ASC;",
            saveId,
            gameDay,
            reader =>
            {
                if (eventById.TryGetValue(reader.GetInt32(0), out DailyMemoryEvent? ev))
                {
                    ev.Rewards.Add(
                        new DailyMemoryReward
                        {
                            RewardType = GetNullableString(reader, 1) ?? string.Empty,
                            RewardId = GetNullableString(reader, 2),
                            RewardName = GetNullableString(reader, 3),
                            Quantity = GetNullableInt(reader, 4) ?? 0,
                            Quality = GetNullableInt(reader, 5) ?? 0,
                        }
                    );
                }
            }
        );
    }

    private static void LoadSkillDetails(
        SqliteConnection connection,
        string saveId,
        string gameDay,
        Dictionary<int, DailyMemoryEvent> eventById
    )
    {
        LoadRows(
            connection,
            @"SELECT d.game_event_id, d.skill_id, d.skill_name, d.level_before,
                     d.level_after, d.profession_id, d.profession_name
              FROM skill_level_up_event_details d
              JOIN game_events e ON e.id = d.game_event_id
              WHERE e.save_id = $saveId AND e.game_day = $gameDay;",
            saveId,
            gameDay,
            reader =>
            {
                if (eventById.TryGetValue(reader.GetInt32(0), out DailyMemoryEvent? ev))
                {
                    ev.SkillId = GetNullableString(reader, 1);
                    ev.SkillName = GetNullableString(reader, 2);
                    ev.LevelBefore = GetNullableInt(reader, 3);
                    ev.LevelAfter = GetNullableInt(reader, 4);
                    ev.ProfessionId = GetNullableInt(reader, 5);
                    ev.ProfessionName = GetNullableString(reader, 6);
                }
            }
        );
    }

    private static void LoadFaintedDetails(
        SqliteConnection connection,
        string saveId,
        string gameDay,
        Dictionary<int, DailyMemoryEvent> eventById
    )
    {
        LoadRows(
            connection,
            @"SELECT d.game_event_id, d.floor_level, d.monster_id, d.monster_name
              FROM player_fainted_event_details d
              JOIN game_events e ON e.id = d.game_event_id
              WHERE e.save_id = $saveId AND e.game_day = $gameDay;",
            saveId,
            gameDay,
            reader =>
            {
                if (eventById.TryGetValue(reader.GetInt32(0), out DailyMemoryEvent? ev))
                {
                    ev.FloorLevel = GetNullableInt(reader, 1);
                    ev.MonsterId = GetNullableString(reader, 2);
                    ev.MonsterName = GetNullableString(reader, 3);
                }
            }
        );
    }

    private static void LoadTvDetails(
        SqliteConnection connection,
        string saveId,
        string gameDay,
        Dictionary<int, DailyMemoryEvent> eventById
    )
    {
        LoadRows(
            connection,
            @"SELECT d.game_event_id, d.program_id, d.program_name
              FROM tv_watched_event_details d
              JOIN game_events e ON e.id = d.game_event_id
              WHERE e.save_id = $saveId AND e.game_day = $gameDay;",
            saveId,
            gameDay,
            reader =>
            {
                if (eventById.TryGetValue(reader.GetInt32(0), out DailyMemoryEvent? ev))
                {
                    ev.ProgramId = GetNullableString(reader, 1);
                    ev.ProgramName = GetNullableString(reader, 2);
                }
            }
        );
    }

    private static void LoadHomeDecorationDetails(
        SqliteConnection connection,
        string saveId,
        string gameDay,
        Dictionary<int, DailyMemoryEvent> eventById
    )
    {
        LoadRows(
            connection,
            @"SELECT d.game_event_id, d.item_id, d.item_name
              FROM home_decoration_event_details d
              JOIN game_events e ON e.id = d.game_event_id
              WHERE e.save_id = $saveId AND e.game_day = $gameDay;",
            saveId,
            gameDay,
            reader =>
            {
                if (eventById.TryGetValue(reader.GetInt32(0), out DailyMemoryEvent? ev))
                {
                    ev.ItemId = GetNullableString(reader, 1);
                    ev.ItemName = GetNullableString(reader, 2);
                    ev.Quantity = 1;
                }
            }
        );
    }

    private static void LoadOutfitDetails(
        SqliteConnection connection,
        string saveId,
        string gameDay,
        Dictionary<int, DailyMemoryEvent> eventById
    )
    {
        LoadRows(
            connection,
            @"SELECT d.game_event_id, d.item_id, d.item_name, d.previous_item_id, d.previous_item_name
              FROM player_outfit_changed_event_details d
              JOIN game_events e ON e.id = d.game_event_id
              WHERE e.save_id = $saveId AND e.game_day = $gameDay;",
            saveId,
            gameDay,
            reader =>
            {
                if (eventById.TryGetValue(reader.GetInt32(0), out DailyMemoryEvent? ev))
                {
                    ev.ItemId = GetNullableString(reader, 1);
                    ev.ItemName = GetNullableString(reader, 2);
                    ev.PreviousItemId = GetNullableString(reader, 3);
                    ev.PreviousItemName = GetNullableString(reader, 4);
                }
            }
        );
    }

    private static void LoadDrops(
        SqliteConnection connection,
        string table,
        string saveId,
        string gameDay,
        Dictionary<int, DailyMemoryEvent> eventById,
        bool hasQuality = true
    )
    {
        string qualityColumn = hasQuality ? ", d.quality" : string.Empty;
        LoadRows(
            connection,
            $@"SELECT d.game_event_id, d.item_id, d.item_name, d.quantity{qualityColumn}
                FROM {table} d
                JOIN game_events e ON e.id = d.game_event_id
                WHERE e.save_id = $saveId AND e.game_day = $gameDay
                ORDER BY d.id ASC;",
            saveId,
            gameDay,
            reader =>
            {
                if (eventById.TryGetValue(reader.GetInt32(0), out DailyMemoryEvent? ev))
                {
                    ev.Drops.Add(
                        new DailyMemoryItemStack
                        {
                            ItemId = GetNullableString(reader, 1) ?? string.Empty,
                            ItemName = GetNullableString(reader, 2) ?? string.Empty,
                            Quantity = GetNullableInt(reader, 3) ?? 0,
                            Quality = hasQuality ? GetNullableInt(reader, 4) ?? 0 : 0,
                        }
                    );
                }
            }
        );
    }

    private static void LoadStacks(
        SqliteConnection connection,
        string table,
        string saveId,
        string gameDay,
        Dictionary<int, DailyMemoryEvent> eventById,
        Action<DailyMemoryEvent, DailyMemoryItemStack> addStack
    )
    {
        LoadRows(
            connection,
            $@"SELECT d.game_event_id, d.item_id, d.item_name, d.quantity, d.quality
                FROM {table} d
                JOIN game_events e ON e.id = d.game_event_id
                WHERE e.save_id = $saveId AND e.game_day = $gameDay
                ORDER BY d.id ASC;",
            saveId,
            gameDay,
            reader =>
            {
                if (eventById.TryGetValue(reader.GetInt32(0), out DailyMemoryEvent? ev))
                {
                    addStack(
                        ev,
                        new DailyMemoryItemStack
                        {
                            ItemId = GetNullableString(reader, 1) ?? string.Empty,
                            ItemName = GetNullableString(reader, 2) ?? string.Empty,
                            Quantity = GetNullableInt(reader, 3) ?? 0,
                            Quality = GetNullableInt(reader, 4) ?? 0,
                        }
                    );
                }
            }
        );
    }

    private static void LoadRows(
        SqliteConnection connection,
        string sql,
        string saveId,
        string gameDay,
        Action<SqliteDataReader> readRow
    )
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.AddWithValue("$saveId", saveId);
        command.Parameters.AddWithValue("$gameDay", gameDay);
        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            readRow(reader);
        }
    }

    private static string? GetNullableString(SqliteDataReader reader, int ordinal)
    {
        return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
    }

    private static int? GetNullableInt(SqliteDataReader reader, int ordinal)
    {
        return reader.IsDBNull(ordinal) ? null : reader.GetInt32(ordinal);
    }

    private static long? GetNullableLong(SqliteDataReader reader, int ordinal)
    {
        return reader.IsDBNull(ordinal) ? null : reader.GetInt64(ordinal);
    }
}
