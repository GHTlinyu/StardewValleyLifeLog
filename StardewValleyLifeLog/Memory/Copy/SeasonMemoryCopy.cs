using StardewValleyLifeLog.Memory.Models;
using StardewValleyLifeLog.Memory.Rules;
using StardewValleyLifeLog.Memory.Utils;
using StardewValleyLifeLog.UI;

namespace StardewValleyLifeLog.Memory.Copy;

/// <summary>
/// 季节回忆文案渲染：只把规则引擎的结构化结果转换为本地化文本，不读取数据库。
/// </summary>
internal static class SeasonMemoryCopy
{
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

    public static string FormatSeason(SeasonKey season)
    {
        return UiRuntime.Text(
            "season_memory.season.format",
            new { year = season.Year, season = SeasonName(season.Season) }
        );
    }

    public static string SeasonName(StardewSeason season)
    {
        return season switch
        {
            StardewSeason.Spring => UiRuntime.Text("season.spring"),
            StardewSeason.Summer => UiRuntime.Text("season.summer"),
            StardewSeason.Fall => UiRuntime.Text("season.fall"),
            StardewSeason.Winter => UiRuntime.Text("season.winter"),
            _ => string.Empty,
        };
    }

    public static string DayLabel(int day, StardewSeason season)
    {
        return UiRuntime.Text(
            "season_memory.day.format",
            new { season = SeasonName(season), day }
        );
    }

    public static string DomainName(SeasonDomainKind domain)
    {
        return UiRuntime.Text($"season_memory.domain.{DomainKey(domain)}");
    }

    public static string OverviewSummary(SeasonMemoryReport report)
    {
        if (report.PrimaryDomain is null)
        {
            return UiRuntime.Text("season_memory.summary.fallback")
                + UiRuntime.Text("common.period");
        }

        string primary = DomainName(report.PrimaryDomain.Value);
        string secondary = JoinParts(report.SecondaryDomains.Select(DomainName));
        bool fullSeason = report.RecordedDays >= 28;
        string key;
        if (fullSeason)
        {
            key = string.IsNullOrEmpty(secondary)
                ? "season_memory.summary.full.primary"
                : "season_memory.summary.full.secondary";
        }
        else
        {
            key = string.IsNullOrEmpty(secondary)
                ? "season_memory.summary.days.primary"
                : "season_memory.summary.days.secondary";
        }

        return UiRuntime.Text(
                key,
                new
                {
                    days = report.RecordedDays,
                    primary,
                    secondary,
                }
            ) + UiRuntime.Text("common.period");
    }

    public static List<string> GrowthChangeLines(SeasonMemoryReport report)
    {
        SeasonMemoryMetrics metrics = SeasonMemoryMetrics.From(report.Events);
        List<string> lines = new();
        foreach (SeasonDomainKind domain in report.TopDomains)
        {
            string stats = DomainStatsText(domain, metrics);
            if (string.IsNullOrWhiteSpace(stats))
            {
                continue;
            }

            lines.Add(
                UiRuntime.Text(
                        "season_memory.growth.line",
                        new { domain = DomainName(domain), stats }
                    ) + UiRuntime.Text("common.period")
            );
        }

        if (lines.Count == 0)
        {
            lines.Add(UiRuntime.Text("season_memory.growth.none"));
        }
        return lines;
    }

    public static string SeasonImpression(SeasonMemoryReport report)
    {
        if (report.Highlights.Count == 0)
        {
            return UiRuntime.Text("season_memory.impression.fallback");
        }

        return UiRuntime.Text(
            "season_memory.impression.highlights",
            new { count = report.Highlights.Count }
        );
    }

    public static string DomainStatsText(
        SeasonDomainKind domain,
        SeasonMemoryMetrics metrics
    )
    {
        List<string> parts = DomainStatFragments(domain, metrics);
        return JoinParts(parts);
    }

