using Microsoft.Data.Sqlite;
using StardewValleyLifeLog.Data;
using StardewValleyLifeLog.Memory.Models;
using StardewValleyLifeLog.Memory.Utils;

namespace StardewValleyLifeLog.Memory.Repositories;

/// <summary>
/// 季节回忆数据查询：按存档查询有记录的季节、单季事件及全存档各类首次事件。
/// </summary>
internal static class SeasonMemoryRepository
{
    /// <summary>查询存档有事件记录且可解析的季节列表（最近的季节在前）。</summary>
    public static List<SeasonKey> LoadSeasons(string saveId)
    {
        List<string> dates = DailyMemoryRepository.LoadDates(saveId);
        List<SeasonKey> seasons = new();
        HashSet<SeasonKey> seen = new();
        foreach (string gameDay in dates)
        {
            if (!StardewCalendar.TryParseGameDay(gameDay, out StardewGameDate date))
            {
                continue;
            }

            SeasonKey key = new(date.Year, date.Season);
            if (seen.Add(key))
            {
                seasons.Add(key);
            }
        }

        seasons.Sort((left, right) =>
        {
            int yearCompare = right.Year.CompareTo(left.Year);
            return yearCompare != 0 ? yearCompare : ((int)right.Season).CompareTo((int)left.Season);
        });
        return seasons;
    }

    /// <summary>加载指定季节内全部有记录日期的事件及所需详情。</summary>
    public static List<DailyMemoryEvent> LoadSeasonEvents(string saveId, SeasonKey season)
    {
        List<string> dates = DailyMemoryRepository.LoadDates(saveId);
        List<(int Day, string GameDay)> seasonDays = new();
        foreach (string gameDay in dates)
        {
            if (
                StardewCalendar.TryParseGameDay(gameDay, out StardewGameDate date)
                && date.Year == season.Year
                && date.Season == season.Season
            )
            {
                seasonDays.Add((date.Day, gameDay));
            }
        }

        seasonDays.Sort((left, right) => left.Day.CompareTo(right.Day));
        List<DailyMemoryEvent> events = new();
        foreach ((int _, string gameDay) in seasonDays)
        {
            events.AddRange(DailyMemoryRepository.LoadDay(saveId, gameDay));
        }
        return events;
    }

