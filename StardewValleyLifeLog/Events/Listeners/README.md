# Events/Listeners

事件监听器模块：负责订阅 SMAPI / 游戏事件，并将需要记录的事件交给事件服务处理。

- 所有事件仅在单人游戏中记录；多人联机（`Context.IsMultiplayer` 为 `true`）时监听器直接忽略事件。

## 文件

### `NpcDialogueEventListener.cs`

- **监听事件源**：`NpcDialoguePatches.NpcDialogueShown`
- **概要**：监听 NPC 对话事件，记录对话对象与对话内容。

### `HoeDiggingEventListener.cs`

- **监听事件源**：`HoeDiggingPatches.HoeDiggingCompleted`
- **概要**：监听锄头挖掘事件，记录挖掘行为分类、锄头等级、消耗体力、是否蓄力与物品掉落。

### `ItemPurchasedEventListener.cs`

- **监听事件源**：`ShopPurchasePatches.ItemPurchased`、`CarpenterPurchasePatches.ItemPurchased`、`AnimalPurchasePatches.ItemPurchased`
- **概要**：监听物品购买事件（商店购买、建筑购买、动物购买），记录购买物品、数量、品质、价格与商店信息。

### `ItemSoldEventListener.cs`

- **监听事件源**：`ShopSellPatches.ItemSold`、`ShippingSellPatches.ItemSold`
- **概要**：监听物品出售事件（商店出售、出货箱次日结算），记录出售物品、数量、品质、价格与交易渠道信息。

### `TrashCanSearchEventListener.cs`

- **监听事件源**：`TrashCanSearchPatches.TrashCanSearched`
- **概要**：监听翻垃圾桶事件，记录垃圾桶、找到的物品、超级成功状态、目击 NPC、好感度变化与垃圾桶坐标。

### `CropPlantingEventListener.cs`

- **监听事件源**：`CropPlantingPatches.CropPlanted`
- **概要**：监听种植事件，记录实际使用的种子、是否种在花盆中与种植瓦片坐标。

### `CropWateringEventListener.cs`

- **监听事件源**：`CropWateringPatches.CropWatered`
- **概要**：监听农作物浇水事件，记录浇水瓦片上的作物、水壶等级、蓄力状态、体力消耗与是否花盆浇水。

### `CropFertilizingEventListener.cs`

- **监听事件源**：`CropFertilizingPatches.CropFertilized`
- **概要**：监听农作物施肥事件，记录实际使用的肥料、施肥瓦片上的作物与是否花盆施肥。

### `TreePlantingEventListener.cs`

- **监听事件源**：`TreePlantingPatches.TreePlanted`、`GardenPotTreePlantingPatches.TreePlanted`
- **概要**：监听树苗种植事件，记录种植的树苗与是否种在花盆中。

### `GrassPlantingEventListener.cs`

- **监听事件源**：`GrassPlantingPatches.GrassPlanted`
- **概要**：监听草籽种植事件，记录放置的草籽。

### `CropHarvestEventListener.cs`

- **监听事件源**：`CropHarvestPatches.CropHarvested`、`GiantCropHarvestPatches.CropHarvested`、`FruitTreeHarvestPatches.CropHarvested`、`TeaBushHarvestPatches.CropHarvested`、`MushroomHarvestPatches.CropHarvested`
- **概要**：监听农作物收获事件，记录农作物、果树、茶树与蘑菇的收获产物、数量、品质与收获瓦片坐标。

### `FishCaughtEventListener.cs`

- **监听事件源**：`FishingRodTickPatches.FishCaught`、`FishingRodDonePatches.FishCaught`、`FishingRodPullPatches.FishCaught`、`FishingRodTreasurePatches.FishCaught`
- **概要**：监听钓鱼事件，记录钓鱼成功、失败、鱼逃脱以及宝箱物品信息。

### `ForageCollectedEventListener.cs`

