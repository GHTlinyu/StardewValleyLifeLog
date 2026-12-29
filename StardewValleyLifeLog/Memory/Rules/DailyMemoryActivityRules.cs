using StardewValleyLifeLog.Memory.Models;

namespace StardewValleyLifeLog.Memory.Rules;

/// <summary>
/// 每日活动分类规则：按顺序把事件归入活动分类，并决定是否计入活跃次数。
/// </summary>
internal static class DailyMemoryActivityRules
{
    /// <summary>把事件映射到活动分类；不归入任何活动的返回 <c>null</c>。</summary>
    public static DailyActivityKind? Classify(DailyMemoryEvent ev)
    {
        return ev.EventType switch
        {
            "crop_planting"
            or "crop_watering"
            or "crop_fertilizing"
            or "tree_planting"
            or "grass_planting"
            or "crop_harvest"
            or "tree_chopped"
            or "animal_petted"
            or "animal_produce_collected"
            or "artisan_goods_harvest" => DailyActivityKind.Farming,
            "hoe_digging" when ev.Category == "tillage" => DailyActivityKind.Farming,
            "hoe_digging" => DailyActivityKind.Exploration,
            "ore_mined" or "monster_defeated" or "bomb_exploded" => DailyActivityKind.Mining,
            "npc_dialogue"
            or "npc_gift"
            or "npc_heart_event"
            or "phone_call"
            or "npc_friendship_changed" => DailyActivityKind.Social,
            "item_purchased" or "item_sold" => DailyActivityKind.Business,
            "forage_collected" or "fish_caught" or "trash_can_search" =>
                DailyActivityKind.Exploration,
            "skill_level_up"
            or "quest_event"
            or "museum_donation_event"
            or "milestone_event" => DailyActivityKind.Growth,
            "item_crafted" or "item_cooked" => DailyActivityKind.Crafting,
            "player_outfit_changed"
            or "tv_watched"
            or "home_decoration"
            or "calendar_viewed" => DailyActivityKind.Leisure,
            _ => null,
        };
    }

    /// <summary>判断事件是否计入活动分类的活跃次数。</summary>
    public static bool CountsAsActivity(DailyMemoryEvent ev)
    {
        if (ev.EventType == "npc_friendship_changed")
        {
            return false;
        }

        if (ev.EventType == "quest_event" && ev.QuestStatus != "completed")
        {
            return false;
        }

        return Classify(ev) is not null;
    }
}
