using StardewValleyLifeLog.Memory.Models;
using StardewValleyLifeLog.Memory.Rules;
using StardewValleyLifeLog.Memory.Utils;
using StardewValleyLifeLog.UI;

namespace StardewValleyLifeLog.Memory.Copy;

/// <summary>
/// 每日记忆文案渲染：只把规则引擎的结构化结果转换为本地化文本，不读取数据库。
/// </summary>
internal static class DailyMemoryCopy
{
    private static readonly HashSet<string> KnownTvPrograms = new(StringComparer.Ordinal)
    {
        "weather",
        "fortune",
        "livin_off_the_land",
        "queen_of_sauce",
        "fishing",
        "cursed_doll",
        "green_rain",
    };

    private static readonly HashSet<string> KnownPhoneActions = new(StringComparer.Ordinal)
    {
        "Carpenter_ShopStock",
        "Carpenter_HouseCost",
        "Carpenter_BuildingCost",
        "Blacksmith_UpgradeCost",
        "SeedShop_CheckSeedStock",
        "AnimalShop_CheckAnimalPrices",
        "Saloon",
        "AdventureGuild",
        "0",
        "1",
        "2",
        "3",
        "4",
        "5",
        "6",
        "7",
    };

    private static readonly HashSet<string> KnownMilestoneProjects = new(StringComparer.Ordinal)
    {
        "jojaMember",
        "jojaVault",
        "jojaBoilerRoom",
        "jojaCraftsRoom",
        "jojaPantry",
        "jojaFishTank",
        "jojaMovieTheater",
    };

    public static string ErrorMessage(DailyMemoryError error)
    {
        return error switch
        {
            DailyMemoryError.DatabaseUnavailable => UiRuntime.Text(
                "common.error.database_unavailable"
            ),
            DailyMemoryError.ReadFailed => UiRuntime.Text("common.error.read_failed"),
            _ => string.Empty,
        };
    }

    public static string FormatGameDay(string gameDay)
    {
        if (!StardewCalendar.TryParseGameDay(gameDay, out StardewGameDate date))
        {
            return gameDay;
        }

        string season = date.Season switch
        {
            StardewSeason.Spring => UiRuntime.Text("season.spring"),
            StardewSeason.Summer => UiRuntime.Text("season.summer"),
            StardewSeason.Fall => UiRuntime.Text("season.fall"),
            StardewSeason.Winter => UiRuntime.Text("season.winter"),
            _ => string.Empty,
        };
        return UiRuntime.Text(
            "daily_memory.date.format",
            new { year = date.Year, season, day = date.Day }
        );
    }

    /// <summary>把天气代码转换为本地化天气名称。</summary>
    public static string WeatherText(string? weather)
    {
        string code = (weather ?? string.Empty).Trim().ToLowerInvariant();
        return code switch
        {
            "sunny" or "rainy" or "stormy" or "snowy" or "windy" or "green_rain" =>
                UiRuntime.Text($"weather.{code}"),
            _ => UiRuntime.Text("weather.unknown"),
        };
    }

    /// <summary>生成每日概览标题行右侧的天气文案。</summary>
    public static string WeatherHeader(string? weather)
    {
        return UiRuntime.Text(
            "daily_memory.overview.weather",
            new { weather = WeatherText(weather) }
        );
    }

    public static string ActivityName(DailyActivityKind kind)
    {
        return UiRuntime.Text($"activity.{ActivityKey(kind)}");
    }

    public static string ActivitySummary(DailyMemoryReport report)
    {
        if (report.PrimaryActivity is null)
        {
            return UiRuntime.Text(
                report.HasFainted
                    ? "daily_memory.fallback.no_activity_turbulent"
                    : "daily_memory.fallback.no_activity"
            );
        }

        string primaryPhrase = UiRuntime.Text(
            $"daily_memory.summary.primary.{ActivityKey(report.PrimaryActivity.Value)}"
        );
        if (report.SecondaryActivities.Count == 0)
        {
            return primaryPhrase + UiRuntime.Text("common.period");
        }

        string secondaryNames = JoinParts(
            report.SecondaryActivities.Select(ActivityName)
        );
        return UiRuntime.Text(
                "daily_memory.summary.secondary",
                new { primary = primaryPhrase, secondary = secondaryNames }
            )
            + UiRuntime.Text("common.period");
    }

