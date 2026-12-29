using StardewValleyLifeLog.Memory.Models;

namespace StardewValleyLifeLog.Memory.Rules;

/// <summary>
/// 生活时间轴聚合：按游戏时间排序事件，把相邻同分组且间隔不超过 60 分钟的事件合并为节点。
/// </summary>
internal static class DailyMemoryTimelineBuilder
{
    private const int MergeWindowMinutes = 60;

    public static List<DailyTimelineNode> Build(IEnumerable<DailyMemoryEvent> sourceEvents)
    {
        List<DailyMemoryEvent> ordered = sourceEvents
            .Where(ev => ev.EventType != "npc_friendship_changed")
            .OrderBy(ev => TryParseMinutes(ev.GameTime, out int minutes) ? minutes : int.MaxValue)
            .ThenBy(ev => ev.Id)
            .ToList();

        List<DailyTimelineNode> nodes = new();
        List<DailyMemoryEvent>? currentEvents = null;
        DailyTimelineGroup currentGroup = default;
        int previousMinutes = -1;
        bool hasPreviousTime = false;

        foreach (DailyMemoryEvent ev in ordered)
        {
            DailyTimelineGroup group = MapGroup(ev);
            bool hasTime = TryParseMinutes(ev.GameTime, out int minutes);
            bool canMerge = currentEvents is not null && group == currentGroup;

            if (canMerge && hasPreviousTime && hasTime)
            {
                int gap = minutes >= previousMinutes ? minutes - previousMinutes : 0;
                canMerge = gap <= MergeWindowMinutes;
            }

            if (!canMerge)
            {
                FlushNode(nodes, currentGroup, currentEvents);
                currentGroup = group;
                currentEvents = new List<DailyMemoryEvent> { ev };
            }
            else if (currentEvents is not null)
            {
                currentEvents.Add(ev);
            }

            hasPreviousTime = hasTime;
            previousMinutes = hasTime ? minutes : -1;
        }

        FlushNode(nodes, currentGroup, currentEvents);
        return nodes;
    }

    public static DailyTimelineGroup MapGroup(DailyMemoryEvent ev)
    {
        return ev.EventType switch
        {
            "crop_watering" or "crop_fertilizing" => DailyTimelineGroup.FarmCare,
            "hoe_digging" when ev.Category == "tillage" => DailyTimelineGroup.FarmCare,
            "hoe_digging" => DailyTimelineGroup.Exploration,
            "crop_planting" or "tree_planting" or "grass_planting" =>
                DailyTimelineGroup.Planting,
            "crop_harvest" => DailyTimelineGroup.Harvest,
            "tree_chopped" => DailyTimelineGroup.TreeChopping,
            "animal_petted" or "animal_produce_collected" => DailyTimelineGroup.AnimalCare,
            "artisan_goods_harvest" => DailyTimelineGroup.ArtisanCollect,
            "ore_mined" or "monster_defeated" or "bomb_exploded" => DailyTimelineGroup.Mining,
            "npc_dialogue" or "npc_gift" => DailyTimelineGroup.VillagerChat,
            "npc_heart_event" => DailyTimelineGroup.HeartEvent,
            "player_outfit_changed" => DailyTimelineGroup.OutfitChange,
            "tv_watched" => DailyTimelineGroup.TvWatching,
            "home_decoration" => DailyTimelineGroup.HomeDecoration,
            "phone_call" => DailyTimelineGroup.PhoneCall,
            "calendar_viewed" => DailyTimelineGroup.CalendarView,
            "item_purchased" => DailyTimelineGroup.Shopping,
            "item_sold" => DailyTimelineGroup.Selling,
            "forage_collected" or "fish_caught" or "trash_can_search" =>
                DailyTimelineGroup.Exploration,
            "item_crafted" => DailyTimelineGroup.Crafting,
            "item_cooked" => DailyTimelineGroup.Cooking,
            "museum_donation_event" => DailyTimelineGroup.MuseumDonation,
            "quest_event" => DailyTimelineGroup.QuestProgress,
            "milestone_event" => DailyTimelineGroup.CommunityMilestone,
            "skill_level_up" => DailyTimelineGroup.SkillUpgrade,
            "player_fainted" => DailyTimelineGroup.Fainting,
            _ => DailyTimelineGroup.LifeLog,
        };
    }

    public static bool TryParseMinutes(string? gameTime, out int minutes)
    {
        minutes = 0;
        if (string.IsNullOrWhiteSpace(gameTime))
        {
            return false;
        }

        string[] parts = gameTime.Trim().Split(':');
        if (parts.Length != 2)
        {
            return false;
        }

        if (!int.TryParse(parts[0], out int hours) || !int.TryParse(parts[1], out int mins))
        {
            return false;
        }

        if (hours < 0 || mins < 0 || mins >= 60)
        {
            return false;
        }

        minutes = hours * 60 + mins;
        return true;
    }

    private static void FlushNode(
        List<DailyTimelineNode> nodes,
        DailyTimelineGroup group,
        List<DailyMemoryEvent>? events
    )
    {
        if (events is null || events.Count == 0)
        {
            return;
        }

        nodes.Add(
            new DailyTimelineNode
            {
                Group = group,
                StartTime = events[0].GameTime,
                EndTime = events[^1].GameTime,
                Events = events,
            }
        );
    }
}