- **监听事件源**：`ForagePickupPatches.ForageCollected`、`WildBushForagePatches.ForageCollected`、`GrassHayHarvestPatches.ForageCollected`、`WeedFiberHarvestPatches.ForageCollected`
- **概要**：监听采集事件，记录采集获得的物品、数量与品质（来源含地面采集物、野生灌木野果、干草与纤维）。

### `TreeChoppedEventListener.cs`

- **监听事件源**：`TreeChopPatches.TreeChopped`、`TreeFallPatches.TreeChopped`、`FruitTreeChopPatches.TreeChopped`、`FruitTreeFallPatches.TreeChopped`、`ResourceClumpChopPatches.TreeChopped`、`TwigChopPatches.TreeChopped`
- **概要**：监听伐木事件，记录树木砍倒、树桩清除、树苗清除、果树砍伐、原木清除、苔藓削除与地面树枝清除及其实际掉落。

### `OreMinedEventListener.cs`

- **监听事件源**：`MiningPickaxePatches.OreMined`、`MiningClumpPatches.OreMined`
- **概要**：监听挖矿事件，记录矿石节点与资源块被镐子击碎时的节点信息、镐子等级及实际掉落。

### `MuseumDonationEventListener.cs`

- **监听事件源**：`MuseumDonationPatches.MuseumDonated`
- **概要**：监听博物馆捐赠事件，记录捐赠物品以及本次捐赠触发/解锁的奖励。

### `QuestEventListener.cs`

- **监听事件源**：`QuestCompletedPatches.QuestCompleted`、`SecretQuestCompletedPatches.QuestCompleted`、`SpecialOrderCompletedPatches.QuestCompleted`、`QuestExpiredPatches.QuestFailed`、`DailyQuestCancelledPatches.QuestFailed`、`SpecialOrderFailedPatches.QuestFailed`
- **概要**：监听单人游戏中的任务事件，记录任务完成与任务失败状态。

### `ItemCraftedEventListener.cs`

- **监听事件源**：`CraftingPageLeftClickPatches.ItemCrafted`、`CraftingPageRightClickPatches.ItemCrafted`
- **概要**：监听单人游戏中的手工制作事件，记录本地玩家通过背包或工作台实际制作的物品与数量。

### `ItemCookedEventListener.cs`

- **监听事件源**：`CookingPageLeftClickPatches.ItemCooked`、`CookingPageRightClickPatches.ItemCooked`
- **概要**：监听单人游戏中的烹饪事件，记录本地玩家通过厨房或便携炊具实际烹饪的物品与数量。

### `MonsterDefeatedEventListener.cs`

- **监听事件源**：`MonsterDefeatedPatches.MonsterDefeated`
- **概要**：监听单人游戏中的怪物击败事件，记录被击败的怪物、地点层数、武器与实际掉落物。

### `PlayerFaintedEventListener.cs`

- **监听事件源**：`PassOutPatches.PlayerPassedOut`、`KnockedOutPatches.PlayerKnockedOut`、`PlayerMoneyChangedPatches.MoneyChanged`、`DeathLossSettledPatches.DeathLossSettled`、`DayStarted`、`SaveLoaded`
- **概要**：监听单人游戏中的玩家晕倒与被击倒事件，记录触发时的分类、层数、怪物来源、体力与生命值，并在实际损失结算后记录损失物品与金币。

### `MilestoneEventListener.cs`

- **监听事件源**：`BundleCompletedPatches.BundleCompleted`、`AreaCompletedPatches.AreaCompleted`、`JojaMembershipPatches.JojaMembershipPurchased`、`JojaProjectPatches.JojaProjectPurchased`、`JojaMovieTheaterPatches.JojaMovieTheaterPurchased`
- **概要**：监听单人游戏中的社区中心贡献与 Joja 会员里程碑事件，记录贡献包完成、区域完成、社区中心完成以及 Joja 会员、社区发展项目和电影院购买。

### `ArtisanGoodsHarvestEventListener.cs`

