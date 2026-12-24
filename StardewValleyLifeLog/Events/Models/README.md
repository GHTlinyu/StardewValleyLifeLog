# Events/Models

事件模型模块：定义需要记录的游戏事件数据结构。

## 文件

- `GameEvent.cs`：游戏事件模型 `GameEvent`，对应数据库 `game_events` 表（建表定义见 `Data/Tables/GameEventTable.cs`），属性与字段一一对应：`Id`→`id`、`EventType`→`event_type`、`Category`→`category`、`SaveId`→`save_id`、`GameDay`→`game_day`、`GameTime`→`game_time`、`OccurredAt`→`occurred_at`、`WhichFarm`→`which_farm`、`LocationName`→`location_name`、`TileX`→`tile_x`、`TileY`→`tile_y`；其中 `LocationName`、`TileX`、`TileY` 可为 `null`。
- `NpcDialogueEventArgs.cs`：NPC 对话事件数据 `NpcDialogueEventArgs`，保存无法映射到 `GameEvent` 的 `NpcName`（NPC 内部名称）、`NpcDisplayName`（显示名称）与 `DialogueText`（对话内容），由 `NpcDialoguePatches` 创建并传给 `NpcDialogueEventListener`。
- `HoeDiggingEventArgs.cs`：锄头挖掘事件数据 `HoeDiggingEventArgs`，保存 `Category`（行为分类：`tillage`、`artifact_spot`、`wild_digging`、`empty_dig`）、`HoeLevel`（锄头升级等级 0~4）、`StaminaCost`（本次实际扣除的体力值）、`IsCharged`（是否蓄力）与 `Drops`（挖掘物品掉落列表，元素为 `HoeDiggingDropEventArgs`），由 `HoeDiggingPatches` 创建并传给 `HoeDiggingEventListener`。
- `HoeDiggingDropEventArgs.cs`：锄头挖掘物品掉落数据 `HoeDiggingDropEventArgs`，保存 `ItemId`（`QualifiedItemId`）、`ItemName`（显示名称）、`Quantity`（数量）与 `Quality`（游戏原始品质整数）。
- `ItemPurchasedEventArgs.cs`：物品购买事件数据 `ItemPurchasedEventArgs`，保存 `ItemId`、`ItemName`、`Quantity`、`Quality`、`UnitPrice`（实际单价）、`TotalPrice`（实际总价）、`ShopId`、`ShopName`，由购买补丁创建并传给 `ItemPurchasedEventListener`；建筑与动物的 `ItemId` 分别使用建筑类型 ID 与动物类型 ID。
- `ItemSoldEventArgs.cs`：物品出售事件数据 `ItemSoldEventArgs`，保存 `ItemId`、`ItemName`、`Quantity`、`Quality`、`UnitPrice`、`TotalPrice`、`Channel`（`shop` / `shipping_bin`）与 `ShopId` / `ShopName`（出货箱出售时为 `null`），由出售补丁创建并传给 `ItemSoldEventListener`。
- `TrashCanSearchEventArgs.cs`：翻垃圾桶事件数据 `TrashCanSearchEventArgs`，保存 `TrashCanId`、`ItemId` / `ItemName`（未找到物品时为 `null`）、`Quantity` / `Quality`（未找到物品时为 0）、`IsMegaSuccess`、`IsDoubleMegaSuccess`、`WitnessNpcId` / `WitnessNpcName`（无目击者时为 `null`）、`FriendshipChange`（无目击者时为 `null`）与垃圾桶瓦片坐标 `TileX` / `TileY`，由 `TrashCanSearchPatches` 创建并传给 `TrashCanSearchEventListener`。
- `CropPlantingEventArgs.cs`：种植事件数据 `CropPlantingEventArgs`，保存 `SeedId`（实际使用的种子 `QualifiedItemId`，混合种子保留原种子 ID）、`SeedName`（种子显示名称）、`IsGardenPot`（是否种在花盆中）与种植瓦片坐标 `TileX` / `TileY`，由 `CropPlantingPatches` 创建并传给 `CropPlantingEventListener`。
- `TreePlantingEventArgs.cs`：树苗种植事件数据 `TreePlantingEventArgs`，保存 `ItemId`（实际使用的树苗 `QualifiedItemId`）、`ItemName`（树苗显示名称）、`IsGardenPot`（是否种在花盆中）与种植瓦片坐标 `TileX` / `TileY`，由 `TreePlantingPatches` 与 `GardenPotTreePlantingPatches` 创建并传给 `TreePlantingEventListener`。
- `GrassPlantingEventArgs.cs`：草籽种植事件数据 `GrassPlantingEventArgs`，保存 `ItemId`（实际使用的草籽 `QualifiedItemId`）、`ItemName`（草籽显示名称）与放置瓦片坐标 `TileX` / `TileY`，由 `GrassPlantingPatches` 创建并传给 `GrassPlantingEventListener`。
- `CropHarvestEventArgs.cs`：农作物收获事件数据 `CropHarvestEventArgs`，保存 `HarvestType`（收获类型：`crop`、`fruit`、`mushroom`、`hay`、`fiber`）、`ItemId`（实际获得物品 `QualifiedItemId`）、`ItemName`（物品显示名称）、`Quantity`（本次实际获得数量）、`Quality`（游戏原始品质整数）与收获瓦片坐标 `TileX` / `TileY`，由各收获补丁创建并传给 `CropHarvestEventListener`。
- `FishCaughtEventArgs.cs`：钓鱼事件数据 `FishCaughtEventArgs`，保存 `Category`（结果分类：`success`、`escaped`、`failed`）、`ItemId` / `ItemName`（失败或逃脱时为 `null`）、`Quantity` / `Quality`（失败或逃脱时为 0）、`FishSize`（鱼的尺寸，单位为厘米；非鱼类、失败或逃脱时为 `null`）、`IsPerfect`、`HasTreasure`、`DurationSeconds`（从抛竿到成功钓起的耗时秒数；失败或逃脱时为 `null`）与 `Treasures`（宝箱内物品列表，元素为 `FishCaughtTreasureEventArgs`），由钓鱼补丁创建并传给 `FishCaughtEventListener`。
- `FishCaughtTreasureEventArgs.cs`：钓鱼宝箱物品数据 `FishCaughtTreasureEventArgs`，保存 `ItemId`（`QualifiedItemId`）、`ItemName`（显示名称）、`Quantity`（同物品同品质合并数量）与 `Quality`（游戏实际品质，没有品质时为 0）。
- `ForageCollectedEventArgs.cs`：采集事件数据 `ForageCollectedEventArgs`，保存 `ItemId`（实际获得物品 `QualifiedItemId`）、`ItemName`（显示名称）、`Quantity`（本次实际获得数量）与 `Quality`（游戏原始品质整数），由采集补丁创建并传给 `ForageCollectedEventListener`。
- `TreeChoppedEventArgs.cs`：伐木事件数据 `TreeChoppedEventArgs`，保存 `Category`（行为分类：`tree`、`stump`、`sapling`、`fruit_tree`、`log`、`moss`、`twig`）、`TreeType`（树木类型中文名称）与 `Drops`（本次砍伐实际获得的掉落列表，元素为 `TreeChoppedDropEventArgs`），由伐木补丁创建并传给 `TreeChoppedEventListener`。
- `TreeChoppedDropEventArgs.cs`：伐木物品掉落数据 `TreeChoppedDropEventArgs`，保存 `ItemId`（实际获得物品 `QualifiedItemId`）、`ItemName`（显示名称）、`Quantity`（同物品同品质合并数量）与 `Quality`（游戏原始品质整数；没有品质时为 0）。
- `OreMinedEventArgs.cs`：挖矿事件数据 `OreMinedEventArgs`，保存 `Category`（节点分类：`stone`、`ore`、`coal`、`gem`、`geode`、`mystic`、`boulder`）、`StoneId`（矿石节点游戏原始 ID）、`StoneType`（节点中文名称）、`PickaxeLevel`（镐子升级等级 0~4）与 `Drops`（本次击碎实际获得的掉落列表，元素为 `OreMinedDropEventArgs`），由挖矿补丁创建并传给 `OreMinedEventListener`。
- `OreMinedDropEventArgs.cs`：挖矿物品掉落数据 `OreMinedDropEventArgs`，保存 `ItemId`（实际获得物品 `QualifiedItemId`）、`ItemName`（显示名称）、`Quantity`（同物品同品质合并数量）与 `Quality`（游戏原始品质整数；没有品质时为 0）。
- `MuseumDonationEventArgs.cs`：博物馆捐赠事件数据 `MuseumDonationEventArgs`，保存捐赠物品的 `ItemId`（`QualifiedItemId`）、`ItemName`（显示名称）与本次捐赠触发/解锁的 `Rewards`（奖励列表，元素为 `MuseumDonationRewardEventArgs`），由 `MuseumDonationPatches` 创建并传给 `MuseumDonationEventListener`。
- `MuseumDonationRewardEventArgs.cs`：博物馆捐赠奖励数据 `MuseumDonationRewardEventArgs`，保存 `RewardId`（`Data/MuseumRewards` 奖励 ID）、`RewardItemId` / `RewardItemName`（奖励物品 `QualifiedItemId` 与显示名称；非物品奖励为 `null`）与 `Quantity`（奖励物品数量；非物品奖励为 0）。
