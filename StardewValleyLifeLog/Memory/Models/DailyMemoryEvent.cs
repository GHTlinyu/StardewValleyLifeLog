namespace StardewValleyLifeLog.Memory.Models;

/// <summary>
/// 每日记忆使用的事件数据：合并 game_events 行与对应详情表 / 子表中与展示和统计相关的字段。
/// </summary>
internal sealed class DailyMemoryEvent
{
    public int Id { get; set; }

    public string EventType { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public string GameDay { get; set; } = string.Empty;

    public string GameTime { get; set; } = string.Empty;

    public string? LocationName { get; set; }

    public string? Weather { get; set; }

    public double? DailyLuck { get; set; }

    public string? NpcId { get; set; }

    public string? NpcName { get; set; }

    public string? NpcDisplayName { get; set; }

    public string? ItemId { get; set; }

    public string? ItemName { get; set; }

    public int Quantity { get; set; }

    public int Quality { get; set; }

    public long? TotalPrice { get; set; }

    public long? UnitPrice { get; set; }

    public string? ShopId { get; set; }

    public string? ShopName { get; set; }

    public string? Channel { get; set; }

    public string? Reaction { get; set; }

    public int? FriendshipBefore { get; set; }

    public int? FriendshipAfter { get; set; }

    public int? FriendshipChange { get; set; }

    public string? ChangeReason { get; set; }

    public string? TreeType { get; set; }

    public string? MonsterId { get; set; }

    public string? MonsterName { get; set; }

    public int? FloorLevel { get; set; }

    public string? SkillId { get; set; }

    public string? SkillName { get; set; }

    public int? LevelBefore { get; set; }

    public int? LevelAfter { get; set; }

    public int? ProfessionId { get; set; }

    public string? ProfessionName { get; set; }

    public string? QuestId { get; set; }

    public string? QuestName { get; set; }

    public string? QuestStatus { get; set; }

    public string? BundleName { get; set; }

    public string? AreaName { get; set; }

    public string? ProjectId { get; set; }

    public string? ProjectName { get; set; }

    public string? ProgramId { get; set; }

    public string? ProgramName { get; set; }

    public string? PhoneActionId { get; set; }

    public string? PhoneActionName { get; set; }

    public string? PreviousItemId { get; set; }

    public string? PreviousItemName { get; set; }

    public bool IsPerfect { get; set; }

    public List<DailyMemoryHeartNpc> HeartNpcs { get; } = new();

    public List<DailyMemoryItemStack> Drops { get; } = new();

    public List<DailyMemoryItemStack> Treasures { get; } = new();

    public List<DailyMemoryReward> Rewards { get; } = new();

    /// <summary>事件关联 NPC 的展示名称，按详情表可用字段依次回退。</summary>
    public string? DisplayNpcName =>
        !string.IsNullOrWhiteSpace(NpcDisplayName)
            ? NpcDisplayName
            : (!string.IsNullOrWhiteSpace(NpcName) ? NpcName : NpcId);
}
