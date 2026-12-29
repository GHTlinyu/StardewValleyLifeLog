using StardewValleyLifeLog.Memory.Models;
using StardewValleyLifeLog.Memory.Utils;

namespace StardewValleyLifeLog.Memory.Rules;

/// <summary>
/// 季节回忆规则引擎入口：把单季事件与全存档首次事件转换为结构化的季节回忆报告。
/// </summary>
internal static class SeasonMemoryReportBuilder
{
    public static SeasonMemoryReport Build(
        SeasonKey season,
        IReadOnlyList<DailyMemoryEvent> rawEvents,
        IReadOnlyList<SeasonFirstEvent> firstEvents
    )
    {
        List<DailyMemoryEvent> events = rawEvents
            .OrderBy(GetDateKey)
            .ThenBy(ev => ev.Id)
            .ToList();
        SeasonMemoryReport report = new()
        {
            Year = season.Year,
            Season = season.Season,
            HasEvents = events.Count > 0,
            RecordedDays = CountRecordedDays(events),
        };
        report.Events.AddRange(events);

        SeasonMemoryMetrics metrics = SeasonMemoryMetrics.From(events);
        BuildDomains(report, events);
        BuildNpcReview(report, events, metrics);
        BuildHighlights(report, season, events, firstEvents);
        return report;
    }

    public static SeasonMemoryReport Empty()
    {
        return new SeasonMemoryReport();
    }

    private static void BuildDomains(
        SeasonMemoryReport report,
        IReadOnlyList<DailyMemoryEvent> events
    )
    {
        Dictionary<SeasonDomainKind, int> counts = new();
        foreach (DailyMemoryEvent ev in events)
        {
            SeasonDomainKind? kind = SeasonMemoryDomainRules.ClassifyActive(ev);
            if (kind is null)
            {
                continue;
            }

            counts[kind.Value] = counts.TryGetValue(kind.Value, out int current)
                ? current + 1
                : 1;
        }

        List<SeasonDomainCount> domains = counts
            .Select(pair => new SeasonDomainCount(pair.Key, pair.Value))
            .OrderByDescending(item => item.Count)
            .ThenBy(item => item.Kind)
            .ToList();
        report.Domains.AddRange(domains);
        if (domains.Count == 0)
        {
            return;
        }

        report.PrimaryDomain = domains[0].Kind;
        int primaryCount = domains[0].Count;
        foreach (SeasonDomainCount domain in domains.Skip(1))
        {
            if (domain.Count >= 2 && domain.Count * 100 >= primaryCount * 60)
            {
                report.SecondaryDomains.Add(domain.Kind);
            }
        }

        foreach (SeasonDomainCount domain in domains.Take(3))
        {
            report.TopDomains.Add(domain.Kind);
        }
    }

