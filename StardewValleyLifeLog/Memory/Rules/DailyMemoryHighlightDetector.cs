using StardewValleyLifeLog.Memory.Models;

namespace StardewValleyLifeLog.Memory.Rules;

/// <summary>
/// 每日重要时刻识别：按优先级收集候选并按优先级与事件顺序截取前 3 条。
/// </summary>
internal static class DailyMemoryHighlightDetector
{
    private const int MaxHighlights = 3;

    public static List<DailyHighlight> Detect(IReadOnlyList<DailyMemoryEvent> events)
    {
        List<DailyHighlight> candidates = new();
        int order = 0;
        foreach (DailyMemoryEvent ev in events)
        {
            AddCandidates(candidates, ev, order);
            order++;
        }

        return candidates
            .OrderByDescending(h => h.Priority)
            .ThenBy(h => h.Order)
            .Take(MaxHighlights)
            .ToList();
    }

    private static void AddCandidates(
        List<DailyHighlight> candidates,
        DailyMemoryEvent ev,
        int order
    )
    {
        switch (ev.EventType)
        {
            case "milestone_event":
                candidates.Add(
                    new DailyHighlight
                    {
                        Kind = DailyHighlightKind.Milestone,
                        Priority = 100,
                        Order = order,
                        Name = ResolveMilestoneName(ev),
                        ProjectId = ev.ProjectId,
                        EventCategory = ev.Category,
                    }
                );
                break;
            case "skill_level_up":
                candidates.Add(
                    new DailyHighlight
                    {
                        Kind = DailyHighlightKind.SkillLevelUp,
                        Priority = 90,
                        Order = order,
                        SkillId = ev.SkillId,
                        SkillName = ev.SkillName,
                        Level = ev.LevelAfter,
                        ProfessionName = ev.ProfessionName,
                        HasProfession = !string.IsNullOrWhiteSpace(ev.ProfessionName),
                    }
                );
                break;
            case "npc_heart_event":
                List<DailyMemoryHeartNpc> heartNpcs = ev
                    .HeartNpcs.Where(npc => npc.HeartLevelEvent >= 1)
                    .ToList();
                if (heartNpcs.Count > 0)
                {
                    candidates.Add(
                        new DailyHighlight
                        {
                            Kind = DailyHighlightKind.HeartEvent,
                            Priority = 88,
                            Order = order,
                            HeartNpcs = heartNpcs,
                        }
                    );
                }
                break;
            case "quest_event":
                if (ev.QuestStatus != "completed")
                {
                    break;
                }

                bool isSpecialOrder =
                    ev.Category == "special_order"
                    || (ev.QuestId?.StartsWith("special_order_", StringComparison.Ordinal)
                        ?? false);
                candidates.Add(
                    new DailyHighlight
                    {
                        Kind =
                            isSpecialOrder
                                ? DailyHighlightKind.SpecialOrderCompleted
                                : DailyHighlightKind.QuestCompleted,
                        Priority = isSpecialOrder ? 85 : 80,
                        Order = order,
                        Name = ev.QuestName,
                    }
                );
                break;
            case "museum_donation_event":
                candidates.Add(
                    new DailyHighlight
                    {
                        Kind = DailyHighlightKind.MuseumDonation,
                        Priority = 70,
                        Order = order,
                        Name = ev.ItemName,
                    }
                );
                break;
            case "npc_friendship_changed":
                if (
                    ev.FriendshipChange is > 0
                    && ev.FriendshipBefore is int before
                    && ev.FriendshipAfter is int after
                )
                {
                    int beforeHearts = before / 250;
                    int afterHearts = after / 250;
                    if (afterHearts > beforeHearts)
                    {
                        candidates.Add(
                            new DailyHighlight
                            {
                                Kind = DailyHighlightKind.FriendshipLevelUp,
                                Priority = 65,
                                Order = order,
                                NpcId = ev.NpcId,
                                NpcName = ev.DisplayNpcName,
                                Level = afterHearts,
                            }
                        );
                    }
                }
                break;
            case "fish_caught":
                if (ev.Category == "success" && ev.IsPerfect)
                {
                    candidates.Add(
                        new DailyHighlight
                        {
                            Kind = DailyHighlightKind.PerfectFishing,
                            Priority = 60,
                            Order = order,
                            Name = ev.ItemName,
                        }
                    );
                }
                break;
            case "player_fainted":
                candidates.Add(
                    new DailyHighlight
                    {
                        Kind = DailyHighlightKind.Fainted,
                        Priority = 40,
                        Order = order,
                        FaintedCategory = ev.Category,
                        FloorLevel = ev.FloorLevel,
                        MonsterName = ev.MonsterName,
                    }
                );
                break;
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
}