    public static List<string> ActivityDetailLines(DailyMemoryReport report)
    {
        List<string> lines = new();
        if (report.TopCategories.Count == 0)
        {
            lines.Add(UiRuntime.Text("daily_memory.fallback.no_details"));
            return lines;
        }

        DailyMemoryMetrics metrics = DailyMemoryMetrics.From(report.Events);
        foreach (DailyActivityKind kind in report.TopCategories)
        {
            List<string> stats = BuildActivityStats(kind, metrics);
            if (stats.Count == 0)
            {
                continue;
            }

            lines.Add(
                UiRuntime.Text(
                    "daily_memory.activity_detail.template",
                    new { name = ActivityName(kind), stats = JoinParts(stats) }
                ) + UiRuntime.Text("common.period")
            );
        }

        if (lines.Count == 0)
        {
            lines.Add(UiRuntime.Text("daily_memory.fallback.no_details"));
        }

        return lines;
    }

    public static string HighlightText(DailyHighlight highlight)
    {
        return highlight.Kind switch
        {
            DailyHighlightKind.Milestone => MilestoneHighlightText(highlight),
            DailyHighlightKind.SkillLevelUp => SkillLevelText(
                highlight.SkillId,
                highlight.SkillName,
                highlight.Level ?? 0,
                highlight.HasProfession,
                highlight.ProfessionName
            ),
            DailyHighlightKind.HeartEvent => HeartEventText(highlight.HeartNpcs),
            DailyHighlightKind.SpecialOrderCompleted => UiRuntime.Text(
                "highlight.special_order_completed",
                new { name = highlight.Name ?? UiRuntime.Text("common.unknown") }
            ),
            DailyHighlightKind.QuestCompleted => UiRuntime.Text(
                "highlight.quest_completed",
                new { name = highlight.Name ?? UiRuntime.Text("common.unknown") }
            ),
            DailyHighlightKind.MuseumDonation => UiRuntime.Text(
                "highlight.museum_donation",
                new { name = highlight.Name ?? UiRuntime.Text("common.unknown") }
            ),
            DailyHighlightKind.FriendshipLevelUp => UiRuntime.Text(
                "highlight.friendship_level_up",
                new
                {
                    npc = highlight.NpcName ?? UiRuntime.Text("common.unknown"),
                    level = highlight.Level ?? 0,
                }
            ),
            DailyHighlightKind.PerfectFishing => UiRuntime.Text(
                "highlight.perfect_fishing",
                new { name = highlight.Name ?? UiRuntime.Text("common.unknown") }
            ),
            DailyHighlightKind.Fainted => FaintedText(
                highlight.FaintedCategory,
                highlight.MonsterName,
                highlight.FloorLevel
            ),
            _ => string.Empty,
        };
    }

    public static string TimelineGroupName(DailyTimelineGroup group)
    {
        return UiRuntime.Text($"tl.group.{TimelineGroupKey(group)}");
    }

    public static string TimelineNodeTimeText(DailyTimelineNode node)
    {
        if (node.StartTime == node.EndTime)
        {
            return node.StartTime;
        }

        return UiRuntime.Text(
            "tl.time.range",
            new { start = node.StartTime, end = node.EndTime }
        );
    }