    private static void BuildNpcReview(
        SeasonMemoryReport report,
        IReadOnlyList<DailyMemoryEvent> events,
        SeasonMemoryMetrics metrics
    )
    {
        HashSet<string> interactedNpcs = new(StringComparer.Ordinal);
        Dictionary<string, (string? NpcId, string? NpcName, int NetChange)> changes = new(
            StringComparer.Ordinal
        );
        foreach (DailyMemoryEvent ev in events)
        {
            if (ev.EventType is "npc_dialogue" or "npc_gift")
            {
                string? npcName = ev.DisplayNpcName;
                if (!string.IsNullOrWhiteSpace(npcName))
                {
                    interactedNpcs.Add(npcName.Trim());
                }
            }

            if (ev.EventType == "npc_friendship_changed" && ev.FriendshipChange is int change)
            {
                string key = !string.IsNullOrWhiteSpace(ev.NpcId)
                    ? ev.NpcId
                    : (ev.DisplayNpcName ?? string.Empty);
                if (string.IsNullOrWhiteSpace(key))
                {
                    continue;
                }

                if (changes.TryGetValue(key, out var current))
                {
                    changes[key] = (
                        current.NpcId ?? ev.NpcId,
                        !string.IsNullOrWhiteSpace(ev.DisplayNpcName)
                            ? ev.DisplayNpcName
                            : current.NpcName,
                        current.NetChange + change
                    );
                }
                else
                {
                    changes[key] = (ev.NpcId, ev.DisplayNpcName, change);
                }
            }
        }

        report.NpcReview.InteractedNpcCount = interactedNpcs.Count;
        report.NpcReview.GiftCount = metrics.NpcGift;
        foreach (
            var entry in changes
                .Where(pair => pair.Value.NetChange > 0)
                .OrderByDescending(pair => pair.Value.NetChange)
                .ThenBy(pair => pair.Value.NpcName, StringComparer.Ordinal)
                .Take(3)
        )
        {
            report.NpcReview.TopGains.Add(
                new SeasonNpcChange
                {
                    NpcId = entry.Value.NpcId,
                    NpcName = entry.Value.NpcName ?? entry.Value.NpcId,
                    NetChange = entry.Value.NetChange,
                }
            );
        }

        foreach (
            var entry in changes
                .Where(pair => pair.Value.NetChange < 0)
                .OrderBy(pair => pair.Value.NetChange)
                .ThenBy(pair => pair.Value.NpcName, StringComparer.Ordinal)
                .Take(3)
        )
        {
            report.NpcReview.TopLosses.Add(
                new SeasonNpcChange
                {
                    NpcId = entry.Value.NpcId,
                    NpcName = entry.Value.NpcName ?? entry.Value.NpcId,
                    NetChange = entry.Value.NetChange,
                }
            );
        }
    }

    private static void BuildHighlights(
        SeasonMemoryReport report,
        SeasonKey season,
        IReadOnlyList<DailyMemoryEvent> events,
        IReadOnlyList<SeasonFirstEvent> firstEvents
    )
    {
        HashSet<int> firstEventIds = new();
        foreach (SeasonFirstEvent firstEvent in firstEvents)
        {
            if (
                !StardewCalendar.TryParseGameDay(firstEvent.GameDay, out StardewGameDate date)
                || date.Year != season.Year
                || date.Season != season.Season
            )
            {
                continue;
            }

            SeasonHighlightKind? kind = firstEvent.Kind switch
            {
                SeasonFirstEventKind.CropHarvest => SeasonHighlightKind.FirstCropHarvest,
                SeasonFirstEventKind.Mining => SeasonHighlightKind.FirstMining,
                SeasonFirstEventKind.FishCaught => SeasonHighlightKind.FirstFishCaught,
                SeasonFirstEventKind.MuseumDonation => SeasonHighlightKind.FirstMuseumDonation,
                SeasonFirstEventKind.QuestCompleted => SeasonHighlightKind.FirstQuestCompleted,
                SeasonFirstEventKind.HeartEvent => SeasonHighlightKind.FirstHeartEvent,
                _ => null,
            };
            if (kind is null)
            {
                continue;
            }

            report.Highlights.Add(
                new SeasonHighlight
                {
                    Kind = kind.Value,
                    EventId = firstEvent.EventId,
                    Day = date.Day,
                    GameDay = firstEvent.GameDay,
                    GameTime = firstEvent.GameTime,
                    Name = firstEvent.Name,
                    HeartNpcs = firstEvent.HeartNpcs.ToList(),
                }
            );
            firstEventIds.Add(firstEvent.EventId);
        }

        foreach (DailyMemoryEvent ev in events)
        {
            SeasonHighlight? highlight = CreateEventHighlight(ev);
            if (highlight is null || firstEventIds.Contains(ev.Id))
            {
                continue;
            }

            report.Highlights.Add(highlight);
        }

        List<SeasonHighlight> ordered = report.Highlights
            .OrderBy(highlight => highlight.Day)
            .ThenBy(highlight => highlight.EventId)
            .ThenBy(highlight => (int)highlight.Kind)
            .ToList();
        report.Highlights.Clear();
        report.Highlights.AddRange(ordered);
    }

