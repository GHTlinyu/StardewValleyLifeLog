namespace StardewValleyLifeLog.Memory.Models;

/// <summary>每日活动分类，枚举顺序用于活动次数相同时排序。</summary>
internal enum DailyActivityKind
{
    Farming,
    Mining,
    Social,
    Business,
    Exploration,
    Growth,
    Crafting,
    Leisure,
}

/// <summary>生活时间轴分组。</summary>
internal enum DailyTimelineGroup
{
    FarmCare,
    Planting,
    Harvest,
    TreeChopping,
    AnimalCare,
    ArtisanCollect,
    Mining,
    VillagerChat,
    HeartEvent,
    OutfitChange,
    TvWatching,
    HomeDecoration,
    PhoneCall,
    CalendarView,
    Shopping,
    Selling,
    Exploration,
    Crafting,
    Cooking,
    MuseumDonation,
    QuestProgress,
    CommunityMilestone,
    SkillUpgrade,
    Fainting,
    LifeLog,
}

/// <summary>重要时刻类型。</summary>
internal enum DailyHighlightKind
{
    Milestone,
    SkillLevelUp,
    HeartEvent,
    SpecialOrderCompleted,
    QuestCompleted,
    MuseumDonation,
    FriendshipLevelUp,
    PerfectFishing,
    Fainted,
}

/// <summary>活动分类及其活动次数。</summary>
internal sealed class DailyActivityCount
{
    public DailyActivityCount(DailyActivityKind kind, int count)
    {
        Kind = kind;
        Count = count;
    }

    public DailyActivityKind Kind { get; }

    public int Count { get; }
}

/// <summary>每日重要时刻条目。</summary>
internal sealed class DailyHighlight
{
    public DailyHighlightKind Kind { get; init; }

    public int Priority { get; init; }

    public int Order { get; init; }

    public string? NpcId { get; init; }

    public string? NpcName { get; init; }

    public List<DailyMemoryHeartNpc> HeartNpcs { get; init; } = new();

    public string? Name { get; init; }

    public string? SkillId { get; init; }

    public string? SkillName { get; init; }

    public int? Level { get; init; }

    public string? ProfessionName { get; init; }

    public bool HasProfession { get; init; }

    public string? FaintedCategory { get; init; }

    public int? FloorLevel { get; init; }

    public string? MonsterName { get; init; }

    public string? EventCategory { get; init; }

    public string? ProjectId { get; init; }
}

/// <summary>生活时间轴节点：同一分组且相邻间隔不超过 60 分钟的一组事件。</summary>
internal sealed class DailyTimelineNode
{
    public DailyTimelineGroup Group { get; init; }

    public string StartTime { get; init; } = string.Empty;

    public string EndTime { get; init; } = string.Empty;

    public List<DailyMemoryEvent> Events { get; init; } = new();
}

/// <summary>直接获得物品的合计条目。</summary>
internal sealed class DailyGainItem
{
    public DailyGainItem(string name, int quantity)
    {
        Name = name;
        Quantity = quantity;
    }

    public string Name { get; }

    public int Quantity { get; }
}

/// <summary>当日收获与支出统计。</summary>
internal sealed class DailyGains
{
    public List<DailyGainItem> DirectItems { get; } = new();

    public int SoldEvents { get; set; }

    public int SoldQuantity { get; set; }

    public long SoldGold { get; set; }

    public long OtherGoldIncome { get; set; }

    public int PurchaseEvents { get; set; }

    public int PurchaseQuantity { get; set; }

    public long Spending { get; set; }
}

/// <summary>
/// 每日记忆规则引擎输出：只包含结构化统计与排序结果，不包含本地化文案。
/// </summary>
internal sealed class DailyMemoryReport
{
    public bool HasEvents { get; set; }

    public bool HasFainted { get; set; }

    public string? Weather { get; set; }

    public List<DailyMemoryEvent> Events { get; init; } = new();

    public List<DailyActivityCount> Activities { get; init; } = new();

    public List<DailyActivityKind> TopCategories { get; init; } = new();

    public DailyActivityKind? PrimaryActivity { get; set; }

    public List<DailyActivityKind> SecondaryActivities { get; init; } = new();

    public List<DailyTimelineNode> Timeline { get; init; } = new();

    public List<DailyHighlight> Highlights { get; init; } = new();

    public DailyGains Gains { get; init; } = new();
}
