using StardewValleyLifeLog.Memory.Models;

namespace StardewValleyLifeLog.Memory.Rules;

/// <summary>
/// 季节回忆统计字段：汇总单季全部事件的计数、数量与金币等指标，供领域统计与总览文案使用。
/// </summary>
internal sealed class SeasonMemoryMetrics
{
    public int CropPlanting { get; private set; }

    public int GrassPlanting { get; private set; }

    public int TreePlanting { get; private set; }

    public int CropWatering { get; private set; }

    public int CropFertilizing { get; private set; }

    public int HoeTillage { get; private set; }

    public int CropHarvest { get; private set; }

    public int CropHarvestQuantity { get; private set; }

    public int TreeChopped { get; private set; }

    public int AnimalPetted { get; private set; }

    public int AnimalProduceCollected { get; private set; }

    public int ArtisanGoodsHarvest { get; private set; }

    public int ItemCrafted { get; private set; }

    public int ItemCooked { get; private set; }

    public int OreMined { get; private set; }

    public int MonsterDefeated { get; private set; }

    public int BombExploded { get; private set; }

    public int MaxFloorLevel { get; private set; }

    public int NpcDialogue { get; private set; }

    public int NpcGift { get; private set; }

    public int NpcHeartEvent { get; private set; }

    public int PhoneCall { get; private set; }

    public int FriendshipPositiveTotal { get; private set; }

    public int FriendshipNegativeTotal { get; private set; }

    public int ItemPurchased { get; private set; }

    public long PurchaseSpending { get; private set; }

    public int ItemSold { get; private set; }

    public long SalesIncome { get; private set; }

    public long QuestMoneyRewards { get; private set; }

    public int FishCaughtAttempts { get; private set; }

    public int FishCaughtSuccessEvents { get; private set; }

    public int FishCaughtQuantity { get; private set; }

    public int ForageCollected { get; private set; }

    public int MuseumDonation { get; private set; }

    public int HoeOther { get; private set; }

    public int TrashCanSearch { get; private set; }

    public int SkillLevelUp { get; private set; }

    public int QuestsCompleted { get; private set; }

    public int QuestsFailed { get; private set; }

    public int Milestone { get; private set; }

    public int OutfitChanged { get; private set; }

    public int TvWatched { get; private set; }

    public int HomeDecoration { get; private set; }

    public int CalendarViewed { get; private set; }

    public int PlantingCount => CropPlanting + GrassPlanting;

    public int TreeCount => TreePlanting + TreeChopped;

    public int AnimalCareCount => AnimalPetted + AnimalProduceCollected;

    public int FieldCareCount => HoeTillage + CropWatering + CropFertilizing;

    public int CraftingCookingCount => ArtisanGoodsHarvest + ItemCrafted + ItemCooked;

    public int DiggingTrashCount => HoeOther + TrashCanSearch;

    public static SeasonMemoryMetrics From(IEnumerable<DailyMemoryEvent> events)
    {
        SeasonMemoryMetrics metrics = new();
        foreach (DailyMemoryEvent ev in events)
        {
            metrics.Add(ev);
        }
        return metrics;
    }

    private void Add(DailyMemoryEvent ev)
    {
        switch (ev.EventType)
        {
            case "crop_planting":
                CropPlanting++;
                break;
            case "grass_planting":
                GrassPlanting++;
                break;
            case "tree_planting":
                TreePlanting++;
                break;
            case "crop_watering":
                CropWatering++;
                break;
            case "crop_fertilizing":
                CropFertilizing++;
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
            case "crop_harvest":
                CropHarvest++;
                CropHarvestQuantity += ev.Quantity;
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
                ArtisanGoodsHarvest++;
                break;
            case "item_crafted":
                ItemCrafted++;
                break;
            case "item_cooked":
                ItemCooked++;
                break;
            case "ore_mined":
                OreMined++;
                break;
            case "monster_defeated":
                MonsterDefeated++;
                UpdateMaxFloor(ev.FloorLevel);
                break;
            case "bomb_exploded":
                BombExploded++;
                break;
            case "player_fainted":
                UpdateMaxFloor(ev.FloorLevel);
                break;
            case "npc_dialogue":
                NpcDialogue++;
                break;
            case "npc_gift":
                NpcGift++;
                break;
            case "npc_heart_event":
                NpcHeartEvent++;
                break;
            case "phone_call":
                PhoneCall++;
                break;
            case "npc_friendship_changed":
                if (ev.FriendshipChange is > 0)
                {
                    FriendshipPositiveTotal += ev.FriendshipChange.Value;
                }
                else if (ev.FriendshipChange is < 0)
                {
                    FriendshipNegativeTotal += -ev.FriendshipChange.Value;
                }
                break;
            case "item_purchased":
                ItemPurchased++;
                PurchaseSpending += ev.TotalPrice ?? 0;
                break;
            case "item_sold":
                ItemSold++;
                SalesIncome += ev.TotalPrice ?? 0;
                break;
            case "quest_event":
                if (ev.QuestStatus == "completed")
                {
                    QuestsCompleted++;
                    foreach (DailyMemoryReward reward in ev.Rewards)
                    {
                        if (reward.RewardType == "money")
                        {
                            QuestMoneyRewards += reward.Quantity;
                        }
                    }
                }
                else if (ev.QuestStatus == "failed")
                {
                    QuestsFailed++;
                }
                break;
            case "fish_caught":
                FishCaughtAttempts++;
                if (ev.Category == "success")
                {
                    FishCaughtSuccessEvents++;
                    FishCaughtQuantity += ev.Quantity;
                }
                break;
            case "forage_collected":
                ForageCollected++;
                break;
            case "museum_donation_event":
                MuseumDonation++;
                break;
            case "trash_can_search":
                TrashCanSearch++;
                break;
            case "skill_level_up":
                SkillLevelUp++;
                break;
            case "milestone_event":
                Milestone++;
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
        }
    }

    private void UpdateMaxFloor(int? floorLevel)
    {
        if (floorLevel is int floor && floor > MaxFloorLevel)
        {
            MaxFloorLevel = floor;
        }
    }
}