    public static string TimelineNodeDescription(DailyTimelineNode node)
    {
        DailyMemoryMetrics metrics = DailyMemoryMetrics.From(node.Events);
        List<string> parts = new();
        switch (node.Group)
        {
            case DailyTimelineGroup.FarmCare:
                AddStat(parts, "stat.tillage", metrics.HoeTillage);
                AddStat(parts, "stat.watering", metrics.CropWatering);
                AddStat(parts, "stat.fertilizing", metrics.CropFertilizing);
                break;
            case DailyTimelineGroup.Planting:
                AddStat(parts, "stat.planting", metrics.PlantingCount);
                break;
            case DailyTimelineGroup.Harvest:
                AddStat(parts, "stat.harvest", metrics.CropHarvest);
                AddItemNames(parts, node.Events);
                break;
            case DailyTimelineGroup.TreeChopping:
                AddStat(parts, "stat.tree_chopping", metrics.TreeChopped);
                break;
            case DailyTimelineGroup.AnimalCare:
                AddStat(parts, "stat.animal_care", metrics.AnimalCareCount);
                break;
            case DailyTimelineGroup.ArtisanCollect:
                AddStat(parts, "stat.artisan_collect", metrics.ArtisanHarvest);
                AddItemNames(parts, node.Events);
                break;
            case DailyTimelineGroup.Mining:
                AddStat(parts, "stat.mining", metrics.OreMined);
                AddStat(parts, "stat.monster_defeated", metrics.MonsterDefeated);
                AddStat(parts, "stat.bomb_used", metrics.BombExploded);
                break;
            case DailyTimelineGroup.VillagerChat:
                int npcCount =
                    metrics.DialogueNpcKeys.Count > 0
                        ? metrics.DialogueNpcKeys.Count
                        : metrics.NpcDialogue;
                AddStat(parts, "stat.npc_chat", npcCount);
                AddStat(parts, "stat.gifts", metrics.NpcGift);
                AddNpcNames(parts, node.Events);
                break;
            case DailyTimelineGroup.HeartEvent:
                foreach (DailyMemoryEvent ev in node.Events)
                {
                    if (ev.HeartNpcs.Count > 0)
                    {
                        parts.Add(HeartEventText(ev.HeartNpcs));
                    }
                }
                break;
            case DailyTimelineGroup.OutfitChange:
                AddStat(parts, "stat.outfit_changes", metrics.OutfitChanged);
                break;
            case DailyTimelineGroup.TvWatching:
                AddStat(parts, "stat.tv_watched", metrics.TvWatched);
                AddProgramNames(parts, node.Events);
                break;
            case DailyTimelineGroup.HomeDecoration:
                AddStat(parts, "stat.decorations", metrics.HomeDecoration);
                AddItemNames(parts, node.Events);
                break;
            case DailyTimelineGroup.PhoneCall:
                AddStat(parts, "stat.phone_calls", metrics.PhoneCall);
                AddPhoneDescriptions(parts, node.Events);
                break;
            case DailyTimelineGroup.CalendarView:
                AddStat(parts, "stat.calendar_views", metrics.CalendarViewed);
                break;
            case DailyTimelineGroup.Shopping:
                AddStat(parts, "stat.purchases", metrics.ItemPurchased);
                long spending = node.Events.Sum(ev => ev.TotalPrice ?? 0);
                if (spending > 0)
                {
                    parts.Add(UiRuntime.Text("stat.gold_spent", new { gold = Gold(spending) }));
                }
                break;
            case DailyTimelineGroup.Selling:
                AddStat(parts, "stat.sales", metrics.ItemSold);
                long income = node.Events.Sum(ev => ev.TotalPrice ?? 0);
                if (income > 0)
                {
                    parts.Add(UiRuntime.Text("stat.gold_earned", new { gold = Gold(income) }));
                }
                break;
            case DailyTimelineGroup.Exploration:
                AddStat(parts, "stat.gathering", metrics.ForageCollected);
                AddStat(parts, "stat.fishing", metrics.FishCaught);
                AddStat(parts, "stat.trash_search", metrics.TrashCanSearch);
                AddStat(parts, "stat.other_digging", metrics.HoeOther);
                break;
            case DailyTimelineGroup.Crafting:
                AddStat(parts, "stat.crafted", metrics.ItemCrafted);
                AddItemNames(parts, node.Events);
                break;
            case DailyTimelineGroup.Cooking:
                AddStat(parts, "stat.cooked", metrics.ItemCooked);
                AddItemNames(parts, node.Events);
                break;
            case DailyTimelineGroup.MuseumDonation:
                AddStat(parts, "stat.museum_donations", metrics.MuseumDonation);
                AddItemNames(parts, node.Events);
                break;
            case DailyTimelineGroup.QuestProgress:
                AddStat(parts, "stat.quests_completed", metrics.QuestsCompleted);
                AddStat(parts, "stat.quests_failed", metrics.QuestsFailed);
                AddQuestNames(parts, node.Events);
                break;
            case DailyTimelineGroup.CommunityMilestone:
                foreach (DailyMemoryEvent ev in node.Events)
                {
                    parts.Add(ResolveMilestoneName(ev));
                }
                break;
            case DailyTimelineGroup.SkillUpgrade:
                foreach (DailyMemoryEvent ev in node.Events)
                {
                    parts.Add(
                        SkillLevelText(
                            ev.SkillId,
                            ev.SkillName,
                            ev.LevelAfter ?? 0,
                            !string.IsNullOrWhiteSpace(ev.ProfessionName),
                            ev.ProfessionName
                        )
                    );
                }
                break;
            case DailyTimelineGroup.Fainting:
                foreach (DailyMemoryEvent ev in node.Events)
                {
                    parts.Add(FaintedText(ev.Category, ev.MonsterName, ev.FloorLevel));
                }
                break;
            case DailyTimelineGroup.LifeLog:
                parts.Add(UiRuntime.Text("stat.records", new { count = node.Events.Count }));
                break;
        }

        return parts.Count > 0 ? JoinParts(parts) : string.Empty;
    }

