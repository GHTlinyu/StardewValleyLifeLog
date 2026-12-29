using StardewValleyLifeLog.Memory.Models;

namespace StardewValleyLifeLog.Memory.Rules;

/// <summary>
/// 每日记忆规则引擎入口：把单日事件转换为结构化的每日记忆报告。
/// </summary>
internal static class DailyMemoryReportBuilder
{
    public static DailyMemoryReport Build(IReadOnlyList<DailyMemoryEvent> rawEvents)
    {
        List<DailyMemoryEvent> events = rawEvents.ToList();
        DailyMemoryReport report = new();
        report.Events.AddRange(events);
        report.HasEvents = events.Count > 0;
        report.HasFainted = events.Any(ev => ev.EventType == "player_fainted");
        report.Weather =
            events
                .Select(ev => ev.Weather)
                .FirstOrDefault(weather => !string.IsNullOrWhiteSpace(weather))
                ?.Trim();

        Dictionary<DailyActivityKind, int> counts = new();
        foreach (DailyMemoryEvent ev in events)
        {
            if (!DailyMemoryActivityRules.CountsAsActivity(ev))
            {
                continue;
            }

            DailyActivityKind? kind = DailyMemoryActivityRules.Classify(ev);
            if (kind is null)
            {
                continue;
            }

            counts[kind.Value] = counts.TryGetValue(kind.Value, out int current) ? current + 1 : 1;
        }

        List<DailyActivityCount> activities = counts
            .Select(pair => new DailyActivityCount(pair.Key, pair.Value))
            .OrderByDescending(item => item.Count)
            .ThenBy(item => item.Kind)
            .ToList();
        report.Activities.AddRange(activities);

        if (activities.Count > 0)
        {
            report.PrimaryActivity = activities[0].Kind;
            int primaryCount = activities[0].Count;
            foreach (DailyActivityCount activity in activities.Skip(1))
            {
                if (activity.Count >= 2 && activity.Count * 100 >= primaryCount * 60)
                {
                    report.SecondaryActivities.Add(activity.Kind);
                }
            }
        }

        foreach (DailyActivityCount activity in activities.Take(3))
        {
            report.TopCategories.Add(activity.Kind);
        }

        report.Timeline.AddRange(DailyMemoryTimelineBuilder.Build(events));
        DailyGains gains = DailyMemoryGainExtractor.Extract(events);
        report.Gains.DirectItems.AddRange(gains.DirectItems);
        report.Gains.SoldEvents = gains.SoldEvents;
        report.Gains.SoldQuantity = gains.SoldQuantity;
        report.Gains.SoldGold = gains.SoldGold;
        report.Gains.OtherGoldIncome = gains.OtherGoldIncome;
        report.Gains.PurchaseEvents = gains.PurchaseEvents;
        report.Gains.PurchaseQuantity = gains.PurchaseQuantity;
        report.Gains.Spending = gains.Spending;
        report.Highlights.AddRange(DailyMemoryHighlightDetector.Detect(events));

        return report;
    }

    public static DailyMemoryReport Empty()
    {
        return new DailyMemoryReport();
    }
}
