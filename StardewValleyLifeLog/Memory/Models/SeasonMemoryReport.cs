using StardewValleyLifeLog.Memory.Utils;

namespace StardewValleyLifeLog.Memory.Models;

/// <summary>季节标识：年份与季节。</summary>
internal readonly record struct SeasonKey(int Year, StardewSeason Season);

/// <summary>季节回忆生活领域，枚举顺序用于活跃次数相同时排序。</summary>
internal enum SeasonDomainKind
{
    Farming,
    Mining,
    Social,
    Business,
    Exploration,
    Growth,
    Leisure,
}

/// <summary>季节重要时刻类型。</summary>
internal enum SeasonHighlightKind
{
    FirstCropHarvest,
    FirstMining,
    FirstFishCaught,
    FirstMuseumDonation,
    FirstQuestCompleted,
    FirstHeartEvent,
    SkillLevelUp,
    Milestone,
    SpecialOrderCompleted,
    HeartEvent,
}

/// <summary>全存档首次事件类型。</summary>
internal enum SeasonFirstEventKind
{
    CropHarvest,
    Mining,
    FishCaught,
    MuseumDonation,
    QuestCompleted,
    HeartEvent,
}

/// <summary>生活领域及其活跃次数。</summary>
internal sealed class SeasonDomainCount
{
    public SeasonDomainCount(SeasonDomainKind kind, int count)
    {
        Kind = kind;
        Count = count;
    }

    public SeasonDomainKind Kind { get; }

    public int Count { get; }
}

/// <summary>NPC 在当季的好感度净变化。</summary>
internal sealed class SeasonNpcChange
{
    public string? NpcId { get; init; }

    public string? NpcName { get; init; }

    public int NetChange { get; init; }
}

/// <summary>季节 NPC 关系回顾数据。</summary>
internal sealed class SeasonNpcReview
{
    public int InteractedNpcCount { get; set; }

    public int GiftCount { get; set; }

    public List<SeasonNpcChange> TopGains { get; init; } = new();

    public List<SeasonNpcChange> TopLosses { get; init; } = new();
}

/// <summary>季节重要时刻条目。</summary>
internal sealed class SeasonHighlight
{
    public SeasonHighlightKind Kind { get; init; }

    public int EventId { get; init; }

    public int Day { get; init; }

    public string GameDay { get; init; } = string.Empty;

    public string GameTime { get; init; } = string.Empty;

    public string? Name { get; init; }

    public string? ProjectId { get; init; }

    public string? EventCategory { get; init; }

    public string? SkillId { get; init; }

    public string? SkillName { get; init; }

    public int? Level { get; init; }

    public string? ProfessionName { get; init; }

    public bool HasProfession { get; init; }

    public List<DailyMemoryHeartNpc> HeartNpcs { get; init; } = new();
}

/// <summary>全存档首次事件数据，由数据查询层返回，供规则引擎按季节筛选。</summary>
internal sealed class SeasonFirstEvent
{
    public SeasonFirstEventKind Kind { get; init; }

    public int EventId { get; init; }

    public string GameDay { get; init; } = string.Empty;

    public string GameTime { get; init; } = string.Empty;

    public string? Name { get; init; }

    public List<DailyMemoryHeartNpc> HeartNpcs { get; init; } = new();
}

/// <summary>
/// 季节回忆规则引擎输出：只包含结构化统计、排序结果与重要时刻，不包含本地化文案。
/// </summary>
internal sealed class SeasonMemoryReport
{
    public int Year { get; set; }

    public StardewSeason Season { get; set; }

    public int RecordedDays { get; set; }

    public bool HasEvents { get; set; }

    public List<DailyMemoryEvent> Events { get; init; } = new();

    public List<SeasonDomainCount> Domains { get; init; } = new();

    public SeasonDomainKind? PrimaryDomain { get; set; }

    public List<SeasonDomainKind> SecondaryDomains { get; init; } = new();

    public List<SeasonDomainKind> TopDomains { get; init; } = new();

    public List<SeasonHighlight> Highlights { get; init; } = new();

    public SeasonNpcReview NpcReview { get; init; } = new();
}