    public static string SoldSummary(DailyGains gains)
    {
        if (gains.SoldEvents == 0 && gains.SoldGold == 0)
        {
            return UiRuntime.Text("daily_memory.gains.none");
        }

        return UiRuntime.Text(
            "daily_memory.gains.sold_summary",
            new
            {
                events = gains.SoldEvents,
                quantity = gains.SoldQuantity,
                gold = Gold(gains.SoldGold),
            }
        );
    }

    public static string SpendingSummary(DailyGains gains)
    {
        if (gains.PurchaseEvents == 0 && gains.Spending == 0)
        {
            return UiRuntime.Text("daily_memory.gains.none");
        }

        return UiRuntime.Text(
            "daily_memory.gains.spending_summary",
            new
            {
                events = gains.PurchaseEvents,
                quantity = gains.PurchaseQuantity,
                gold = Gold(gains.Spending),
            }
        );
    }

    public static string OtherGoldText(DailyGains gains)
    {
        return gains.OtherGoldIncome > 0
            ? Gold(gains.OtherGoldIncome)
            : UiRuntime.Text("daily_memory.gains.none");
    }

    public static string DirectItemText(DailyGainItem item)
    {
        return UiRuntime.Text(
            "daily_memory.gains.item_entry",
            new { name = item.Name, quantity = item.Quantity }
        );
    }

    public static string ResolveMilestoneName(DailyMemoryEvent ev)
    {
        if (!string.IsNullOrWhiteSpace(ev.BundleName))
        {
            return ev.BundleName;
        }
        if (!string.IsNullOrWhiteSpace(ev.AreaName))
        {
            return ev.AreaName;
        }
        if (
            !string.IsNullOrWhiteSpace(ev.ProjectId)
            && KnownMilestoneProjects.Contains(ev.ProjectId)
        )
        {
            return UiRuntime.Text($"milestone.project.{ev.ProjectId}");
        }
        if (!string.IsNullOrWhiteSpace(ev.ProjectName))
        {
            return ev.ProjectName;
        }
        if (ev.Category == "community_center")
        {
            return UiRuntime.Text("highlight.milestone.community_center");
        }
        return UiRuntime.Text("highlight.milestone.generic");
    }

    private static string MilestoneHighlightText(DailyHighlight highlight)
    {
        if (
            !string.IsNullOrWhiteSpace(highlight.ProjectId)
            && KnownMilestoneProjects.Contains(highlight.ProjectId)
        )
        {
            return UiRuntime.Text(
                "highlight.milestone",
                new { name = UiRuntime.Text($"milestone.project.{highlight.ProjectId}") }
            );
        }
        if (!string.IsNullOrWhiteSpace(highlight.Name))
        {
            return UiRuntime.Text("highlight.milestone", new { name = highlight.Name });
        }
        if (highlight.EventCategory == "community_center")
        {
            return UiRuntime.Text("highlight.milestone.community_center");
        }
        return UiRuntime.Text("highlight.milestone.generic");
    }