    /// <summary>查询全存档各类首次事件（不受当前季节限制）。</summary>
    public static List<SeasonFirstEvent> LoadFirstEvents(string saveId)
    {
        try
        {
            return Database.Execute(connection => LoadFirstEventsCore(connection, saveId));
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

    private static List<SeasonFirstEvent> LoadFirstEventsCore(
        SqliteConnection connection,
        string saveId
    )
    {
        List<SeasonFirstEvent> events = new();

        AddFirstEvent(
            connection,
            saveId,
            events,
            SeasonFirstEventKind.CropHarvest,
            @"SELECT e.id, e.game_day, e.game_time, d.item_name
              FROM game_events e
              LEFT JOIN crop_harvest_event_details d ON d.game_event_id = e.id
              WHERE e.save_id = $saveId
                AND e.event_type = 'crop_harvest'
                AND e.category = 'crop'
              ORDER BY e.occurred_at ASC, e.id ASC
              LIMIT 1;"
        );

        AddFirstEvent(
            connection,
            saveId,
            events,
            SeasonFirstEventKind.Mining,
            @"SELECT e.id, e.game_day, e.game_time, NULL
              FROM game_events e
              WHERE e.save_id = $saveId
                AND e.event_type IN ('ore_mined', 'monster_defeated', 'bomb_exploded')
              ORDER BY e.occurred_at ASC, e.id ASC
              LIMIT 1;"
        );

        AddFirstEvent(
            connection,
            saveId,
            events,
            SeasonFirstEventKind.FishCaught,
            @"SELECT e.id, e.game_day, e.game_time, d.item_name
              FROM game_events e
              LEFT JOIN fish_caught_event_details d ON d.game_event_id = e.id
              WHERE e.save_id = $saveId
                AND e.event_type = 'fish_caught'
                AND e.category = 'success'
              ORDER BY e.occurred_at ASC, e.id ASC
              LIMIT 1;"
        );

        AddFirstEvent(
            connection,
            saveId,
            events,
            SeasonFirstEventKind.MuseumDonation,
            @"SELECT e.id, e.game_day, e.game_time, d.item_name
              FROM game_events e
              LEFT JOIN museum_donation_event_details d ON d.game_event_id = e.id
              WHERE e.save_id = $saveId
                AND e.event_type = 'museum_donation_event'
              ORDER BY e.occurred_at ASC, e.id ASC
              LIMIT 1;"
        );

        AddFirstEvent(
            connection,
            saveId,
            events,
            SeasonFirstEventKind.QuestCompleted,
            @"SELECT e.id, e.game_day, e.game_time, d.quest_name
              FROM game_events e
              JOIN quest_event_details d ON d.game_event_id = e.id
              WHERE e.save_id = $saveId
                AND e.event_type = 'quest_event'
                AND d.status = 'completed'
              ORDER BY e.occurred_at ASC, e.id ASC
              LIMIT 1;"
        );

        AddFirstHeartEvent(connection, saveId, events);

        return events;
    }

    private static void AddFirstEvent(
        SqliteConnection connection,
        string saveId,
        List<SeasonFirstEvent> events,
        SeasonFirstEventKind kind,
        string sql
    )
    {
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.AddWithValue("$saveId", saveId);
        using SqliteDataReader reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return;
        }

        events.Add(
            new SeasonFirstEvent
            {
                Kind = kind,
                EventId = reader.GetInt32(0),
                GameDay = GetNullableString(reader, 1) ?? string.Empty,
                GameTime = GetNullableString(reader, 2) ?? string.Empty,
                Name = GetNullableString(reader, 3),
            }
        );
    }

    private static void AddFirstHeartEvent(
        SqliteConnection connection,
        string saveId,
        List<SeasonFirstEvent> events
    )
    {
        int? eventId = null;
        string gameDay = string.Empty;
        string gameTime = string.Empty;
        using (SqliteCommand command = connection.CreateCommand())
        {
            command.CommandText =
                @"SELECT e.id, e.game_day, e.game_time
                  FROM game_events e
                  WHERE e.save_id = $saveId
                    AND e.event_type = 'npc_heart_event'
                    AND EXISTS (
                        SELECT 1
                        FROM npc_heart_event_details d
                        WHERE d.game_event_id = e.id
                          AND d.heart_level_event >= 1
                    )
                  ORDER BY e.occurred_at ASC, e.id ASC
                  LIMIT 1;";
            command.Parameters.AddWithValue("$saveId", saveId);
            using SqliteDataReader reader = command.ExecuteReader();
            if (reader.Read())
            {
                eventId = reader.GetInt32(0);
                gameDay = GetNullableString(reader, 1) ?? string.Empty;
                gameTime = GetNullableString(reader, 2) ?? string.Empty;
            }
        }

        if (eventId is null)
        {
            return;
        }

        SeasonFirstEvent firstEvent = new()
        {
            Kind = SeasonFirstEventKind.HeartEvent,
            EventId = eventId.Value,
            GameDay = gameDay,
            GameTime = gameTime,
        };
        using (SqliteCommand command = connection.CreateCommand())
        {
            command.CommandText =
                @"SELECT npc_id, npc_name, heart_points, heart_level_event
                  FROM npc_heart_event_details
                  WHERE game_event_id = $eventId AND heart_level_event >= 1
                  ORDER BY id ASC;";
            command.Parameters.AddWithValue("$eventId", eventId.Value);
            using SqliteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                firstEvent.HeartNpcs.Add(
                    new DailyMemoryHeartNpc
                    {
                        NpcId = GetNullableString(reader, 0) ?? string.Empty,
                        NpcName = GetNullableString(reader, 1) ?? string.Empty,
                        HeartPoints = reader.IsDBNull(2) ? 0 : reader.GetInt32(2),
                        HeartLevelEvent = reader.IsDBNull(3) ? 0 : reader.GetInt32(3),
                    }
                );
            }
        }

        if (firstEvent.HeartNpcs.Count > 0)
        {
            events.Add(firstEvent);
        }
    }

    private static string? GetNullableString(SqliteDataReader reader, int ordinal)
    {
        return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
    }
}
