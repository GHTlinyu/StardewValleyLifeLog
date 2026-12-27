# Data/Repositories

数据仓储模块：负责数据的读写操作。

## 文件

- `GameEventRepository.cs`：通用事件表 `game_events` 的仓储。`Insert(GameEvent, IMonitor)` 插入一条通用事件并返回新生成的 `game_events.id`，失败返回 `0`。
- `NpcDialogueEventDetailRepository.cs`：NPC 对话事件详情表 `npc_dialogue_event_details` 的仓储。`Insert(NpcDialogueEventDetail, IMonitor)` 插入一条对话详情并返回新生成的 `npc_dialogue_event_details.id`，失败返回 `0`。
- `HoeDiggingEventDetailRepository.cs`：锄头挖掘事件详情表 `hoe_digging_event_details` 的仓储。`Insert(HoeDiggingEventDetail, IMonitor)` 插入一条挖掘详情并返回新生成的 `hoe_digging_event_details.id`，失败返回 `0`。
- `HoeDiggingEventDropRepository.cs`：锄头挖掘物品掉落表 `hoe_digging_event_drops` 的仓储。`Insert(HoeDiggingEventDrop, IMonitor)` 插入一条掉落记录并返回新生成的 `hoe_digging_event_drops.id`，失败返回 `0`。
- `ItemPurchasedEventDetailRepository.cs`：物品购买事件详情表 `item_purchased_event_details` 的仓储。`Insert(ItemPurchasedEventDetail, IMonitor)` 插入一条购买详情并返回新生成的 `item_purchased_event_details.id`，失败返回 `0`。
- `ItemSoldEventDetailRepository.cs`：物品出售事件详情表 `item_sold_event_details` 的仓储。`Insert(ItemSoldEventDetail, IMonitor)` 插入一条出售详情并返回新生成的 `item_sold_event_details.id`，失败返回 `0`；`ShopId` / `ShopName` 为 `null` 时写入 `NULL`。
- `TrashCanSearchEventDetailRepository.cs`：翻垃圾桶事件详情表 `trash_can_search_event_details` 的仓储。`Insert(TrashCanSearchEventDetail, IMonitor)` 插入一条翻垃圾桶详情并返回新生成的 `trash_can_search_event_details.id`，失败返回 `0`；可空字段为 `null` 时写入 `NULL`。
- `CropPlantingEventDetailRepository.cs`：种植事件详情表 `crop_planting_event_details` 的仓储。`Insert(CropPlantingEventDetail, IMonitor)` 插入一条种植详情并返回新生成的 `crop_planting_event_details.id`，失败返回 `0`。
- `CropWateringEventDetailRepository.cs`：农作物浇水事件详情表 `crop_watering_event_details` 的仓储。`Insert(CropWateringEventDetail, IMonitor)` 插入一条浇水详情并返回新生成的 `crop_watering_event_details.id`，失败返回 `0`；可空字段为 `null` 时写入 `NULL`。
- `CropFertilizingEventDetailRepository.cs`：农作物施肥事件详情表 `crop_fertilizing_event_details` 的仓储。`Insert(CropFertilizingEventDetail, IMonitor)` 插入一条施肥详情并返回新生成的 `crop_fertilizing_event_details.id`，失败返回 `0`；可空字段为 `null` 时写入 `NULL`。
- `TreePlantingEventDetailRepository.cs`：树苗种植事件详情表 `tree_planting_event_details` 的仓储。`Insert(TreePlantingEventDetail, IMonitor)` 插入一条树苗种植详情并返回新生成的 `tree_planting_event_details.id`，失败返回 `0`。
- `GrassPlantingEventDetailRepository.cs`：草籽种植事件详情表 `grass_planting_event_details` 的仓储。`Insert(GrassPlantingEventDetail, IMonitor)` 插入一条草籽种植详情并返回新生成的 `grass_planting_event_details.id`，失败返回 `0`。
- `CropHarvestEventDetailRepository.cs`：农作物收获事件详情表 `crop_harvest_event_details` 的仓储。`Insert(CropHarvestEventDetail, IMonitor)` 插入一条农作物收获详情并返回新生成的 `crop_harvest_event_details.id`，失败返回 `0`。
- `FishCaughtEventDetailRepository.cs`：钓鱼事件详情表 `fish_caught_event_details` 的仓储。`Insert(FishCaughtEventDetail, IMonitor)` 插入一条钓鱼详情并返回新生成的 `fish_caught_event_details.id`，失败返回 `0`；可空字段为 `null` 时写入 `NULL`。
- `FishCaughtEventTreasureRepository.cs`：钓鱼宝箱物品表 `fish_caught_event_treasures` 的仓储。`Insert(FishCaughtEventTreasure, IMonitor)` 插入一条宝箱物品并返回新生成的 `fish_caught_event_treasures.id`，失败返回 `0`。
- `ForageCollectedEventDetailRepository.cs`：采集事件详情表 `forage_collected_event_details` 的仓储。`Insert(ForageCollectedEventDetail, IMonitor)` 插入一条采集详情并返回新生成的 `forage_collected_event_details.id`，失败返回 `0`。
- `TreeChoppedEventDetailRepository.cs`：伐木事件详情表 `tree_chopped_event_details` 的仓储。`Insert(TreeChoppedEventDetail, IMonitor)` 插入一条伐木详情并返回新生成的 `tree_chopped_event_details.id`，失败返回 `0`。
- `TreeChoppedEventDropRepository.cs`：伐木物品掉落表 `tree_chopped_event_drops` 的仓储。`Insert(TreeChoppedEventDrop, IMonitor)` 插入一条掉落记录并返回新生成的 `tree_chopped_event_drops.id`，失败返回 `0`。
- `OreMinedEventDetailRepository.cs`：挖矿事件详情表 `ore_mined_event_details` 的仓储。`Insert(OreMinedEventDetail, IMonitor)` 插入一条挖矿详情并返回新生成的 `ore_mined_event_details.id`，失败返回 `0`。
- `OreMinedEventDropRepository.cs`：挖矿物品掉落表 `ore_mined_event_drops` 的仓储。`Insert(OreMinedEventDrop, IMonitor)` 插入一条掉落记录并返回新生成的 `ore_mined_event_drops.id`，失败返回 `0`。
- `MuseumDonationEventDetailRepository.cs`：博物馆捐赠事件详情表 `museum_donation_event_details` 的仓储。`Insert(MuseumDonationEventDetail, IMonitor)` 插入一条捐赠详情并返回新生成的 `museum_donation_event_details.id`，失败返回 `0`。
- `MuseumDonationEventRewardRepository.cs`：博物馆捐赠奖励表 `museum_donation_event_reward` 的仓储。`Insert(MuseumDonationEventReward, IMonitor)` 插入一条奖励记录并返回新生成的 `museum_donation_event_reward.id`，失败返回 `0`；可空字段为 `null` 时写入 `NULL`。
- `QuestEventDetailRepository.cs`：任务事件详情表 `quest_event_details` 的仓储。`Insert(QuestEventDetail, IMonitor)` 插入一条任务详情并返回新生成的 `quest_event_details.id`，失败返回 `0`；可空字段为 `null` 时写入 `NULL`。
- `QuestEventRewardRepository.cs`：任务奖励表 `quest_event_rewards` 的仓储。`Insert(QuestEventReward, IMonitor)` 插入一条任务奖励记录并返回新生成的 `quest_event_rewards.id`，失败返回 `0`；可空字段为 `null` 时写入 `NULL`。
- `ItemCraftedEventDetailRepository.cs`：手工制作事件详情表 `item_crafted_event_details` 的仓储。`Insert(ItemCraftedEventDetail, IMonitor)` 插入一条手工制作详情并返回新生成的 `item_crafted_event_details.id`，失败返回 `0`。
- `ItemCookedEventDetailRepository.cs`：烹饪事件详情表 `item_cooked_event_details` 的仓储。`Insert(ItemCookedEventDetail, IMonitor)` 插入一条烹饪详情并返回新生成的 `item_cooked_event_details.id`，失败返回 `0`。
- `MonsterDefeatedEventDetailRepository.cs`：怪物击败事件详情表 `monster_defeated_event_details` 的仓储。`Insert(MonsterDefeatedEventDetail, IMonitor)` 插入一条怪物击败详情并返回新生成的 `monster_defeated_event_details.id`，失败返回 `0`；可空字段为 `null` 时写入 `NULL`。
- `MonsterDefeatedEventDropRepository.cs`：怪物击败掉落表 `monster_defeated_event_drops` 的仓储。`Insert(MonsterDefeatedEventDrop, IMonitor)` 插入一条掉落记录并返回新生成的 `monster_defeated_event_drops.id`，失败返回 `0`。
- `PlayerFaintedEventDetailRepository.cs`：玩家晕倒/击倒事件详情表 `player_fainted_event_details` 的仓储。`Insert(PlayerFaintedEventDetail, IMonitor)` 插入一条玩家晕倒/击倒详情并返回新生成的 `player_fainted_event_details.id`，失败返回 `0`；可空字段为 `null` 时写入 `NULL`。
- `PlayerFaintedEventLostItemRepository.cs`：玩家晕倒/击倒损失物品表 `player_fainted_event_lost_items` 的仓储。`Insert(PlayerFaintedEventLostItem, IMonitor)` 插入一条损失记录并返回新生成的 `player_fainted_event_lost_items.id`，失败返回 `0`。
- `MilestoneEventDetailRepository.cs`：里程碑事件详情表 `milestone_event_details` 的仓储。`Insert(MilestoneEventDetail, IMonitor)` 插入一条里程碑详情并返回新生成的 `milestone_event_details.id`，失败返回 `0`；可空字段为 `null` 时写入 `NULL`。
- `MilestoneEventRewardRepository.cs`：里程碑奖励表 `milestone_event_rewards` 的仓储。`Insert(MilestoneEventReward, IMonitor)` 插入一条里程碑奖励记录并返回新生成的 `milestone_event_rewards.id`，失败返回 `0`。
- `ArtisanGoodsHarvestEventDetailRepository.cs`：手工制品收获事件详情表 `artisan_goods_harvest_event_details` 的仓储。`Insert(ArtisanGoodsHarvestEventDetail, IMonitor)` 插入一条手工制品收获详情并返回新生成的 `artisan_goods_harvest_event_details.id`，失败返回 `0`。
- `AnimalPettedEventDetailRepository.cs`：家畜摸摸事件详情表 `animal_petted_event_details` 的仓储。`Insert(AnimalPettedEventDetail, IMonitor)` 插入一条家畜摸摸详情并返回新生成的 `animal_petted_event_details.id`，失败返回 `0`。
- `AnimalProduceCollectedEventDetailRepository.cs`：家畜产物收集事件详情表 `animal_produce_collected_event_details` 的仓储。`Insert(AnimalProduceCollectedEventDetail, IMonitor)` 插入一条家畜产物收集详情并返回新生成的 `animal_produce_collected_event_details.id`，失败返回 `0`；可空字段为 `null` 时写入 `NULL`。
- `SkillLevelUpEventDetailRepository.cs`：玩家技能升级事件详情表 `skill_level_up_event_details` 的仓储。`Insert(SkillLevelUpEventDetail, IMonitor)` 插入一条技能升级详情并返回新生成的 `skill_level_up_event_details.id`，失败返回 `0`；可空字段为 `null` 时写入 `NULL`。
- `BombExplosionEventDetailRepository.cs`：炸弹爆炸事件详情表 `bomb_explosion_event_details` 的仓储。`Insert(BombExplosionEventDetail, IMonitor)` 插入一条爆炸详情并返回新生成的 `bomb_explosion_event_details.id`，失败返回 `0`。
- `BombExplosionEventDestroyedObjectRepository.cs`：炸弹爆炸被摧毁物表 `bomb_explosion_event_destroyed_objects` 的仓储。`Insert(BombExplosionEventDestroyedObject, IMonitor)` 插入一条被摧毁物记录并返回新生成的 `bomb_explosion_event_destroyed_objects.id`，失败返回 `0`。
- `BombExplosionEventDropRepository.cs`：炸弹爆炸掉落表 `bomb_explosion_event_drops` 的仓储。`Insert(BombExplosionEventDrop, IMonitor)` 插入一条掉落记录并返回新生成的 `bomb_explosion_event_drops.id`，失败返回 `0`。
- `NpcGiftEventDetailRepository.cs`：NPC 送礼事件详情表 `npc_gift_event_details` 的仓储。`Insert(NpcGiftEventDetail, IMonitor)` 插入一条送礼详情并返回新生成的 `npc_gift_event_details.id`，失败返回 `0`；`ResponseText` 为 `null` 时写入 `NULL`。
- `NpcFriendshipChangedEventDetailRepository.cs`：NPC 好感度变化事件详情表 `npc_friendship_changed_event_details` 的仓储。`Insert(NpcFriendshipChangedEventDetail, IMonitor)` 插入一条好感度变化详情并返回新生成的 `npc_friendship_changed_event_details.id`，失败返回 `0`。
- `NpcHeartEventDetailRepository.cs`：NPC 红心事件详情表 `npc_heart_event_details` 的仓储。`Insert(NpcHeartEventDetail, IMonitor)` 插入一条红心事件详情并返回新生成的 `npc_heart_event_details.id`，失败返回 `0`；多 NPC 群组事件由服务逐条插入。
- `PlayerOutfitChangedEventDetailRepository.cs`：玩家穿搭事件详情表 `player_outfit_changed_event_details` 的仓储。`Insert(PlayerOutfitChangedEventDetail, IMonitor)` 插入一条玩家穿搭详情并返回新生成的 `player_outfit_changed_event_details.id`，失败返回 `0`；可空字段为 `null` 时写入 `NULL`。
- `TvWatchedEventDetailRepository.cs`：看电视事件详情表 `tv_watched_event_details` 的仓储。`Insert(TvWatchedEventDetail, IMonitor)` 插入一条看电视详情并返回新生成的 `tv_watched_event_details.id`，失败返回 `0`。
- `HomeDecorationEventDetailRepository.cs`：装修事件详情表 `home_decoration_event_details` 的仓储。`Insert(HomeDecorationEventDetail, IMonitor)` 插入一条装修详情并返回新生成的 `home_decoration_event_details.id`，失败返回 `0`。
- `PhoneCallEventDetailRepository.cs`：通电话事件详情表 `phone_call_event_details` 的仓储。`Insert(PhoneCallEventDetail, IMonitor)` 插入一条通电话详情并返回新生成的 `phone_call_event_details.id`，失败返回 `0`；可空字段为 `null` 时写入 `NULL`。

## 错误处理

- 上述 `Insert` 方法均在内部捕获异常，使用传入的 `IMonitor` 记录带上下文的错误日志（`LogLevel.Error`），不向调用方抛出异常，避免导致游戏崩溃。
- 通用事件、事件详情与掉落记录分别独立插入，不要求放在同一事务中。