    public static string SkillLevelText(
        string? skillId,
        string? skillName,
        int level,
        bool hasProfession,
        string? professionName
    )
    {
        string skill = SkillName(skillId, skillName);
        if (hasProfession && !string.IsNullOrWhiteSpace(professionName))
        {
            return UiRuntime.Text(
                "highlight.skill_level_up_profession",
                new { skill, level, profession = professionName }
            );
        }

        return UiRuntime.Text("highlight.skill_level_up", new { skill, level });
    }

    private static string SkillName(string? skillId, string? fallback)
    {
        if (
            !string.IsNullOrWhiteSpace(skillId)
            && skillId is "0" or "1" or "2" or "3" or "4"
        )
        {
            return UiRuntime.Text($"skill.{skillId}");
        }

        return !string.IsNullOrWhiteSpace(fallback)
            ? fallback
            : UiRuntime.Text("common.unknown");
    }

    public static string HeartEventText(IReadOnlyList<DailyMemoryHeartNpc> npcs)
    {
        if (npcs.Count == 0)
        {
            return string.Empty;
        }

        if (npcs.Count == 1)
        {
            DailyMemoryHeartNpc single = npcs[0];
            return UiRuntime.Text(
                "highlight.heart_event.single",
                new
                {
                    npc = string.IsNullOrWhiteSpace(single.NpcName)
                        ? single.NpcId
                        : single.NpcName,
                    level = single.HeartLevelEvent,
                }
            );
        }

        string npcList = JoinParts(
            npcs.Select(npc =>
                UiRuntime.Text(
                    "highlight.heart_event.npc",
                    new
                    {
                        npc = string.IsNullOrWhiteSpace(npc.NpcName)
                            ? npc.NpcId
                            : npc.NpcName,
                        level = npc.HeartLevelEvent,
                    }
                )
            )
        );
        return UiRuntime.Text("highlight.heart_event.multi", new { npcs = npcList });
    }

    private static string FaintedText(string? category, string? monsterName, int? floorLevel)
    {
        string text = category switch
        {
            "exhausted" => UiRuntime.Text("highlight.fainted.exhausted"),
            "late_night" => UiRuntime.Text("highlight.fainted.late_night"),
            "knocked_out" => !string.IsNullOrWhiteSpace(monsterName)
                ? UiRuntime.Text(
                    "highlight.fainted.knocked_out_monster",
                    new { monster = monsterName }
                )
                : UiRuntime.Text("highlight.fainted.knocked_out"),
            _ => UiRuntime.Text("highlight.fainted.knocked_out"),
        };
        if (floorLevel is int floor && floor > 0)
        {
            return UiRuntime.Text("highlight.fainted.floor", new { text, floor });
        }
        return text;
    }

