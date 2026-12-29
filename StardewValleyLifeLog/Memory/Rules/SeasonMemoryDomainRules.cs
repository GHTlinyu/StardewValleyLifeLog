using StardewValleyLifeLog.Memory.Models;

namespace StardewValleyLifeLog.Memory.Rules;

/// <summary>
/// 季节生活领域活跃规则：判断事件是否计入玩家主动行为及所属生活领域。
/// </summary>
internal static class SeasonMemoryDomainRules
{
    /// <summary>返回事件所属生活领域；被动 / 衍生事件、失败任务与晕倒不计入活跃次数。</summary>
    public static SeasonDomainKind? ClassifyActive(DailyMemoryEvent ev)
    {
        if (ev.EventType == "npc_friendship_changed" || ev.EventType == "player_fainted")
        {
            return null;
        }

        if (ev.EventType == "quest_event" && ev.QuestStatus != "completed")
        {
            return null;
        }

        return ev.EventType switch
        {
            "crop_planting"
            or "grass_planting"
            or "tree_planting"
            or "crop_watering"
            or "crop_fertilizing"
            or "crop_harvest"
            or "tree_chopped"
            or "animal_petted"
            or "animal_produce_collected"
            or "artisan_goods_harvest"
            or "item_crafted"
            or "item_cooked" => SeasonDomainKind.Farming,
            "hoe_digging" when ev.Category == "tillage" => SeasonDomainKind.Farming,
            "hoe_digging" => SeasonDomainKind.Exploration,
            "ore_mined" or "monster_defeated" or "bomb_exploded" => SeasonDomainKind.Mining,
            "npc_dialogue"
            or "npc_gift"
            or "npc_heart_event"
            or "phone_call" => SeasonDomainKind.Social,
            "item_purchased" or "item_sold" => SeasonDomainKind.Business,
            "fish_caught"
            or "forage_collected"
            or "museum_donation_event"
            or "trash_can_search" => SeasonDomainKind.Exploration,
            "skill_level_up" or "quest_event" or "milestone_event" => SeasonDomainKind.Growth,
            "player_outfit_changed"
            or "tv_watched"
            or "home_decoration"
            or "calendar_viewed" => SeasonDomainKind.Leisure,
            _ => null,
        };
    }
}
