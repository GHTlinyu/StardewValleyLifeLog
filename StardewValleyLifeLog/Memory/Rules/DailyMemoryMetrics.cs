using StardewValleyLifeLog.Memory.Models;

namespace StardewValleyLifeLog.Memory.Rules;

/// <summary>
/// 事件列表的原始计数统计，供活动细节、时间轴描述与文案层复用。
/// </summary>
internal sealed class DailyMemoryMetrics
{
    private readonly Dictionary<string, int> _typeCounts = new(StringComparer.Ordinal);

    public int CropPlanting { get; private set; }

    public int CropWatering { get; private set; }

    public int CropFertilizing { get; private set; }

    public int TreePlanting { get; private set; }

    public int GrassPlanting { get; private set; }

    public int CropHarvest { get; private set; }

    public int TreeChopped { get; private set; }

    public int AnimalPetted { get; private set; }

    public int AnimalProduceCollected { get; private set; }

    public int ArtisanHarvest { get; private set; }

    public int HoeTillage { get; private set; }

    public int HoeOther { get; private set; }

    public int OreMined { get; private set; }

    public int MonsterDefeated { get; private set; }

    public int BombExploded { get; private set; }

    public int NpcDialogue { get; private set; }

    public int NpcGift { get; private set; }

    public int NpcHeartEvent { get; private set; }

    public int PhoneCall { get; private set; }

    public int ItemPurchased { get; private set; }

    public int ItemSold { get; private set; }

    public int ForageCollected { get; private set; }

    public int FishCaught { get; private set; }

    public int TrashCanSearch { get; private set; }

    public int SkillLevelUp { get; private set; }

    public int QuestsCompleted { get; private set; }

    public int QuestsFailed { get; private set; }

    public int MuseumDonation { get; private set; }

    public int Milestone { get; private set; }

    public int ItemCrafted { get; private set; }

    public int ItemCooked { get; private set; }

    public int OutfitChanged { get; private set; }

    public int TvWatched { get; private set; }

    public int HomeDecoration { get; private set; }

    public int CalendarViewed { get; private set; }

    public int PlayerFainted { get; private set; }

    public HashSet<string> SocialNpcKeys { get; } = new(StringComparer.Ordinal);

    public HashSet<string> DialogueNpcKeys { get; } = new(StringComparer.Ordinal);

    public int PlantingCount => CropPlanting + TreePlanting + GrassPlanting;

    public int AnimalCareCount => AnimalPetted + AnimalProduceCollected;

    public static DailyMemoryMetrics From(IEnumerable<DailyMemoryEvent> events)
    {
        DailyMemoryMetrics metrics = new();
        foreach (DailyMemoryEvent ev in events)
        {
            metrics.Add(ev);
        }
        return metrics;
    }

    private void Add(DailyMemoryEvent ev)
    {
        _typeCounts[ev.EventType] = GetTypeCount(ev.EventType) + 1;
        switch (ev.EventType)
        {
            case "crop_planting":
                CropPlanting++;
                break;
            case "crop_watering":
                CropWatering++;
                break;
            case "crop_fertilizing":
                CropFertilizing++;
                break;
            case "tree_planting":
                TreePlanting++;
                break;
            case "grass_planting":
                GrassPlanting++;
                break;
            case "crop_harvest":
                CropHarvest++;
                break;
            case "tree_chopped":
                TreeChopped++;
                break;
            case "animal_petted":
                AnimalPetted++;
                break;
            case "animal_produce_collected":
                AnimalProduceCollected++;
                break;
            case "artisan_goods_harvest":
                ArtisanHarvest++;
                break;
            case "hoe_digging":
                if (ev.Category == "tillage")
                {
                    HoeTillage++;
                }
                else
                {
                    HoeOther++;
                }
                break;
            case "ore_mined":
                OreMined++;
                break;
            case "monster_defeated":
                MonsterDefeated++;
                break;
            case "bomb_exploded":
                BombExploded++;
                break;
            case "npc_dialogue":
                NpcDialogue++;
                AddNpcKey(SocialNpcKeys, ev);
                AddNpcKey(DialogueNpcKeys, ev);
                break;
            case "npc_gift":
                NpcGift++;
                AddNpcKey(SocialNpcKeys, ev);
                break;
            case "npc_heart_event":
                NpcHeartEvent++;
                break;
            case "phone_call":
                PhoneCall++;
                break;
            case "item_purchased":
                ItemPurchased++;
                break;
            case "item_sold":
                ItemSold++;
                break;
            case "forage_collected":
                ForageCollected++;
                break;
            case "fish_caught":
                FishCaught++;
                break;
            case "trash_can_search":
                TrashCanSearch++;
                break;
            case "skill_level_up":
                SkillLevelUp++;
                break;
            case "quest_event":
                if (ev.QuestStatus == "completed")
                {
                    QuestsCompleted++;
                }
                else if (ev.QuestStatus == "failed")
                {
                    QuestsFailed++;
                }
                break;
            case "museum_donation_event":
                MuseumDonation++;
                break;
            case "milestone_event":
                Milestone++;
                break;
            case "item_crafted":
                ItemCrafted++;
                break;
            case "item_cooked":
                ItemCooked++;
                break;
            case "player_outfit_changed":
                OutfitChanged++;
                break;
            case "tv_watched":
                TvWatched++;
                break;
            case "home_decoration":
                HomeDecoration++;
                break;
            case "calendar_viewed":
                CalendarViewed++;
                break;
            case "player_fainted":
                PlayerFainted++;
                break;
        }
    }

    private int GetTypeCount(string eventType)
    {
        return _typeCounts.TryGetValue(eventType, out int count) ? count : 0;
    }

    private static void AddNpcKey(HashSet<string> keys, DailyMemoryEvent ev)
    {
        string? key = !string.IsNullOrWhiteSpace(ev.NpcId) ? ev.NpcId : ev.DisplayNpcName;
        if (!string.IsNullOrWhiteSpace(key))
        {
            keys.Add(key);
        }
    }
}