    private static List<string> BuildActivityStats(
        DailyActivityKind kind,
        DailyMemoryMetrics metrics
    )
    {
        List<string> parts = new();
        switch (kind)
        {
            case DailyActivityKind.Farming:
                AddStat(parts, "stat.tillage", metrics.HoeTillage);
                AddStat(parts, "stat.watering", metrics.CropWatering);
                AddStat(parts, "stat.fertilizing", metrics.CropFertilizing);
                AddStat(parts, "stat.planting", metrics.PlantingCount);
                AddStat(parts, "stat.harvest", metrics.CropHarvest);
                AddStat(parts, "stat.tree_chopping", metrics.TreeChopped);
                AddStat(parts, "stat.animal_care", metrics.AnimalCareCount);
                AddStat(parts, "stat.artisan_collect", metrics.ArtisanHarvest);
                break;
            case DailyActivityKind.Mining:
                AddStat(parts, "stat.mining", metrics.OreMined);
                AddStat(parts, "stat.monster_defeated", metrics.MonsterDefeated);
                AddStat(parts, "stat.bomb_used", metrics.BombExploded);
                break;
            case DailyActivityKind.Social:
                int npcCount =
                    metrics.SocialNpcKeys.Count > 0
                        ? metrics.SocialNpcKeys.Count
                        : (metrics.NpcDialogue + metrics.NpcGift);
                AddStat(parts, "stat.npc_interaction", npcCount);
                AddStat(parts, "stat.gifts", metrics.NpcGift);
                AddStat(parts, "stat.heart_events", metrics.NpcHeartEvent);
                AddStat(parts, "stat.phone_calls", metrics.PhoneCall);
                break;
            case DailyActivityKind.Business:
                AddStat(parts, "stat.purchases", metrics.ItemPurchased);
                AddStat(parts, "stat.sales", metrics.ItemSold);
                break;
            case DailyActivityKind.Exploration:
                AddStat(parts, "stat.gathering", metrics.ForageCollected);
                AddStat(parts, "stat.fishing", metrics.FishCaught);
                AddStat(parts, "stat.trash_search", metrics.TrashCanSearch);
                AddStat(parts, "stat.other_digging", metrics.HoeOther);
                break;
            case DailyActivityKind.Growth:
                AddStat(parts, "stat.skill_up", metrics.SkillLevelUp);
                AddStat(parts, "stat.quests_completed", metrics.QuestsCompleted);
                AddStat(parts, "stat.museum_donations", metrics.MuseumDonation);
                AddStat(parts, "stat.milestones", metrics.Milestone);
                break;
            case DailyActivityKind.Crafting:
                AddStat(parts, "stat.crafted", metrics.ItemCrafted);
                AddStat(parts, "stat.cooked", metrics.ItemCooked);
                break;
            case DailyActivityKind.Leisure:
                AddStat(parts, "stat.outfit_changes", metrics.OutfitChanged);
                AddStat(parts, "stat.tv_watched", metrics.TvWatched);
                AddStat(parts, "stat.decorations", metrics.HomeDecoration);
                AddStat(parts, "stat.calendar_views", metrics.CalendarViewed);
                break;
        }

        return parts;
    }

    private static void AddStat(List<string> parts, string key, int count)
    {
        if (count > 0)
        {
            parts.Add(UiRuntime.Text(key, new { count }));
        }
    }

    private static void AddItemNames(List<string> parts, IEnumerable<DailyMemoryEvent> events)
    {
        List<string> names = events
            .Select(ev => ev.ItemName)
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Select(name => name ?? string.Empty)
            .Distinct(StringComparer.Ordinal)
            .ToList();
        if (names.Count > 0)
        {
            parts.Add(UiRuntime.Text("tl.detail.item_names", new { names = JoinParts(names) }));
        }
    }

    private static void AddNpcNames(List<string> parts, IEnumerable<DailyMemoryEvent> events)
    {
        List<string> names = events
            .Select(ev => ev.DisplayNpcName)
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Select(name => name ?? string.Empty)
            .Distinct(StringComparer.Ordinal)
            .ToList();
        if (names.Count > 0)
        {
            parts.Add(UiRuntime.Text("tl.detail.npc_names", new { names = JoinParts(names) }));
        }
    }

    private static void AddProgramNames(List<string> parts, IEnumerable<DailyMemoryEvent> events)
    {
        List<string> names = events
            .Select(ev => TvProgramName(ev.ProgramId, ev.ProgramName))
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Distinct(StringComparer.Ordinal)
            .ToList();
        if (names.Count > 0)
        {
            parts.Add(UiRuntime.Text("tl.detail.programs", new { names = JoinParts(names) }));
        }
    }

    private static void AddQuestNames(List<string> parts, IEnumerable<DailyMemoryEvent> events)
    {
        List<string> names = events
            .Select(ev => ev.QuestName)
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Select(name => name ?? string.Empty)
            .Distinct(StringComparer.Ordinal)
            .ToList();
        if (names.Count > 0)
        {
            parts.Add(UiRuntime.Text("tl.detail.quest_names", new { names = JoinParts(names) }));
        }
    }