    public static string HighlightText(SeasonHighlight highlight)
    {
        return highlight.Kind switch
        {
            SeasonHighlightKind.FirstCropHarvest => NamedOrGeneric(
                highlight.Name,
                "season_memory.highlight.first_crop",
                "season_memory.highlight.first_crop_generic"
            ),
            SeasonHighlightKind.FirstMining => UiRuntime.Text("season_memory.highlight.first_mining"),
            SeasonHighlightKind.FirstFishCaught => NamedOrGeneric(
                highlight.Name,
                "season_memory.highlight.first_fish",
                "season_memory.highlight.first_fish_generic"
            ),
            SeasonHighlightKind.FirstMuseumDonation => NamedOrGeneric(
                highlight.Name,
                "season_memory.highlight.first_museum",
                "season_memory.highlight.first_museum_generic"
            ),
            SeasonHighlightKind.FirstQuestCompleted => NamedOrGeneric(
                highlight.Name,
                "season_memory.highlight.first_quest",
                "season_memory.highlight.first_quest_generic"
            ),
            SeasonHighlightKind.FirstHeartEvent => UiRuntime.Text(
                "season_memory.highlight.first_heart",
                new { text = DailyMemoryCopy.HeartEventText(highlight.HeartNpcs) }
            ),
            SeasonHighlightKind.SkillLevelUp => DailyMemoryCopy.SkillLevelText(
                highlight.SkillId,
                highlight.SkillName,
                highlight.Level ?? 0,
                highlight.HasProfession,
                highlight.ProfessionName
            ),
            SeasonHighlightKind.Milestone => MilestoneText(highlight),
            SeasonHighlightKind.SpecialOrderCompleted => UiRuntime.Text(
                "highlight.special_order_completed",
                new { name = highlight.Name ?? UiRuntime.Text("common.unknown") }
            ),
            SeasonHighlightKind.HeartEvent => DailyMemoryCopy.HeartEventText(highlight.HeartNpcs),
            _ => string.Empty,
        };
    }

    public static string NpcGainEntry(SeasonNpcChange change)
    {
        return UiRuntime.Text(
            "season_memory.npc.gain_entry",
            new
            {
                npc = NpcDisplayName(change),
                points = change.NetChange > 0 ? change.NetChange : 0,
            }
        );
    }

    public static string NpcLossEntry(SeasonNpcChange change)
    {
        return UiRuntime.Text(
            "season_memory.npc.loss_entry",
            new
            {
                npc = NpcDisplayName(change),
                points = Math.Abs(change.NetChange),
            }
        );
    }

    public static string NpcInteractedLine(int count)
    {
        return UiRuntime.Text("season_memory.npc.interacted_line", new { count });
    }

    public static string NpcGiftsLine(int count)
    {
        return UiRuntime.Text("season_memory.npc.gifts_line", new { count });
    }