    private static SeasonHighlight? CreateEventHighlight(DailyMemoryEvent ev)
    {
        int day = StardewCalendar.TryParseGameDay(ev.GameDay, out StardewGameDate date)
            ? date.Day
            : 0;
        switch (ev.EventType)
        {
            case "skill_level_up":
                return new SeasonHighlight
                {
                    Kind = SeasonHighlightKind.SkillLevelUp,
                    EventId = ev.Id,
                    Day = day,
                    GameDay = ev.GameDay,
                    GameTime = ev.GameTime,
                    SkillId = ev.SkillId,
                    SkillName = ev.SkillName,
                    Level = ev.LevelAfter,
                    ProfessionName = ev.ProfessionName,
                    HasProfession = !string.IsNullOrWhiteSpace(ev.ProfessionName),
                };
            case "milestone_event":
                return new SeasonHighlight
                {
                    Kind = SeasonHighlightKind.Milestone,
                    EventId = ev.Id,
                    Day = day,
                    GameDay = ev.GameDay,
                    GameTime = ev.GameTime,
                    Name = ResolveMilestoneName(ev),
                    ProjectId = ev.ProjectId,
                    EventCategory = ev.Category,
                };
            case "quest_event":
                if (ev.QuestStatus != "completed")
                {
                    return null;
                }

                bool isSpecialOrder =
                    ev.Category == "special_order"
                    || (ev.QuestId?.StartsWith("special_order_", StringComparison.Ordinal)
                        ?? false);
                if (!isSpecialOrder)
                {
                    return null;
                }

                return new SeasonHighlight
                {
                    Kind = SeasonHighlightKind.SpecialOrderCompleted,
                    EventId = ev.Id,
                    Day = day,
                    GameDay = ev.GameDay,
                    GameTime = ev.GameTime,
                    Name = ev.QuestName,
                };
            case "npc_heart_event":
                List<DailyMemoryHeartNpc> heartNpcs = ev
                    .HeartNpcs.Where(npc => npc.HeartLevelEvent >= 1)
                    .ToList();
                if (heartNpcs.Count == 0)
                {
                    return null;
                }

                return new SeasonHighlight
                {
                    Kind = SeasonHighlightKind.HeartEvent,
                    EventId = ev.Id,
                    Day = day,
                    GameDay = ev.GameDay,
                    GameTime = ev.GameTime,
                    HeartNpcs = heartNpcs,
                };
            default:
                return null;
        }
    }

    private static string? ResolveMilestoneName(DailyMemoryEvent ev)
    {
        if (!string.IsNullOrWhiteSpace(ev.BundleName))
        {
            return ev.BundleName;
        }
        if (!string.IsNullOrWhiteSpace(ev.AreaName))
        {
            return ev.AreaName;
        }
        if (!string.IsNullOrWhiteSpace(ev.ProjectName))
        {
            return ev.ProjectName;
        }
        return null;
    }

    private static int CountRecordedDays(IReadOnlyList<DailyMemoryEvent> events)
    {
        HashSet<StardewGameDate> parsedDays = new();
        HashSet<string> rawDays = new(StringComparer.Ordinal);
        foreach (DailyMemoryEvent ev in events)
        {
            if (StardewCalendar.TryParseGameDay(ev.GameDay, out StardewGameDate date))
            {
                parsedDays.Add(date);
            }
            if (!string.IsNullOrWhiteSpace(ev.GameDay))
            {
                rawDays.Add(ev.GameDay);
            }
        }

        return parsedDays.Count > 0 ? parsedDays.Count : rawDays.Count;
    }

    private static (int Year, int Season, int Day) GetDateKey(DailyMemoryEvent ev)
    {
        if (StardewCalendar.TryParseGameDay(ev.GameDay, out StardewGameDate date))
        {
            return (date.Year, (int)date.Season, date.Day);
        }

        return (int.MaxValue, int.MaxValue, int.MaxValue);
    }
}