    private static void AddPhoneDescriptions(
        List<string> parts,
        IEnumerable<DailyMemoryEvent> events
    )
    {
        foreach (DailyMemoryEvent ev in events)
        {
            string action = PhoneActionName(ev.PhoneActionId, ev.PhoneActionName);
            if (ev.Category == "outgoing")
            {
                parts.Add(
                    UiRuntime.Text(
                        "phone.description.outgoing",
                        new
                        {
                            npc = ev.DisplayNpcName ?? UiRuntime.Text("common.unknown"),
                            action,
                        }
                    )
                );
            }
            else if (string.IsNullOrWhiteSpace(ev.DisplayNpcName))
            {
                parts.Add(
                    UiRuntime.Text("phone.description.incoming_unknown", new { action })
                );
            }
            else
            {
                parts.Add(
                    UiRuntime.Text(
                        "phone.description.incoming",
                        new { npc = ev.DisplayNpcName, action }
                    )
                );
            }
        }
    }

    private static string TvProgramName(string? programId, string? fallback)
    {
        if (!string.IsNullOrWhiteSpace(programId) && KnownTvPrograms.Contains(programId))
        {
            return UiRuntime.Text($"tv.program.{programId}");
        }

        return !string.IsNullOrWhiteSpace(fallback)
            ? fallback
            : (programId ?? UiRuntime.Text("common.unknown"));
    }

    private static string PhoneActionName(string? actionId, string? fallback)
    {
        if (!string.IsNullOrWhiteSpace(actionId) && KnownPhoneActions.Contains(actionId))
        {
            return UiRuntime.Text($"phone.action.{actionId}");
        }

        return !string.IsNullOrWhiteSpace(fallback)
            ? fallback
            : (actionId ?? UiRuntime.Text("common.unknown"));
    }

    private static string Gold(long amount)
    {
        return UiRuntime.Text("common.gold", new { amount });
    }

    private static string JoinParts(IEnumerable<string> parts)
    {
        return string.Join(
            UiRuntime.Text("common.list_separator"),
            parts.Where(part => !string.IsNullOrWhiteSpace(part))
        );
    }

    private static string ActivityKey(DailyActivityKind kind)
    {
        return kind switch
        {
            DailyActivityKind.Farming => "farming",
            DailyActivityKind.Mining => "mining",
            DailyActivityKind.Social => "social",
            DailyActivityKind.Business => "business",
            DailyActivityKind.Exploration => "exploration",
            DailyActivityKind.Growth => "growth",
            DailyActivityKind.Crafting => "crafting",
            DailyActivityKind.Leisure => "leisure",
            _ => "farming",
        };
    }

    private static string TimelineGroupKey(DailyTimelineGroup group)
    {
        return group switch
        {
            DailyTimelineGroup.FarmCare => "farm_care",
            DailyTimelineGroup.Planting => "planting",
            DailyTimelineGroup.Harvest => "harvest",
            DailyTimelineGroup.TreeChopping => "tree_chopping",
            DailyTimelineGroup.AnimalCare => "animal_care",
            DailyTimelineGroup.ArtisanCollect => "artisan_collect",
            DailyTimelineGroup.Mining => "mining",
            DailyTimelineGroup.VillagerChat => "villager_chat",
            DailyTimelineGroup.HeartEvent => "heart_event",
            DailyTimelineGroup.OutfitChange => "outfit_change",
            DailyTimelineGroup.TvWatching => "tv_watching",
            DailyTimelineGroup.HomeDecoration => "home_decoration",
            DailyTimelineGroup.PhoneCall => "phone_call",
            DailyTimelineGroup.CalendarView => "calendar_view",
            DailyTimelineGroup.Shopping => "shopping",
            DailyTimelineGroup.Selling => "selling",
            DailyTimelineGroup.Exploration => "exploration",
            DailyTimelineGroup.Crafting => "crafting",
            DailyTimelineGroup.Cooking => "cooking",
            DailyTimelineGroup.MuseumDonation => "museum_donation",
            DailyTimelineGroup.QuestProgress => "quest_progress",
            DailyTimelineGroup.CommunityMilestone => "community_milestone",
            DailyTimelineGroup.SkillUpgrade => "skill_upgrade",
            DailyTimelineGroup.Fainting => "fainting",
            DailyTimelineGroup.LifeLog => "life_log",
            _ => "life_log",
        };
    }
}