    private static List<string> DomainStatFragments(
        SeasonDomainKind domain,
        SeasonMemoryMetrics metrics
    )
    {
        List<string> parts = new();
        switch (domain)
        {
            case SeasonDomainKind.Farming:
                AddStat(parts, "season_memory.stat.planting", metrics.PlantingCount);
                if (metrics.CropHarvest > 0)
                {
                    if (metrics.CropHarvestQuantity > 0)
                    {
                        parts.Add(
                            UiRuntime.Text(
                                "season_memory.stat.harvest",
                                new
                                {
                                    count = metrics.CropHarvest,
                                    quantity = metrics.CropHarvestQuantity,
                                }
                            )
                        );
                    }
                    else
                    {
                        parts.Add(
                            UiRuntime.Text(
                                "season_memory.stat.harvest_count",
                                new { count = metrics.CropHarvest }
                            )
                        );
                    }
                }
                AddStat(parts, "season_memory.stat.trees", metrics.TreeCount);
                AddStat(parts, "season_memory.stat.animals", metrics.AnimalCareCount);
                AddStat(parts, "season_memory.stat.farm_care", metrics.FieldCareCount);
                AddStat(
                    parts,
                    "season_memory.stat.crafting_cooking",
                    metrics.CraftingCookingCount
                );
                break;
            case SeasonDomainKind.Mining:
                AddStat(parts, "season_memory.stat.mining", metrics.OreMined);
                AddStat(parts, "season_memory.stat.monsters", metrics.MonsterDefeated);
                if (metrics.MaxFloorLevel > 0)
                {
                    parts.Add(
                        UiRuntime.Text(
                            "season_memory.stat.deepest_floor",
                            new { floor = metrics.MaxFloorLevel }
                        )
                    );
                }
                AddStat(parts, "season_memory.stat.bombs", metrics.BombExploded);
                break;
            case SeasonDomainKind.Social:
                AddStat(parts, "season_memory.stat.dialogue", metrics.NpcDialogue);
                AddStat(parts, "season_memory.stat.gifts", metrics.NpcGift);
                AddStat(parts, "season_memory.stat.heart_events", metrics.NpcHeartEvent);
                AddStat(parts, "season_memory.stat.phone_calls", metrics.PhoneCall);
                if (metrics.FriendshipPositiveTotal > 0)
                {
                    parts.Add(
                        UiRuntime.Text(
                            "season_memory.stat.friendship_up",
                            new { amount = metrics.FriendshipPositiveTotal }
                        )
                    );
                }
                if (metrics.FriendshipNegativeTotal > 0)
                {
                    parts.Add(
                        UiRuntime.Text(
                            "season_memory.stat.friendship_down",
                            new { amount = metrics.FriendshipNegativeTotal }
                        )
                    );
                }
                break;
            case SeasonDomainKind.Business:
                if (metrics.ItemPurchased > 0)
                {
                    parts.Add(
                        UiRuntime.Text(
                            "season_memory.stat.purchases",
                            new
                            {
                                count = metrics.ItemPurchased,
                                gold = Gold(metrics.PurchaseSpending),
                            }
                        )
                    );
                }
                if (metrics.ItemSold > 0)
                {
                    parts.Add(
                        UiRuntime.Text(
                            "season_memory.stat.sales",
                            new
                            {
                                count = metrics.ItemSold,
                                gold = Gold(metrics.SalesIncome),
                            }
                        )
                    );
                }
                long net =
                    metrics.SalesIncome + metrics.QuestMoneyRewards - metrics.PurchaseSpending;
                if (
                    metrics.ItemPurchased > 0
                    || metrics.ItemSold > 0
                    || metrics.QuestMoneyRewards > 0
                )
                {
                    if (net > 0)
                    {
                        parts.Add(
                            UiRuntime.Text(
                                "season_memory.stat.net_income",
                                new { gold = Gold(net) }
                            )
                        );
                    }
                    else if (net < 0)
                    {
                        parts.Add(
                            UiRuntime.Text(
                                "season_memory.stat.net_expense",
                                new { gold = Gold(-net) }
                            )
                        );
                    }
                    else
                    {
                        parts.Add(UiRuntime.Text("season_memory.stat.net_balance"));
                    }
                }
                if (metrics.QuestMoneyRewards > 0)
                {
                    parts.Add(
                        UiRuntime.Text(
                            "season_memory.stat.quest_gold",
                            new { gold = Gold(metrics.QuestMoneyRewards) }
                        )
                    );
                }
                break;
            case SeasonDomainKind.Exploration:
                if (metrics.FishCaughtSuccessEvents > 0)
                {
                    int caught =
                        metrics.FishCaughtQuantity > 0
                            ? metrics.FishCaughtQuantity
                            : metrics.FishCaughtSuccessEvents;
                    parts.Add(
                        UiRuntime.Text("season_memory.stat.fish_caught", new { count = caught })
                    );
                }
                else if (metrics.FishCaughtAttempts > 0)
                {
                    parts.Add(
                        UiRuntime.Text(
                            "season_memory.stat.fish_attempts",
                            new { count = metrics.FishCaughtAttempts }
                        )
                    );
                }
                AddStat(parts, "season_memory.stat.forage", metrics.ForageCollected);
                AddStat(parts, "season_memory.stat.museum_donations", metrics.MuseumDonation);
                AddStat(
                    parts,
                    "season_memory.stat.digging_trash",
                    metrics.DiggingTrashCount
                );
                break;
            case SeasonDomainKind.Growth:
                AddStat(parts, "season_memory.stat.skill_ups", metrics.SkillLevelUp);
                AddStat(
                    parts,
                    "season_memory.stat.quests_completed",
                    metrics.QuestsCompleted
                );
                AddStat(parts, "season_memory.stat.quests_failed", metrics.QuestsFailed);
                AddStat(parts, "season_memory.stat.milestones", metrics.Milestone);
                break;
            case SeasonDomainKind.Leisure:
                AddStat(parts, "season_memory.stat.outfit_changes", metrics.OutfitChanged);
                AddStat(parts, "season_memory.stat.tv_watched", metrics.TvWatched);
                AddStat(parts, "season_memory.stat.decorations", metrics.HomeDecoration);
                AddStat(parts, "season_memory.stat.calendar_views", metrics.CalendarViewed);
                break;
        }

        return parts;
    }

    private static string NamedOrGeneric(string? name, string namedKey, string genericKey)
    {
        return string.IsNullOrWhiteSpace(name)
            ? UiRuntime.Text(genericKey)
            : UiRuntime.Text(namedKey, new { name });
    }

    private static string MilestoneText(SeasonHighlight highlight)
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

    private static string NpcDisplayName(SeasonNpcChange change)
    {
        if (!string.IsNullOrWhiteSpace(change.NpcName))
        {
            return change.NpcName;
        }
        if (!string.IsNullOrWhiteSpace(change.NpcId))
        {
            return change.NpcId;
        }
        return UiRuntime.Text("common.unknown");
    }

    private static void AddStat(List<string> parts, string key, int count)
    {
        if (count > 0)
        {
            parts.Add(UiRuntime.Text(key, new { count }));
        }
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

    private static string DomainKey(SeasonDomainKind domain)
    {
        return domain switch
        {
            SeasonDomainKind.Farming => "farming",
            SeasonDomainKind.Mining => "mining",
            SeasonDomainKind.Social => "social",
            SeasonDomainKind.Business => "business",
            SeasonDomainKind.Exploration => "exploration",
            SeasonDomainKind.Growth => "growth",
            SeasonDomainKind.Leisure => "leisure",
            _ => "farming",
        };
    }
}