- **监听事件源**：`MachineHarvestPatches.ArtisanGoodsHarvested`、`CrabPotHarvestPatches.ArtisanGoodsHarvested`、`WoodChipperHarvestPatches.ArtisanGoodsHarvested`、`FishPondHarvestPatches.ArtisanGoodsHarvested`
- **概要**：监听单人游戏中的手工制品收获事件，记录本地玩家从机器、蟹笼、碎木机与鱼塘中实际收取的加工物品及来源机器。

### `AnimalPettedEventListener.cs`

- **监听事件源**：`FarmAnimalPettedPatches.AnimalPetted`、`PetPettedPatches.AnimalPetted`
- **概要**：监听单人游戏中的家畜摸摸事件，记录本地玩家每日首次成功摸摸的家畜与宠物及其好感度变化。

### `AnimalProduceCollectedEventListener.cs`

- **监听事件源**：`MilkPailHarvestPatches.AnimalProduceCollected`、`ShearsHarvestPatches.AnimalProduceCollected`、`AnimalProduceGroundPatches.AnimalProduceCollected`、`AutoGrabberHarvestPatches.AnimalProduceCollected`
- **概要**：监听单人游戏中的家畜产物收集事件，记录本地玩家通过工具收取、拾取地面过夜产物或松露、或从自动采集器箱子取出物品所获得的产物。

### `SkillLevelUpEventListener.cs`

- **监听事件源**：`SkillLevelUpPatches.SkillLevelUp`
- **概要**：监听单人游戏中的玩家技能升级事件，记录本地玩家确认升级或选择职业后的技能等级变化与职业信息。

### `BombExplodedEventListener.cs`

- **监听事件源**：`BombExplosionPatches.BombExploded`
- **概要**：监听单人游戏中本地玩家放置的炸弹爆炸事件，记录炸弹类型、被摧毁物与实际掉落物品。

### `NpcGiftEventListener.cs`

- **监听事件源**：`NpcGiftPatches.NpcGiftGiven`、`NpcSpecialGiftPatches.NpcGiftGiven`
- **概要**：监听单人游戏中本地玩家向 NPC 送礼的事件，记录送礼 NPC、礼物信息、NPC 喜好反应与回应文本。

### `NpcFriendshipChangedEventListener.cs`

- **监听事件源**：`NpcFriendshipChangePatches.NpcFriendshipChanged`
- **概要**：监听单人游戏中的 NPC 好感度变化事件，记录好感度变化前后的点数、实际变化值与变化来源。

### `NpcHeartEventEventListener.cs`

- **监听事件源**：`NpcHeartEventPatches.NpcHeartEventStarted`
- **概要**：监听单人游戏中本地玩家触发的 NPC 红心事件，记录参与 NPC 及其好感度门槛点数与对应心级。

### `PlayerOutfitChangedEventListener.cs`

- **监听事件源**：`PlayerOutfitChangedPatches.PlayerOutfitChanged`
- **概要**：监听单人游戏中本地玩家的装备槽变化，记录穿搭部位分类以及新装备物品与被替换或脱下的旧物品。

### `TvWatchedEventListener.cs`

- **监听事件源**：`TvWatchedPatches.TvWatched`
- **概要**：监听单人游戏中本地玩家选择电视节目的事件，记录观看的电视节目。

### `HomeDecorationEventListener.cs`

- **监听事件源**：`HomeDecorationPatches.HomeDecorationPlaced`
- **概要**：监听单人游戏中本地玩家在室内放置家具、壁纸或地板的事件，记录装修分类与放置的装饰品。

### `PhoneCallEventListener.cs`

- **监听事件源**：`PhoneCallPatches.PhoneCallOccurred`
- **概要**：监听单人游戏中本地玩家完成电话外拨或接听来电的事件，记录通话方向、电话对象与通话事项。

### `CalendarViewedEventListener.cs`

- **监听事件源**：`CalendarViewedPatches.CalendarViewed`
- **概要**：监听单人游戏中本地玩家打开日历的事件，记录打开日历的来源（镇上公告栏日历或日历家具）。
