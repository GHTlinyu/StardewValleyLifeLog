# Events/HarmonyPatches

Harmony 补丁模块：当 SMAPI 没有提供所需 API/事件、无法从 SMAPI 获取数据时，通过 Harmony 对游戏方法打补丁以获取数据或事件。

## 约定

- 优先使用 SMAPI 提供的事件/API 获取数据；只有 SMAPI 无法提供时，才在此新增补丁。
- 补丁文件以 `Patches` 结尾（如 `XxxPatches.cs`）。
- `[HarmonyPatch]` 目标特性必须标注在补丁类上（不能只标在补丁方法上），否则 SMAPI 自带的 Harmony `PatchAll` 不会处理该类，补丁不会生效。
- 每个 `Patches` 类只对外暴露一个事件方法，该事件方法在 `Events/Listeners/` 模块中的监听器里使用。
- 每个 `Patches` 类保持独立，不调用其他补丁类的方法；如需复用的方法使用处较多，可提取为工具方法放到 `Events/Utils/` 模块下。

## 文件

### `NpcDialoguePatches.cs`

- **所属事件**：NPC 对话事件（`npc_dialogue`）
- **概要**：在 `Game1.drawDialogue(NPC)` 执行后检查当前 `DialogueBox`，获取对话对象与当前显示的对话内容。
- **对外暴露的事件方法**：`NpcDialogueShown`（`EventHandler<NpcDialogueEventArgs>`），由 `NpcDialogueEventListener` 订阅。
- **需要注意的事项**：
  - 对话内容取 `Dialogue.getCurrentDialogue()`，多轮对话每次只输出当前这一条。
  - 仅在 `speaker.CurrentDialogue` 非空、当前菜单为 `DialogueBox`、对话未结束且对话文本非空白时触发。
  - 对话对象显示名称优先取 `speaker.displayName`，为空时回退为 `speaker.Name`。

### `HoeDiggingPatches.cs`

- **所属事件**：锄头挖掘事件（`hoe_digging`）
- **概要**：在 `Hoe.DoFunction(GameLocation, int, int, int, Farmer)` 前后对比快照，判定行为分类、计算实际体力消耗并收集物品掉落。
- **对外暴露的事件方法**：`HoeDiggingCompleted`（`EventHandler<HoeDiggingEventArgs>`），由 `HoeDiggingEventListener` 订阅。
- **需要注意的事项**：
  - 仅处理本地玩家 `Game1.player` 的挖掘，非本地玩家跳过。
  - Prefix 记录体力、蓄力状态（`Farmer.toolPower`）、工具位置周围 ±6 格（覆盖蓄力最大范围）的对象与地形特征快照、当前地图掉落列表数量。
  - 行为分类优先级：`artifact_spot`（`(O)590` 或 `(O)SeedSpot` 对象被移除）> `tillage`（新增 `HoeDirt` 且地点可播种，即 `Location.GetData()?.CanPlantHere ?? Location.IsFarm` 为 `true`）> `wild_digging`（地点不可播种且出现新增 `HoeDirt` 或对象/地形特征被移除或变化，包含不可种植地点锄出 `HoeDirt`）> `empty_dig`（其他未改变地形的情况）。
  - 消耗体力取 Prefix 与 Postfix 的 `Stamina` 实际差值（保留两位小数）；`IsCharged` 取 `toolPower > 0`。
  - 收集本次新增的物品 `Debris`，`ItemId` 取 `QualifiedItemId`，`ItemName` 取 `DisplayName`（`Debris` 无 `Item` 对象时通过 `ItemRegistry.Create` 获取显示名称），按物品 ID 与品质合并数量。

### `ShopPurchasePatches.cs`

- **所属事件**：物品购买事件（`item_purchased`，商店购买）
- **概要**：在 `ShopMenu.tryToPurchaseItem(ISalable, ISalable, int, int, int)` 前后根据金币差值获取商店购买结果。
- **对外暴露的事件方法**：`ItemPurchased`（`EventHandler<ItemPurchasedEventArgs>`），由 `ItemPurchasedEventListener` 订阅。
- **需要注意的事项**：
  - 仅处理金币交易（`ShopMenu.currency == 0`），且跳过以物易物（`TradeItem` 非空）与免费商品（`Price <= 0`）。
  - 仅在金币实际减少时触发；数量为购买组数 × `item.Stack`，实际单价为实际总价 ÷ 数量，实际总价取实际金币支出。
  - 覆盖商店商品项（含回购、配方、工具/背包升级、帽子、武器、书籍等）。
  - 商店显示名称优先取商店所有者 NPC 的显示名称，找不到时回退为商店 ID。

### `CarpenterPurchasePatches.cs`

- **所属事件**：物品购买事件（`item_purchased`，建筑购买）
- **概要**：在 `CarpenterMenu.ConsumeResources()` 前后根据金币差值获取建筑建造/升级结果。
- **对外暴露的事件方法**：`ItemPurchased`（`EventHandler<ItemPurchasedEventArgs>`），由 `ItemPurchasedEventListener` 订阅。
- **需要注意的事项**：
  - 仅在 `Blueprint.BuildCost > 0` 且金币实际减少时记录，免费建筑不记录。
  - 同时覆盖建筑建造与建筑升级。
  - `item_id` 取建筑类型 ID（`Blueprint.Id`，非 `QualifiedItemId`），`item_name` 取 `Blueprint.DisplayName`，`quantity` 为 1，`quality` 为 0。
  - 单价与总价取实际金币支出；`shop_id` 固定为 `Carpenter`，`shop_name` 取 `Builder` 对应 NPC 的显示名称（找不到时回退为内部名称）。

### `AnimalPurchasePatches.cs`

- **所属事件**：物品购买事件（`item_purchased`，动物购买）
- **概要**：在 `PurchaseAnimalsMenu.textBoxEnter(TextBox)` 前后根据金币差值获取动物命名确认的购买结果。
- **对外暴露的事件方法**：`ItemPurchased`（`EventHandler<ItemPurchasedEventArgs>`），由 `ItemPurchasedEventListener` 订阅。
- **需要注意的事项**：
  - 仅在动物命名确认阶段（`namingAnimal` 为 `true`）、`priceOfAnimal > 0` 且金币实际减少时触发；取消、无效命名不触发。
  - `item_id` 取动物类型 ID（`FarmAnimal.type.Value`，非 `QualifiedItemId`），`item_name` 取动物类型显示名称（`FarmAnimal.displayType`），`quantity` 为 1，`quality` 为 0。
  - 单价与总价取实际金币支出；`shop_id` 固定为 `AnimalShop`，`shop_name` 取 Marnie 的显示名称。

### `ShopSellPatches.cs`

- **所属事件**：物品出售事件（`item_sold`，商店出售）
- **概要**：在 `ShopMenu.AddBuybackItem(ISalable, int, int)` 执行后获取商店出售结果。
- **对外暴露的事件方法**：`ItemSold`（`EventHandler<ItemSoldEventArgs>`），由 `ItemSoldEventListener` 订阅。
- **需要注意的事项**：
  - 仅处理金币交易（`ShopMenu.currency == 0`），且单价与数量大于 0 时触发。
  - 依赖商店出售时将物品加入回购列表的流程；覆盖左键整组出售与右键单个/半组出售。
  - `unit_price` 取商店实际出售单价，`total_price` 为单价 × 数量，`channel` 为 `shop`，`shop_id` / `shop_name` 取商店信息（显示名称规则同 `ShopPurchasePatches`）。

### `ShippingSellPatches.cs`

- **所属事件**：物品出售事件（`item_sold`，出货箱次日结算）
- **概要**：在 `ShippingMenu(IList<Item>)` 构造完成后读取本次实际出货的物品列表并触发出售事件。
- **对外暴露的事件方法**：`ItemSold`（`EventHandler<ItemSoldEventArgs>`），由 `ItemSoldEventListener` 订阅。
- **需要注意的事项**：
  - 事件在次日结算时触发，`GameEvent` 的其他字段取事件触发时的当前游戏状态。
  - 按物品 ID、品质、显示名称与实际单价分组并合并数量，每组合并项触发一条事件。
  - `unit_price` 取 `Item.sellToStorePrice(-1L)`，`total_price` 为单价 × 数量，`channel` 为 `shipping_bin`，`shop_id` / `shop_name` 为 `null`。

### `TrashCanSearchPatches.cs`

- **所属事件**：翻垃圾桶事件（`trash_can_search`）
- **概要**：在 `GameLocation.CheckGarbage(string, Vector2, Farmer, bool, bool, Action<string>)` 执行前后获取垃圾桶 ID、物品结果、超级成功状态、目击 NPC 与好感度变化。
- **对外暴露的事件方法**：`TrashCanSearched`（`EventHandler<TrashCanSearchEventArgs>`），由 `TrashCanSearchEventListener` 订阅。
- **需要注意的事项**：
  - 仅处理本地玩家 `Game1.player` 当天首次成功翻找；空 ID、已翻过的垃圾桶（`CheckedGarbage` 已包含）与 `CheckGarbage` 返回 `false` 时不触发。
  - Prefix 按游戏规则将旧数字垃圾桶 ID（`0`~`7`）归一化为命名 ID；通过 `TryGetGarbageItem` 获取本次物品结果（`item_id` / `item_name` 在未找到物品时为 `null`，`quantity` / `quality` 为 0），并读取 `IsMegaSuccess` / `IsDoubleMegaSuccess`。
  - 仅在 `reactNpcs` 为 `true` 时按游戏规则查找垃圾桶 7 格内第一个非马 NPC 作为目击者，并记录其翻找前的好感度点数；Postfix 根据翻找前后的好感度点数计算实际好感度变化值，未发现目击者时目击 NPC 字段与好感度变化值均为 `null`。
  - 事件数据携带垃圾桶瓦片坐标，供 `GameEvent.TileX` / `TileY` 使用；`LocationName` 与其他时间字段仍取事件触发时的当前游戏状态。

### `CropPlantingPatches.cs`

- **所属事件**：种植事件（`crop_planting`）
- **概要**：在 `HoeDirt.plant(string, Farmer, bool)` 执行前后获取种植结果、实际使用的种子、是否种在花盆中与种植瓦片坐标。
- **对外暴露的事件方法**：`CropPlanted`（`EventHandler<CropPlantingEventArgs>`），由 `CropPlantingEventListener` 订阅。
- **需要注意的事项**：
  - 仅处理本地玩家 `Game1.player` 成功种下作物种子且 `isFertilizer` 为 `false` 的情况；施肥、种植失败（`plant` 返回 `false`）、树木种植与其他放置物不触发。
  - Prefix 优先取玩家当前手持种子物品（`who.ActiveObject`，`Category == -74`）的 `QualifiedItemId` 与 `DisplayName` 作为实际使用的种子，因此混合种子保留原种子 ID；无法取得手持种子时回退为 `plant` 的 `itemId` 参数。
  - 通过目标瓦片是否存在 `IndoorPot` 判断 `is_garden_pot`；普通农田、温室、姜岛农场与花盆种植均会经过 `HoeDirt.plant`。
  - 事件数据携带 `HoeDirt.Tile` 作为种植瓦片坐标，供 `GameEvent.TileX` / `TileY` 使用；`LocationName` 与其他时间字段取事件触发时的当前游戏状态。

### `CropWateringPatches.cs`

- **所属事件**：农作物浇水事件（`crop_watering`）
- **概要**：在 `HoeDirt.performToolAction(Tool, int, Vector2)` 执行前后对比湿润状态，获取本地玩家手动使用水壶浇水的结果、瓦片上的作物、水壶等级、蓄力状态、体力消耗与是否花盆浇水。
- **对外暴露的事件方法**：`CropWatered`（`EventHandler<CropWateringEventArgs>`），由 `CropWateringEventListener` 订阅。
- **需要注意的事项**：
  - 仅处理本地玩家 `Game1.player` 使用浇水壶（`t is WateringCan` 且 `getLastFarmerToUse()` 为本地玩家）的浇水；`HoeDirt.performToolAction` 恒返回 `false`，因此通过目标格子 `isWatered()` 由 `false` 变为 `true`（干→湿）判定实际浇湿。
  - 蓄力浇水一次覆盖多个格子时，每个由干变湿的格子各触发一条事件（瓦片坐标取 `HoeDirt.Tile`）；已湿润格子、水壶无水且无附魔、水壶补水与水生作物自动湿润不改变湿润状态或不经该路径，不记录；雨水与洒水器浇水不经过该路径，不记录。
  - 瓦片上的作物取 `HoeDirt.crop` 的收获物（`crop_item_id` / `crop_item_name`，按 `Crop.indexOfHarvest` 解析），空格子为 `null`。
  - `can_level` 取水壶 `UpgradeLevel`（0~4）；`is_charged` 取 `who.toolPower.Value > 0`；`stamina_cost` 按游戏公式 `2 × (who.toolPower + 1) - 耕种等级 × 0.1` 计算（工具带效率附魔 `isEfficient` 为 `true` 时记 0）。
  - `is_garden_pot` 由目标瓦片是否存在 `IndoorPot` 判断；事件触发时 `LocationName` 与其他时间字段取当前游戏状态。

### `CropFertilizingPatches.cs`

- **所属事件**：农作物施肥事件（`crop_fertilizing`）
- **概要**：在 `HoeDirt.plant(string, Farmer, bool)` 执行前后获取本地玩家施肥结果、实际使用的肥料、是否花盆施肥与施肥瓦片坐标。
- **对外暴露的事件方法**：`CropFertilized`（`EventHandler<CropFertilizingEventArgs>`），由 `CropFertilizingEventListener` 订阅。
- **需要注意的事项**：
  - 仅处理本地玩家 `Game1.player` 且 `isFertilizer` 为 `true` 的施肥；地面耕地（`Object.placementAction`）与花盆（`IndoorPot.performObjectDropInAction`）两条路径都会调用 `HoeDirt.plant`，均记录。
  - 仅在 `plant` 返回 `true` 且 `HoeDirt.fertilizer` 实际变化时触发，包含作物已发芽后补施速生肥/保湿肥；同种肥料重复施加、已有肥料换施、基础/优质肥料对已发芽作物施加等被游戏拒绝的情况不触发；树木肥料 `(O)805` 不走 `HoeDirt.plant`，不记录。
  - Prefix 优先取玩家当前手持肥料物品（`who.ActiveObject`，`Category == -19`）的 `QualifiedItemId` 与 `DisplayName` 作为实际使用的肥料，无法取得手持肥料时回退为 `plant` 的 `itemId` 参数。
  - 瓦片上的作物取 `HoeDirt.crop` 的收获物（`crop_item_id` / `crop_item_name`，按 `Crop.indexOfHarvest` 解析），空格子为 `null`。
  - `is_garden_pot` 由目标瓦片是否存在 `IndoorPot` 判断；事件数据携带 `HoeDirt.Tile` 作为施肥瓦片坐标，事件触发时 `LocationName` 与其他时间字段取当前游戏状态。

### `TreePlantingPatches.cs`

- **所属事件**：树苗种植事件（`tree_planting`，地面种植）
- **概要**：在 `Object.placementAction(GameLocation, int, int, Farmer)` 执行前后获取树苗种植结果、实际使用的树苗与目标瓦片坐标。
- **对外暴露的事件方法**：`TreePlanted`（`EventHandler<TreePlantingEventArgs>`），由 `TreePlantingEventListener` 订阅。
- **需要注意的事项**：
  - 仅处理本地玩家 `Game1.player` 成功种下 `isSapling()` 树苗的情况，包含果树树苗、野生树种子与茶树苗；失败、取消、非本地玩家与其他放置物不触发。
  - Prefix 记录物品的 `QualifiedItemId` 与 `DisplayName`（为空时回退为 `QualifiedItemId`），目标瓦片坐标取 `x / 64`、`y / 64`。
  - 地面树苗种植的 `is_garden_pot` 固定为 `false`；花盆中的茶树苗由 `GardenPotTreePlantingPatches` 处理。

### `GardenPotTreePlantingPatches.cs`

- **所属事件**：树苗种植事件（`tree_planting`，花盆种植）
- **概要**：在 `IndoorPot.performObjectDropInAction(Item, bool, Farmer, bool)` 执行前后获取花盆中茶树苗的种植结果与花盆瓦片坐标。
- **对外暴露的事件方法**：`TreePlanted`（`EventHandler<TreePlantingEventArgs>`），由 `TreePlantingEventListener` 订阅。
- **需要注意的事项**：
  - 仅处理本地玩家 `Game1.player` 实际放置（`probe` 为 `false`）茶树苗且 `performObjectDropInAction` 返回 `true` 的情况；探测调用、失败、非本地玩家与其他物品不触发。
  - Prefix 记录茶树苗的 `QualifiedItemId` 与 `DisplayName`（为空时回退为 `QualifiedItemId`），瓦片坐标取 `IndoorPot.TileLocation`。
  - 花盆种植的 `is_garden_pot` 固定为 `true`；当前游戏仅茶树苗支持种在花盆中。

### `GrassPlantingPatches.cs`

- **所属事件**：草籽种植事件（`grass_planting`）
- **概要**：在 `Object.placementAction(GameLocation, int, int, Farmer)` 执行前后获取草籽放置结果、实际使用的草籽与目标瓦片坐标。
- **对外暴露的事件方法**：`GrassPlanted`（`EventHandler<GrassPlantingEventArgs>`），由 `GrassPlantingEventListener` 订阅。
- **需要注意的事项**：
  - 仅处理本地玩家 `Game1.player` 成功放置普通草籽（`(O)297`）或蓝草籽（`(O)BlueGrassStarter`）的情况；失败、取消、非本地玩家与其他物品不触发。
  - Prefix 记录物品的 `QualifiedItemId` 与 `DisplayName`（为空时回退为 `QualifiedItemId`），目标瓦片坐标取 `x / 64`、`y / 64`。

### `CropHarvestPatches.cs`

- **所属事件**：农作物收获事件（`crop_harvest`，`category = crop`，农作物）
- **概要**：在 `Crop.harvest(int, int, HoeDirt, JunimoHarvester, bool)` 执行前后对比掉落物与背包变化，收集本次作物收获实际获得的产物。
- **对外暴露的事件方法**：`CropHarvested`（`EventHandler<CropHarvestEventArgs>`），由 `CropHarvestEventListener` 订阅。
- **需要注意的事项**：
  - 仅处理本地玩家亲手或镰刀收获（`junimoHarvester` 为空）；Junimo 收获不触发。
  - Prefix 记录当前地图掉落数量与玩家背包物品数量快照；Postfix 收集新增掉落与背包物品增量，按物品 ID 与品质合并数量；同一操作产出不同物品或品质时分别触发多次事件。
  - 覆盖普通耕地、花盆、再生作物、一次多产作物、野生种子作物等所有经过 `Crop.harvest` 的作物收获；失败或无实际产物时不触发。
  - `item_id` 取实际物品的 `QualifiedItemId`，`item_name` 取 `DisplayName`（为空时回退 `item_id`），`quality` 取物品实际品质，瓦片坐标取 `xTile`、`yTile`。

### `GiantCropHarvestPatches.cs`

- **所属事件**：农作物收获事件（`crop_harvest`，`category = crop`，巨型作物）
- **概要**：在 `GiantCrop.performToolAction(Tool, int, Vector2)` 执行前后收集巨型作物被破坏后掉落的物品。
- **对外暴露的事件方法**：`CropHarvested`（`EventHandler<CropHarvestEventArgs>`），由 `CropHarvestEventListener` 订阅。
- **需要注意的事项**：
  - 仅处理本地玩家用斧头成功破坏巨型作物（`performToolAction` 返回 `true`）的情况；未破坏、非本地玩家不触发。
  - Prefix 记录地图现有掉落数量与目标瓦片；Postfix 收集新增物品掉落，按物品 ID 与品质合并数量；同一物品多件合并为一条，不同物品或品质分别触发多次事件。
  - 瓦片坐标取 `performToolAction` 的 `tileLocation`，`category` 为 `crop`。

### `FruitTreeHarvestPatches.cs`

- **所属事件**：农作物收获事件（`crop_harvest`，`category = fruit`，果树）
- **概要**：在 `FruitTree.shake(Vector2, bool)` 执行前后记录树上果实并在摇晃成功后收集实际掉落的果实。
- **对外暴露的事件方法**：`CropHarvested`（`EventHandler<CropHarvestEventArgs>`），由 `CropHarvestEventListener` 订阅。
- **需要注意的事项**：
  - 仅处理本地玩家触发的成熟果树（`growthStage >= 4`、非树桩）果实掉落；未掉落或果实未被清空时不触发。
  - Prefix 记录 `fruit` 列表中的果实；Postfix 在 `fruit` 已清空时触发，按物品 ID 与品质分组，同一物品多颗合并数量，不同物品或品质分别触发事件。
  - 被闪电击中的果树按游戏实际掉落的 `(O)382` 记录，品质为 0；其余果实品质取果实物品实际品质。
  - 瓦片坐标取 `shake` 的 `tileLocation`，`category` 为 `fruit`。

### `TeaBushHarvestPatches.cs`

- **所属事件**：农作物收获事件（`crop_harvest`，`category = fruit`，茶树）
- **概要**：在 `Bush.shake(Vector2, bool)` 执行前后获取茶树茶叶的收获结果。
- **对外暴露的事件方法**：`CropHarvested`（`EventHandler<CropHarvestEventArgs>`），由 `CropHarvestEventListener` 订阅。
- **需要注意的事项**：
  - 仅处理 `Bush.size` 为绿色茶树（`Bush.greenTeaBush`）、非城镇灌木、可收获且处于产叶期的情况；野生浆果丛与其他灌木不触发。
  - Prefix 记录 `GetShakeOffItem()` 对应物品与瓦片坐标；Postfix 仅在收获后不再可收获时触发，`item_id` 为 `(O)815`，数量为 1，品质为 0，`category` 为 `fruit`。
  - 覆盖手动使用与工具摇晃茶树触发 `Bush.shake` 的本地收获路径。

### `GrassHayHarvestPatches.cs`

- **所属事件**：采集事件（`forage_collected`，干草）
- **概要**：在 `Grass.TryDropItemsOnCut(Tool, bool)` 执行前后对比农场筒仓干草数量，获取本地玩家用镰刀割草实际获得的干草。
- **对外暴露的事件方法**：`ForageCollected`（`EventHandler<ForageCollectedEventArgs>`），由 `ForageCollectedEventListener` 订阅。
- **需要注意的事项**：
  - 仅处理本地玩家使用镰刀割 `grassType` 为 1（普通草）或 7（蓝草）且草已割完（`numberOfWeeds <= 0`）的情况；其他工具或草类型不触发。
  - Prefix 记录农场 `piecesOfHay` 数量；Postfix 仅在数值增加时触发，`quantity` 为实际增加数量；无筒仓、筒仓已满或未实际获得干草时不触发。
  - 固定记录 `item_id = (O)178`、`item_name` 取干草显示名称、`quality = 0`；事件不携带瓦片坐标，`GameEvent.TileX` / `TileY` 由监听器取玩家所在瓦片。

### `WeedFiberHarvestPatches.cs`

- **所属事件**：采集事件（`forage_collected`，纤维）
- **概要**：在 `Object.performToolAction(Tool)` 执行前后收集本地玩家用镰刀割杂草时实际掉落的纤维。
- **对外暴露的事件方法**：`ForageCollected`（`EventHandler<ForageCollectedEventArgs>`），由 `ForageCollectedEventListener` 订阅。
- **需要注意的事项**：
  - 仅处理本地玩家 `Game1.player` 用镰刀（`t.isScythe()`）割除杂草（`IsWeeds()`）且 `performToolAction` 返回 `true` 的情况；非本地玩家、其他工具（包括除草以外的攻击方式）与未割除成功时不触发。
  - Prefix 记录割草前掉落数量；Postfix 收集新增掉落并仅筛选实际的纤维 `(O)771`，按实际数量与品质记录；未掉落纤维时不触发。
  - 固定 `item_id = (O)771`、`item_name` 取纤维显示名称、`quality = 0`；事件不携带瓦片坐标，`GameEvent.TileX` / `TileY` 由监听器取玩家所在瓦片。

### `MushroomHarvestPatches.cs`

- **所属事件**：农作物收获事件（`crop_harvest`，`category = mushroom`，蘑菇）
- **概要**：在 `Object.checkForAction(Farmer, bool)` 执行前后获取蘑菇原木、农场洞穴蘑菇箱与蘑菇树 Tapper 等机器的蘑菇收获结果。
- **对外暴露的事件方法**：`CropHarvested`（`EventHandler<CropHarvestEventArgs>`），由 `CropHarvestEventListener` 订阅。
- **需要注意的事项**：
  - 仅处理本地玩家实际收集且 `checkForAction` 返回 `true` 的机器产出；探测调用、失败（如背包已满）与非蘑菇物品不触发。
  - 蘑菇判断优先使用 `mushroom_item` 上下文标签，并兼容原版蘑菇物品 ID `(O)257`、`(O)281`、`(O)404`、`(O)420`、`(O)422`、`(O)851`。
  - Prefix 检查 `readyForHarvest` 时的 `heldObject` 是否为蘑菇并记录玩家背包快照与机器瓦片；Postfix 根据实际获得的物品记录数量与品质，`category` 为 `mushroom`。
  - 不区分蘑菇具体来源。

### `FishingRodTickPatches.cs`

- **所属事件**：钓鱼事件（`fish_caught`，`category = failed`）
- **概要**：在 `FishingRod.tickUpdate(GameTime, Farmer)` 执行前后跟踪本地玩家本次钓鱼会话、小游戏开始，并检测错过咬钩与空竿失败。
- **对外暴露的事件方法**：`FishCaught`（`EventHandler<FishCaughtEventArgs>`），由 `FishCaughtEventListener` 订阅。
- **需要注意的事项**：
  - 仅在本地玩家 `Game1.player` 开始蓄力抛竿（`isTimingCast` 为 `true`）时创建会话并记录耗时起点；会话状态供其他钓鱼补丁共用。
  - 检测到当前菜单为 `BobberBar` 时标记本次会话已进入钓鱼小游戏。
  - 咬钩等待超时（`isNibbling` 由 `true` 变为 `false` 且未命中、未收线、仍在钓鱼）时触发 `failed`；同一抛竿可记录多次错过咬钩失败。
  - 鱼漂落水后未进入 `isFishing`（如抛到不可钓区域）时触发 `failed` 并结束本次会话。
  - 事件数据的物品、数量、品质、尺寸、完美、宝箱与耗时字段均为空值/0，只记录结果、时间与位置。

### `FishingRodDonePatches.cs`

- **所属事件**：钓鱼事件（`fish_caught`，`category = failed` 或 `escaped`）
- **概要**：在 `FishingRod.doneFishing(Farmer, bool)` 执行前根据钓鱼会话判断提前收杆失败或钓鱼小游戏鱼逃脱。
- **对外暴露的事件方法**：`FishCaught`（`EventHandler<FishCaughtEventArgs>`），由 `FishCaughtEventListener` 订阅。
- **需要注意的事项**：
  - 仅处理本地玩家 `Game1.player` 的会话；会话已完成或已捕获成功结果时不触发。
  - 已进入钓鱼小游戏（`MinigameStarted`）时记为 `escaped`，否则记为 `failed`（如提前收杆）。
  - 成功钓起及宝箱路径已在会话中标记成功，不会重复触发失败或逃脱。
  - 事件数据的物品、数量、品质、尺寸、完美、宝箱与耗时字段均为空值/0。

### `FishingRodPullPatches.cs`

- **所属事件**：钓鱼事件（`fish_caught`，`category = success`）
- **概要**：在 `FishingRod.pullFishFromWater(...)` 执行前获取成功钓鱼的物品、数量、品质、尺寸、完美状态、宝箱标记与耗时，并触发成功事件或保存宝箱待处理数据。
- **对外暴露的事件方法**：`FishCaught`（`EventHandler<FishCaughtEventArgs>`），由 `FishCaughtEventListener` 订阅。
- **需要注意的事项**：
  - 仅处理本地玩家鱼竿（`lastUser` 为 `Game1.player`）；`fromFishPond` 为 `true` 的鱼塘来源跳过并结束会话，不记录事件。
  - 成功物品 ID 取 `QualifiedItemId`，名称取 `DisplayName`；完美钓鱼时按游戏规则提升品质，`fish_size` 按游戏内公制显示换算为厘米（原始值 × 2.54 四舍五入），游戏值为负数时记为 `null`。
  - `quantity` 按游戏实际 `numCaught` 记录（`ChallengeBait`、野生鱼饵等一次钓起多条鱼时为实际条数），`(O)79`、`(O)842` 等特殊物品固定为 1。
  - `duration_seconds` 取从开始抛竿（蓄力）到 `pullFishFromWater` 调用的实际秒数并保留两位小数；`has_treasure` 取 `treasureCaught`（仅实际获得宝箱为 `true`，仅出现未获得为 `false`）。
  - `treasureCaught` 为 `false` 时立即触发 `success` 事件并结束会话；为 `true` 时保存待处理成功数据，由 `FishingRodTreasurePatches` 在宝箱菜单打开后触发。

### `FishingRodTreasurePatches.cs`

- **所属事件**：钓鱼事件（`fish_caught`，`category = success`，宝箱）
- **概要**：在 `FishingRod.openTreasureMenuEndFunction(int)` 执行前后读取钓鱼宝箱菜单中的物品并触发带宝箱物品的成功钓鱼事件。
- **对外暴露的事件方法**：`FishCaught`（`EventHandler<FishCaughtEventArgs>`），由 `FishCaughtEventListener` 订阅。
- **需要注意的事项**：
  - 仅处理本地玩家鱼竿且存在待处理宝箱成功数据的会话；无待处理数据时不触发。
  - 从 `ItemGrabMenu.ItemsToGrabMenu.actualInventory` 读取宝箱菜单物品；当 `remainingFish == 1` 时跳过第一个非空物品（背包已满放入菜单的鱼，不属于宝箱物品）。
  - 宝箱物品按物品 ID 与品质合并数量，每个分组对应 `fish_caught_event_treasures` 一条记录；多个分组写入多行，并与该次成功钓鱼共享 `game_event_id`。
  - 触发的事件固定 `has_treasure = true`；仅钓鱼过程中出现宝箱但未获得时 `has_treasure = false` 且不写入宝箱物品表。

### `ForagePickupPatches.cs`

- **所属事件**：采集事件（`forage_collected`，地面生成采集物）
- **概要**：在 `GameLocation.checkAction(xTile.Dimensions.Location, xTile.Dimensions.Rectangle, Farmer)` 执行前后对比目标瓦片生成物与玩家背包变化，获取实际拾取的地面生成采集物。
- **对外暴露的事件方法**：`ForageCollected`（`EventHandler<ForageCollectedEventArgs>`），由 `ForageCollectedEventListener` 订阅。
- **需要注意的事项**：
  - 仅处理本地玩家 `Game1.player` 成功拾取的情况；背包已满、无法拾取、交互失败（`checkAction` 返回 `false` 或目标物体未被移除）不触发。
  - 目标必须为 `IsSpawnedObject` 的物体，不按 `isForage()` 过滤，覆盖普通野外采集物、海滩珊瑚/海草/贝壳、农场洞穴地面生成物等；排除任务物品（`questItem` 或带 `questId`）、已进入过背包的物品（`HasBeenInInventory`，用于排除玩家丢出/放置的物品）与无效物品。
  - 猪的松露 `(O)430` 始终排除，由 `AnimalProduceGroundPatches` 在单人游戏中记录到 `animal_produce_collected`；单人游戏中还会排除家畜过夜产出（`FarmAnimalHarvestType.DropOvernight` 的产物，如鸡蛋、鸭蛋、兔毛等），这些物品同样由 `AnimalProduceGroundPatches` 记录到 `animal_produce_collected`。
  - 不处理机器产出、蟹笼、鱼塘等直接通过其他交互路径获得的物品。
  - Prefix 记录目标瓦片、目标物体引用与玩家背包快照；Postfix 在目标物体已从 `objects` 移除后，按背包物品实际增量收集目标物品的产物（按物品 ID 与品质分组），包含采集职业额外获得的物品。
  - 事件不携带瓦片坐标；`GameEvent.TileX` / `TileY` 由监听器取玩家所在瓦片 `Game1.player.TilePoint`，`LocationName` 取当前地图。

### `WildBushForagePatches.cs`

- **所属事件**：采集事件（`forage_collected`，灌木野果）
- **概要**：在 `Bush.shake(Vector2, bool)` 执行前后收集野生灌木摇晃实际掉落的野果或金核桃。
- **对外暴露的事件方法**：`ForageCollected`（`EventHandler<ForageCollectedEventArgs>`），由 `ForageCollectedEventListener` 订阅。
- **需要注意的事项**：
  - 仅处理非城镇灌木（`townBush` 为 `false`）、可收获且处于产果期的灌木；排除绿色茶树（`Bush.greenTeaBush`，size=3，由 `TeaBushHarvestPatches` 记录为 `crop_harvest` 的 `fruit`）。
  - 覆盖春季树莓 `(O)296`、秋季黑莓 `(O)410` 与金核桃灌木（size=4，`GetShakeOffItem()` 返回 `(O)73`）；普通野树摇晃掉落的种子与其他物品、树上苔藓不触发。
  - Postfix 仅在 `readyForHarvest()` 由 `true` 变为 `false`（摇晃实际执行）时触发；普通野生灌木按本次新增 `Debris` 收集并按物品 ID 与品质合并数量（`quantity` 为实际掉落总数），金核桃灌木无同步掉落且互斥锁未被其他玩家占用时回退记录 1 个、品质 0。
  - 事件不携带瓦片坐标；`GameEvent.TileX` / `TileY` 由监听器取玩家所在瓦片 `Game1.player.TilePoint`，`LocationName` 取当前地图。

### `TreeChopPatches.cs`

- **所属事件**：伐木事件（`tree_chopped`，`category = tree` / `stump` / `sapling` / `moss`，野生树）
- **概要**：在 `Tree.performToolAction(Tool, int, Vector2)` 执行前后收集本地玩家用斧头砍伐野生树产生的实际掉落，处理苔藓削除、未成熟树清除与树桩清除事件，并累计成熟树砍倒会话。
- **对外暴露的事件方法**：`TreeChopped`（`EventHandler<TreeChoppedEventArgs>`），由 `TreeChoppedEventListener` 订阅。
- **需要注意的事项**：
  - 仅处理本地玩家 `Game1.player` 的斧头砍伐（`t is Axe`、`explosion <= 0`）；非本地玩家、爆炸、带树液采集器（`tapped` 为 `true`）的树、正在倒下或已清除的树不处理。
  - 使用 `DebrisSnapshot` 对比调用前后掉落，收集所有实际新增掉落（木头、树液、种子、硬木、蘑菇、神秘盒、秘密纸条、伐木指南、齐豆、稀有物品等），按物品 ID 与品质合并数量；木头资源掉落按 `Debris.Chunks.Count` 累加实际数量，忽略无物品 ID 的装饰木屑；斧头附魔等额外掉落同样计入。
  - 第一斧削掉苔藓时单独触发 `category = moss` 事件，仅记录苔藓掉落；同次斧击的其他掉落与后续斧击掉落继续累计到该树砍倒/清除事件。
  - 未成熟野生树（`growthStage < 5`）被斧头清除时触发 `category = sapling`；树桩清除（`stump` 为 `true` 且被清除）触发 `category = stump`；成熟树砍倒事件由 `TreeFallPatches` 在倒下结束时触发。
  - `tree_type` 按野生树 `treeType` 映射为中文名称（橡树、枫树、松树、棕榈树、蘑菇树、桃花心木树、神秘树、绿雨橡树、绿雨枫树），未知类型回退为原始 ID。

### `TreeFallPatches.cs`

- **所属事件**：伐木事件（`tree_chopped`，`category = tree`，成熟野生树）
- **概要**：在 `Tree.tickUpdate(GameTime)` 执行前后检测野生树倒下结束，合并本次砍伐累计掉落与倒下最终掉落并触发成熟树事件。
- **对外暴露的事件方法**：`TreeChopped`（`EventHandler<TreeChoppedEventArgs>`），由 `TreeChoppedEventListener` 订阅。
- **需要注意的事项**：
  - 仅在 `falling` 由 `true` 变为 `false` 且存在由本地玩家斧头发起的砍伐会话时触发；爆炸等非玩家斧头造成的倒下不触发。
  - 收集倒下结束时新增的全部掉落（木头、树液、硬木、种子、蘑菇、齐豆等）并与此前各次斧击累计掉落合并，按物品 ID 与品质合并数量。
  - 触发后清除本次会话；倒下后留下的树桩后续由 `TreeChopPatches` 记录为 `category = stump` 事件。

### `FruitTreeChopPatches.cs`

- **所属事件**：伐木事件（`tree_chopped`，`category = sapling` / `stump`，果树）
- **概要**：在 `FruitTree.performToolAction(Tool, int, Vector2)` 执行前后累计本地玩家斧头砍伐果树的掉落，处理未成熟果树清除与果树树桩清除事件，并维护成熟果树砍倒会话。
- **对外暴露的事件方法**：`TreeChopped`（`EventHandler<TreeChoppedEventArgs>`），由 `TreeChoppedEventListener` 订阅。
- **需要注意的事项**：
  - 仅处理本地玩家 `Game1.player` 的斧头砍伐（`t is Axe`、`explosion <= 0`）；正在倒下或已清除的果树不处理。
  - 未成熟果树（`growthStage < 4`）被斧头清除时触发 `category = sapling`；成熟果树（`growthStage >= 4`）树桩清除（`health <= -99`）时触发 `category = stump`。
  - 成熟果树每次斧击掉落的果实、斧头附魔额外木头等均累计到会话；树桩清除时的木头、树液、果树苗也计入 `stump` 事件掉落。
  - 成熟果树砍倒事件由 `FruitTreeFallPatches` 在倒下结束时触发；`tree_type` 取 `FruitTree.GetDisplayName()` 的中文显示名称。

### `FruitTreeFallPatches.cs`

- **所属事件**：伐木事件（`tree_chopped`，`category = fruit_tree`，成熟果树）
- **概要**：在 `FruitTree.tickUpdate(GameTime)` 执行前后检测果树倒下结束，合并砍伐累计掉落与倒下最终掉落并触发成熟果树事件。
- **对外暴露的事件方法**：`TreeChopped`（`EventHandler<TreeChoppedEventArgs>`），由 `TreeChoppedEventListener` 订阅。
- **需要注意的事项**：
  - 仅在 `falling` 由 `true` 变为 `false` 且存在由本地玩家斧头发起的砍伐会话时触发；爆炸等非玩家斧头造成的倒下不触发。
  - 收集倒下结束时新增的木头、树液等全部掉落并与砍伐过程中累计的果实、附魔额外掉落等合并，按物品 ID 与品质合并数量。
  - 触发后清除本次会话；之后清除果树树桩获得的木头、树液与果树苗由 `FruitTreeChopPatches` 记录为 `category = stump` 事件。

### `ResourceClumpChopPatches.cs`

- **所属事件**：伐木事件（`tree_chopped`，`category = stump`（600 大树桩）/ `log`（602 大型原木））
- **概要**：在 `ResourceClump.performToolAction(Tool, int, Vector2)` 执行前后收集本地玩家用斧头清除大树桩或大型原木的掉落，并在资源块被清除时触发事件。
- **对外暴露的事件方法**：`TreeChopped`（`EventHandler<TreeChoppedEventArgs>`），由 `TreeChoppedEventListener` 订阅。
- **需要注意的事项**：
  - 仅处理 `parentSheetIndex` 为 `600` 或 `602` 的资源块与本地玩家斧头；大石头、陨石及其他资源块不处理。
  - 仅在 `performToolAction` 返回 `true`（资源块被清除）时触发；未清除的命中仅累计附魔额外掉落等实际新增物品。
  - 收集清除时掉落的硬木、种子、秘密纸条、齐豆等全部实际掉落，按物品 ID 与品质合并数量；`tree_type` 分别固定为 `大树桩`、`大型原木`。

### `TwigChopPatches.cs`

- **所属事件**：伐木事件（`tree_chopped`，`category = twig`，地上的树枝）
- **概要**：在 `Object.performToolAction(Tool)` 执行前后收集本地玩家用斧头清除地上树枝时实际产生的掉落。
- **对外暴露的事件方法**：`TreeChopped`（`EventHandler<TreeChoppedEventArgs>`），由 `TreeChoppedEventListener` 订阅。
- **需要注意的事项**：
  - 仅处理 `IsTwig()` 为 `true` 的地面对象、本地玩家斧头且 `performToolAction` 返回 `true`；爆炸等非斧头路径不处理。
  - 仅记录清除时实际新增的掉落（木头 `(O)388`），按物品 ID 与品质合并数量；`tree_type` 固定为 `树枝`。

### `MiningPickaxePatches.cs`

- **所属事件**：挖矿事件（`ore_mined`，矿石节点与 Object 巨石）
- **概要**：在 `Pickaxe.DoFunction(GameLocation, int, int, int, Farmer)` 执行前后对比目标矿石节点与掉落变化，收集本地玩家用镐子实际击碎矿石节点或清除巨石时的全部掉落。
- **对外暴露的事件方法**：`OreMined`（`EventHandler<OreMinedEventArgs>`），由 `OreMinedEventListener` 订阅。
- **需要注意的事项**：
  - 仅处理本地玩家 `Game1.player` 的镐子动作；目标必须为 `IsBreakableStone()` 的矿石节点或名称包含 `Boulder` 的巨石对象；未击碎、空挥、非矿石对象（木箱、木桶、杂草、树枝、补给箱等）、爆炸与非本地玩家不触发。
  - Prefix 按游戏同样规则查找目标瓦片与目标对象，并记录掉落快照；Postfix 仅在目标对象从地图移除（真正被击碎）后触发；没有掉落的 Object 巨石同样触发事件并写入空掉落。
  - 一次矿石节点动作可能产生多种物品，收集动作前后全部新增掉落（石头、各类矿石、煤、宝石、晶洞、黏土、火山碎片、卡利科蛋、种子、秘密纸条、齐豆、钻石之书额外钻石、职业/精通/雕像加成等），按物品 ID 与品质合并数量。
  - `category` 按节点 ID 分类为 `stone`、`ore`、`coal`、`gem`、`geode`、`mystic`、`boulder`；`stone_id` 取节点对象 `ItemId`，`stone_type` 为中文节点名称（铜矿、铁矿、金矿、铱矿、煤矿、钻石矿、紫水晶矿、各类晶洞矿、神秘石、巨石等），未知石头回退为 `石头`；`pickaxe_level` 取镐子 `UpgradeLevel`（0~4）。
  - 事件不携带瓦片坐标；`GameEvent.TileX` / `TileY` 由监听器取玩家所在瓦片 `Game1.player.TilePoint`，`LocationName` 取当前地图。

### `MiningClumpPatches.cs`

- **所属事件**：挖矿事件（`ore_mined`，`category = boulder`，大岩石/资源块）
- **概要**：在 `ResourceClump.performToolAction(Tool, int, Vector2)` 执行前后收集本地玩家用镐子清除大岩石、陨石等资源块时的全部实际掉落。
- **对外暴露的事件方法**：`OreMined`（`EventHandler<OreMinedEventArgs>`），由 `OreMinedEventListener` 订阅。
- **需要注意的事项**：
  - 仅处理 `parentSheetIndex` 为 `148`、`622`、`672`、`752`、`754`、`756`、`758` 的资源块与本地玩家镐子；大树桩 `600`、大原木 `602`（归伐木）、绿雨灌木 `44/46` 与其他资源块不处理。
  - 仅在 `performToolAction` 返回 `true`（资源块被清除）时触发；未清除的部分敲击不触发；爆炸不触发。
  - 收集清除时实际生成的全部掉落（石头、硬木、矿石、种子、秘密纸条、齐豆等），按物品 ID 与品质合并数量；`category` 固定为 `boulder`，`stone_id` 取 `parentSheetIndex`，`stone_type` 按资源块类型映射为采石场巨石、陨石、巨石或矿井岩石；`pickaxe_level` 取镐子升级等级。

### `MuseumDonationPatches.cs`

- **所属事件**：博物馆捐赠事件（`museum_donation_event`，`category = donation`）
- **概要**：在 `MuseumMenu.receiveLeftClick(int, int, bool)` 执行前后对比博物馆展品数量与奖励条件满足情况，获取本地玩家成功新增的捐赠物以及本次捐赠触发/解锁的奖励。
- **对外暴露的事件方法**：`MuseumDonated`（`EventHandler<MuseumDonationEventArgs>`），由 `MuseumDonationEventListener` 订阅。
- **需要注意的事项**：
  - 仅处理成功新增捐赠：展品数量增加且新增展品位于空闲展台；通过 `holdingMuseumPiece` 排除重新摆放已捐赠藏品；取出展品、取消、未成功捐赠不触发。
  - Prefix 记录当前展品、展品瓦片集合、奖励条件满足集合以及是否正在重新摆放藏品；Postfix 对比新增展品得到捐赠物 `ItemId` / `ItemName`。
  - 通过对比捐赠前后的 `Data/MuseumRewards` 奖励条件满足集合判断本次捐赠触发/解锁的奖励；每个新增满足条件的奖励生成一条奖励数据：物品奖励记录奖励 ID、奖励物品 `QualifiedItemId`、显示名称与数量（含配方奖励、特殊物品奖励），非物品奖励记录奖励 ID 并将物品字段置空、数量置 0；一次捐赠触发多个奖励时生成多条奖励数据，共用同一条捐赠事件。
  - 非物品奖励在游戏实际满足条件并触发解锁的同一次捐赠操作中记录；奖励记录不单独产生事件，沿用所属捐赠事件的 `game_events` 时间与位置。
  - 事件不携带瓦片坐标；`GameEvent.TileX` / `TileY` 由监听器取玩家所在瓦片 `Game1.player.TilePoint`，`LocationName` 取当前地图。

### `QuestCompletedPatches.cs`

- **所属事件**：任务事件（`quest_event`，普通任务与每日任务完成）
- **概要**：在 `Quest.questComplete()` 执行前后检测任务由未完成变为完成，触发完成事件并收集任务奖励。
- **对外暴露的事件方法**：`QuestCompleted`（`EventHandler<QuestEventArgs>`），由 `QuestEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏且任务由未完成变为完成时触发；已完成任务再次调用不重复记录。
  - 任务分类按 `dailyQuest` 区分 `daily` 或 `main`；普通任务任务唯一 ID 取 `Quest.id`，每日任务取 `daily_<dayQuestAccepted>`。
  - 完成时奖励仅记录 `moneyReward` 大于 0 的金币奖励，不记录 `rewardDescription` 文本；`SecretLostItemQuest` 的好感度奖励不记录。
  - `SecretLostItemQuest` 重写了 `questComplete()`，其完成事件由 `SecretQuestCompletedPatches` 单独处理。
  - 内部共享任务事件构建、任务唯一 ID、NPC 解析与奖励收集方法供其他任务补丁复用。

### `SecretQuestCompletedPatches.cs`

- **所属事件**：任务事件（`quest_event`，隐藏/秘密任务完成）
- **概要**：在 `SecretLostItemQuest.questComplete()` 执行前后检测隐藏任务由未完成变为完成并触发完成事件。
- **对外暴露的事件方法**：`QuestCompleted`（`EventHandler<QuestEventArgs>`），由 `QuestEventListener` 订阅。
- **需要注意的事项**：
  - `SecretLostItemQuest.questComplete()` 是重写方法且不调用基类，因此需要单独补丁；仅在单人游戏且状态由未完成变为完成时触发。
  - 任务唯一 ID、名称、描述、当前目标与关联 NPC 取隐藏任务自身字段；奖励按普通任务规则仅记录 `moneyReward`。

### `SpecialOrderCompletedPatches.cs`

- **所属事件**：任务事件（`quest_event`，`category = special_order`，特别订单完成）
- **概要**：在 `SpecialOrder.CheckCompletion()` 执行前后检测特别订单由进行中变为完成，触发完成事件并收集订单奖励。
- **对外暴露的事件方法**：`QuestCompleted`（`EventHandler<QuestEventArgs>`），由 `QuestEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏且订单状态由 `InProgress` 变为 `Complete` 时触发；订单完成后不重复记录。
  - 完成时从 `order.rewards` 逐项收集奖励：金钱（实际金额）、物品（`QualifiedItemId` / 显示名称 / 数量）、好感度（NPC 内部名 / 显示名称 / 点数）、宝石、邮件（每个邮件 ID 一行）与重置事件（每个事件 ID 一行）。
  - 特别订单唯一 ID 使用 `special_order_<questKey>_<generationSeed>`；位置、时间沿用完成时当前游戏状态。

### `QuestExpiredPatches.cs`

- **所属事件**：任务事件（`quest_event`，任务到期未完成）
- **概要**：在 `Farmer.dayupdate(int)` 执行前后对比玩家任务日志，检测因到期被移除的未完成任务并触发失败事件。
- **对外暴露的事件方法**：`QuestFailed`（`EventHandler<QuestEventArgs>`），由 `QuestEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏且为本地玩家 `Game1.player` 时记录。
  - Prefix 记录任务日志快照；Postfix 对执行后不在任务日志中、未完成且 `daysLeft <= 0` 的任务触发事件；每日任务到期未完成及沙漠节限时挑战任务到期均记录为 `failed`。
  - 任务分类按 `dailyQuest` 区分 `daily` 或 `main`；已完成但保留或移除的任务不记录。

### `DailyQuestCancelledPatches.cs`

- **所属事件**：任务事件（`quest_event`，玩家取消任务）
- **概要**：在 `QuestLog.receiveLeftClick(int, int, bool)` 执行前后对比玩家任务日志，检测玩家在任务日志界面取消并移除的未完成任务。
- **对外暴露的事件方法**：`QuestFailed`（`EventHandler<QuestEventArgs>`），由 `QuestEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏且本地玩家打开任务日志点击取消按钮时记录；每日任务取消记为 `failed`。
  - Prefix 记录任务日志快照；Postfix 对执行后不在任务日志中且未完成的任务触发事件；已完成任务因领奖或离开页面被移除时不记录。
  - 任务分类按 `dailyQuest` 区分 `daily` 或 `main`；取消后的任务标签不改变任务唯一 ID。

### `SpecialOrderFailedPatches.cs`

- **所属事件**：任务事件（`quest_event`，`category = special_order`，特别订单失败）
- **概要**：在 `SpecialOrder.OnFail()` 执行前后检测特别订单由进行中变为失败并触发失败事件。
- **对外暴露的事件方法**：`QuestFailed`（`EventHandler<QuestEventArgs>`），由 `QuestEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏且订单状态由 `InProgress` 变为 `Failed` 时触发；覆盖订单到期失败与目标失败条件触发的 `OnFail`。
  - 仅记录失败事件与任务详情，不记录奖励；特别订单唯一 ID 与其他状态使用同一 `special_order_<questKey>_<generationSeed>`。

### `CraftingPageLeftClickPatches.cs`

- **所属事件**：手工制作事件（`item_crafted`，左键点击制作）
- **概要**：在 `CraftingPage.receiveLeftClick(int, int, bool)` 执行前后对比制作次数、手持物品与背包变化，检测本地玩家一次左键点击中实际制作成功的物品。
- **对外暴露的事件方法**：`ItemCrafted`（`EventHandler<ItemCraftedEventArgs>`），由 `ItemCraftedEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏（`Context.IsMultiplayer` 为 `false`）且非烹饪制作页（`cooking` 为 `false`）时记录；烹饪、厨房、炊具、缝纫机/裁缝与多人联机不记录。
  - 通过 `_standaloneMenu` 区分制作分类：`false` 为背包制作（`backpack`），`true` 为工作台制作（`workbench`）。
  - Prefix 记录点击前玩家各制作配方累计制作次数、手持物品与背包快照；Postfix 根据 `Game1.player.craftingRecipes` 中制作次数的实际增量确认成功制作，并据此计算实际产出总数。
  - 一次点击（含按住 Shift / Ctrl 连续制作多次）只输出合并后的事件：按实际产出物品的 `QualifiedItemId` 合并数量，相同物品累加，不同物品（如随机多产物）拆分多条事件。
  - 实际产物优先取点击后的手持物品；若游戏自动将产物收入背包（如手柄模式或最大堆叠为 1 的连续制作），则通过背包前后增量并结合点击前手持物品扣除旧数量获取实际产物。
  - 不记录配方 ID/名称、品质与消耗原料；仅记录实际产出物品的 `QualifiedItemId`、显示名称与数量。

### `CraftingPageRightClickPatches.cs`

- **所属事件**：手工制作事件（`item_crafted`，右键点击制作）
- **概要**：在 `CraftingPage.receiveRightClick(int, int, bool)` 执行前后对比制作次数、手持物品与背包变化，检测本地玩家一次右键点击中实际制作成功的物品。
- **对外暴露的事件方法**：`ItemCrafted`（`EventHandler<ItemCraftedEventArgs>`），由 `ItemCraftedEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏且非烹饪制作页时记录；通过 `_standaloneMenu` 区分 `backpack` 与 `workbench`。
  - 复用 `CraftingPageLeftClickPatches` 的快照与产物收集逻辑，按右键点击后的实际制作次数增量确认成功制作。
  - 一次右键点击只输出合并后的事件：按实际产出物品 `QualifiedItemId` 合并数量，不同物品拆分多条事件；不记录配方、品质与消耗原料。

### `CookingPageLeftClickPatches.cs`

- **所属事件**：烹饪事件（`item_cooked`，左键点击烹饪）
- **概要**：在 `CraftingPage.receiveLeftClick(int, int, bool)` 执行前后对比烹饪次数、手持物品与背包变化，检测本地玩家一次左键点击中实际烹饪成功的物品。
- **对外暴露的事件方法**：`ItemCooked`（`EventHandler<ItemCookedEventArgs>`），由 `ItemCookedEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏（`Context.IsMultiplayer` 为 `false`）且烹饪制作页（`cooking` 为 `true`）时记录；非烹饪制作页、多人联机不记录。
  - 通过 `_materialContainers` 是否为空区分烹饪方式：非 `null` 为厨房（`kitchen`），`null` 为便携炊具（`cookout_kit`）。
  - Prefix 记录点击前 `Game1.player.recipesCooked` 中各物品的烹饪次数、手持物品与背包快照；Postfix 根据 `recipesCooked` 中实际增量确认成功烹饪，并结合点击后的手持物品或背包增量计算实际产出物品与数量。
  - 一次点击（含按住 Shift / Ctrl 连续烹饪多次）只输出合并后的事件：按实际产出物品的 `QualifiedItemId` 合并数量，相同物品累加，不同物品（如随机多产物）拆分多条事件。
  - 使用调料产生的品质不记录，配方 ID/名称与消耗原料也不记录；只记录实际产出的 `QualifiedItemId`、显示名称与数量。

### `CookingPageRightClickPatches.cs`

- **所属事件**：烹饪事件（`item_cooked`，右键点击烹饪）
- **概要**：在 `CraftingPage.receiveRightClick(int, int, bool)` 执行前后对比烹饪次数、手持物品与背包变化，检测本地玩家一次右键点击中实际烹饪成功的物品。
- **对外暴露的事件方法**：`ItemCooked`（`EventHandler<ItemCookedEventArgs>`），由 `ItemCookedEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏且烹饪制作页时记录；通过 `_materialContainers` 区分 `kitchen` 与 `cookout_kit`。
  - 复用 `CookingPageLeftClickPatches` 的快照与产物收集逻辑，按右键点击后的 `recipesCooked` 实际增量确认成功烹饪。
  - 一次右键点击只输出合并后的事件：按实际产出物品 `QualifiedItemId` 合并数量，不同物品拆分多条事件；不记录品质、配方与消耗原料。

### `MonsterDefeatedPatches.cs`

- **所属事件**：怪物击败事件（`monster_defeated`）
- **概要**：在 `GameLocation.onMonsterKilled(Farmer, Monster, Rectangle, bool)` 执行前后记录本地玩家击败的怪物信息、武器信息、地点分类/洞穴层数与实际掉落物。
- **对外暴露的事件方法**：`MonsterDefeated`（`EventHandler<MonsterDefeatedEventArgs>`），由 `MonsterDefeatedEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏（`Context.IsMultiplayer` 为 `false`）且击败者为本地玩家 `Game1.player` 时记录；配偶、其他怪物、环境等非玩家直接击败不记录。
  - 普通炸弹击败的怪物不记录；戒指效果（如 Napalm Ring）触发的嵌套爆炸击败记录为事件，且武器字段置空；同一怪物只记录一次。
  - `category` 映射：`MineShaft`（普通矿洞、骷髅洞穴、采石场矿洞）为 `cave`，`VolcanoDungeon` 为 `dungeon`，其他所有地点为 `other`。
  - `floor_level`：普通矿洞为 `mineLevel`（1~120）；骷髅洞穴为 `mineLevel - 120`（从 1 开始）；采石场矿洞（`77377`）为 1；火山地牢为 `VolcanoDungeon.level`（1~10）；其他地点为 `null`。
  - `monster_id` 取 `Monster.Name` 内部名，`monster_name` 取怪物显示名称。
  - `weapon` / `weapon_id` 取击败时玩家手持的 `MeleeWeapon` 或 `Slingshot`：近战武器记录显示名称、`QualifiedItemId` 与 `MeleeWeapon.getItemLevel()`；弹弓记录显示名称、`QualifiedItemId`，`weapon_level` 为 0；空手、戒指效果及其他情况武器字段为 `null`、`weapon_level` 为 0。
  - Prefix 记录怪物所在相关地点的 `debris` 数量快照；Postfix 收集本次击败新增的全部实际掉落（包括怪物自身掉落、额外掉落、戒指/书/秘密纸条/稀有物品/神秘盒/硬模式追加掉落等），按 `item_id + quality` 合并数量；无掉落仍记录事件；金币类掉落按物品 `(O)GoldCoin` 记录。嵌套戒指效果击败的掉落区间会从外层事件中排除，避免重复归属。

### `PassOutPatches.cs`

- **所属事件**：玩家晕倒/击倒事件（`player_fainted`，`category = exhausted` 或 `late_night`）
- **概要**：在 `Farmer.startToPassOut()` 执行前记录本地玩家晕倒发生时的分类、地点层数、体力与生命值快照。
- **对外暴露的事件方法**：`PlayerPassedOut`（`EventHandler<PlayerFaintedTriggerEventArgs>`），由 `PlayerFaintedEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏且为本地玩家 `Game1.player` 时触发；多人联机不记录。
  - 按 `Game1.timeOfDay >= 2600` 分类：满足为 `late_night`（熬夜晕倒），否则为 `exhausted`（疲劳累晕）；体力 ≤ -15 且时间 ≥ 26:00 时优先 `late_night`。
  - 事件时间、地图名称与玩家瓦片坐标在晕倒动画开始前记录；`floor_level` 沿用怪物事件的洞穴层数规则。
  - 记录触发时实际体力值（可保留负值）与实际生命值；不携带怪物来源。实际金币损失由监听器结合 `PlayerMoneyChangedPatches` 与 `DayStarted` 延迟写入。

### `KnockedOutPatches.cs`

- **所属事件**：玩家晕倒/击倒事件（`player_fainted`，`category = knocked_out`）
- **概要**：在 `Farmer.takeDamage(int, bool, Monster)` 执行前后检测本地玩家生命值归零或被复活效果救回并触发击倒事件。
- **对外暴露的事件方法**：`PlayerKnockedOut`（`EventHandler<PlayerFaintedTriggerEventArgs>`），由 `PlayerFaintedEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏且为本地玩家时触发；覆盖怪物、炸弹、熔岩、陷阱、自伤等所有实际使生命值归零的来源。
  - Prefix 记录受伤前生命值与 `hasUsedDailyRevive` 状态；Postfix 检测 `health <= 0` 或当日复活状态由未使用变为已使用（如凤凰戒指救回）时触发。
  - 触发时 `Game1.timeOfDay >= 2600` 不记录 `knocked_out`，按游戏实际流程由熬夜晕倒记录为 `late_night`。
  - 怪物伤害时记录怪物内部名称与显示名称（`monster_id` / `monster_name`），非怪物伤害置为 `null`；触发时生命值统一记录为 0，体力记录实际值。
  - `IsRevived` 标记是否被复活效果救回；复活救回由监听器立即写入且无损失物品/金币，普通击倒等待损失结算。

### `PlayerMoneyChangedPatches.cs`

- **所属事件**：玩家晕倒/击倒事件（`player_fainted`，辅助捕获金币损失）
- **概要**：在 `Farmer.Money` 属性设置前后检测本地玩家金币减少并触发金币变化事件。
- **对外暴露的事件方法**：`MoneyChanged`（`EventHandler<PlayerMoneyChangedEventArgs>`），由 `PlayerFaintedEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏且为本地玩家时触发；仅在设置后金币数量小于设置前时触发。
  - 监听器仅在存在待结算晕倒事件时将其作为晕倒扣款处理，并写入金币损失行（`item_id = (O)GoldCoin`、`item_name = 金币`、`quantity = 损失金额`、`quality = 0`）；其他金币变化不影响事件记录。

### `DeathLossSettledPatches.cs`

- **所属事件**：玩家晕倒/击倒事件（`player_fainted`，辅助捕获击倒损失）
- **概要**：在 `Event.DefaultCommands.ShowItemsLost` 执行后读取击倒结算后的实际丢失物品与当前金币并触发损失结算事件。
- **对外暴露的事件方法**：`DeathLossSettled`（`EventHandler<DeathLossSettledEventArgs>`），由 `PlayerFaintedEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏且本地玩家存在待结算击倒事件时由监听器采用；其他调用忽略。
  - 从 `Game1.player.itemsLostLastDeath` 读取实际丢失物品，按 `item_id + quality` 合并数量，使用真实 `QualifiedItemId`、显示名称、数量与品质。
  - 监听器根据击倒触发前金币与结算后金币差值计算实际金币损失，并以 `(O)GoldCoin` / `金币` / 金额 / 品质 0 追加损失行；若在结算前退出游戏，本次事件不写入。

### `BundleCompletedPatches.cs`

- **所属事件**：里程碑事件（`milestone_event`，`category = community_center`，贡献包完成）
- **概要**：在 `JunimoNoteMenu.receiveLeftClick(int, int, bool)` 执行前后对比 `CommunityCenter.bundleRewards` 标记，检测本地玩家本次点击完成的贡献包（含材料贡献包、金币贡献包与废弃 Joja 超市的缺失礼包），并解析奖励物品或解锁奖励。
- **对外暴露的事件方法**：`BundleCompleted`（`EventHandler<MilestoneEventArgs>`），由 `MilestoneEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏且为本地玩家时触发；不逐个记录投入的材料，仅在一次点击使贡献包完成时记录一条里程碑事件。
  - 贡献包序号取 `bundleRewards` 新增为 `true` 的 `bundleIndex`；贡献包显示名称与奖励描述从 `Data/Bundles` 读取，区域编号由数据键前缀解析，区域名称取 `CommunityCenter.getAreaDisplayNameFromNumber`。
  - 普通贡献包的奖励描述按 `Data/Bundles` 标准物品描述解析为 `item` 奖励行（含金币贡献包的物品奖励）；缺失礼包（区域 6）额外追加 `unlock` 奖励 `ccMovieTheater` / `电影院`，不产生区域完成事件。
  - 贡献包完成时同时记录所在区域的 `area_id` / `area_name`；位置、时间取点击完成时玩家当前游戏状态。

### `AreaCompletedPatches.cs`

- **所属事件**：里程碑事件（`milestone_event`，`category = community_center`，区域完成与社区中心整体完成）
- **概要**：在 `CommunityCenter.markAreaAsComplete(int)` 执行前后检测区域由未完成变为完成，记录区域完成及对应的解锁奖励，并判断是否所有区域均已完成。
- **对外暴露的事件方法**：`AreaCompleted`（`EventHandler<AreaCompletedEventArgs>`），由 `MilestoneEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏且为本地玩家时触发；仅在 `areasComplete[area]` 由 `false` 变为 `true` 时触发，重复标记不重复记录。
  - 区域编号 `0~5` 对应社区中心六个区域；区域解锁奖励记录为 `unlock` 奖励行：`ccPantry`/`温室`、`ccCraftsRoom`/`桥梁`、`ccFishTank`/`淘金`、`ccBoilerRoom`/`矿车`、`ccVault`/`巴士`、`ccBulletinThankYou`/`公告栏感谢信`。
  - 当本次完成后 `areAllAreasComplete()` 为 `true` 时，监听器在同一触发时刻先写入区域完成事件，再写入一条详情字段全部为空、无奖励的社区中心整体完成事件。
  - 废弃 Joja 超市（区域 6）的缺失礼包不走 `markAreaAsComplete`，不产生区域完成事件；整体完成以最后一个社区中心区域完成、`markAreaAsComplete` 执行时为准。

### `JojaMembershipPatches.cs`

- **所属事件**：里程碑事件（`milestone_event`，`category = joja`，Joja 会员入会）
- **概要**：在 `JojaMart.answerDialogue(Response)` 执行前后检测本地玩家确认支付 5000 金币成为 Joja 会员并触发事件。
- **对外暴露的事件方法**：`JojaMembershipPurchased`（`EventHandler<MilestoneEventArgs>`），由 `MilestoneEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏且回答 `JojaSignUp_Yes`、金币充足并实际扣除 `JojaMart.JojaMembershipPrice`（5000）时触发；金币不足或取消不记录。
  - 事件在点击确认支付成功、金币扣除当下记录，位置取玩家当前所在 JojaMart 地图与瓦片坐标；`project_id = jojaMember`、`project_name = Joja 会员`，不记录花费金额与奖励。

### `JojaProjectPatches.cs`

- **所属事件**：里程碑事件（`milestone_event`，`category = joja`，Joja 社区发展项目完成）
- **概要**：在 `JojaCDMenu.receiveLeftClick(int, int, bool)` 执行前后对比项目复选框状态，检测本地玩家本次点击成功购买完成的项目。
- **对外暴露的事件方法**：`JojaProjectPurchased`（`EventHandler<MilestoneEventArgs>`），由 `MilestoneEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏且复选框由未完成变为 `complete`（金币扣除成功）时触发；金币不足或点击已完成项目不记录。
  - 项目映射：索引 0 为 `jojaVault`/`巴士`、1 为 `jojaBoilerRoom`/`矿车`、2 为 `jojaCraftsRoom`/`桥梁`、3 为 `jojaPantry`/`温室`、4 为 `jojaFishTank`/`淘金`。
  - 每个项目完成记录一条事件；在点击确认支付成功、金币扣除当下记录，位置取玩家当前所在 JojaMart 地图与瓦片坐标，不记录花费金额与奖励。

### `JojaMovieTheaterPatches.cs`

- **所属事件**：里程碑事件（`milestone_event`，`category = joja`，Joja 路线购买电影院）
- **概要**：在 `JojaMart.buyMovieTheater(int)` 执行前后检测本地玩家确认支付 500000 金币购买电影院并触发事件。
- **对外暴露的事件方法**：`JojaMovieTheaterPurchased`（`EventHandler<MilestoneEventArgs>`），由 `MilestoneEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏且回答确认（`response == 0`）、金币充足并实际扣除 500000 金币时触发；金币不足或取消不记录。
  - 事件在点击确认支付成功、金币扣除当下记录，位置取玩家当前所在 JojaMart 地图与瓦片坐标；`project_id = jojaMovieTheater`、`project_name = 电影院`，不记录花费金额与奖励。

### `MachineHarvestPatches.cs`

- **所属事件**：手工制品收获事件（`artisan_goods_harvest`，`category = artisan_goods`，普通机器）
- **概要**：在 `Object.CheckForActionOnMachine(Farmer, bool)` 执行前后对比本地玩家背包变化，记录实际收入背包的机器产物与来源机器。
- **对外暴露的事件方法**：`ArtisanGoodsHarvested`（`EventHandler<ArtisanGoodsHarvestEventArgs>`），由 `ArtisanGoodsHarvestEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏（`Context.IsMultiplayer` 为 `false`）、交互者为本地玩家 `Game1.player` 且非 `justCheckingForActivity` 时记录；背包已满导致产物无法收入背包时不记录。
  - 覆盖所有使用 `readyForHarvest` / `heldObject` 且走 `Object.CheckForActionOnMachine` 的机器（酒桶、罐头瓶、宝石复制机、熔炉、重型熔炉、木炭窑、回收机、种子生产器、奶酪机、蛋黄酱机、织布机、产油机、脱水机、熏鱼机、碎骨机、史莱姆压榨机、鱼饵制造机、分解机、铁砧、晶球破碎机、咖啡机、树液采集器、蜂房、蘑菇日志、蚯蚓箱、木桶 Cask 等）。
  - Prefix 在机器存在产物时记录交互前背包快照；Postfix 根据背包前后增量取实际收入背包的物品，因此 `RecalculateOnCollect` 最终产物、陈酿后品质与种子生产器多产物均按实际获得记录。
  - 来源机器 `machine_id` 取机器 `QualifiedItemId`，`machine_name` 取机器显示名称；不记录投入原料与机器瓦片坐标，位置沿用玩家当前地图与玩家瓦片。
  - 内部共享本地玩家判断、机器信息获取与背包增量收集方法供蟹笼、碎木机与鱼塘补丁复用。

### `CrabPotHarvestPatches.cs`

- **所属事件**：手工制品收获事件（`artisan_goods_harvest`，`category = artisan_goods`，蟹笼收取）
- **概要**：在 `CrabPot.checkForAction(Farmer, bool)` 执行前后对比本地玩家背包变化，记录实际收取的蟹笼产物与来源机器。
- **对外暴露的事件方法**：`ArtisanGoodsHarvested`（`EventHandler<ArtisanGoodsHarvestEventArgs>`），由 `ArtisanGoodsHarvestEventListener` 订阅。
- **需要注意的事项**：
  - 蟹笼重写了 `checkForAction`，不经过 `Object.CheckForActionOnMachine`，因此单独补丁；仅在单人游戏、本地玩家、`readyForHarvest` 为 `true` 且有 `heldObject` 时记录。
  - 只在产物成功收入背包时记录；背包已满收取失败不记录；收取空蟹笼（拿走蟹笼本体）不记录。
  - 按背包实际增量记录，`Book_Crabbing` 触发的双倍数量按实际收入数量记录；来源机器为蟹笼的 `QualifiedItemId` 与显示名称。

### `WoodChipperHarvestPatches.cs`

- **所属事件**：手工制品收获事件（`artisan_goods_harvest`，`category = artisan_goods`，碎木机收取）
- **概要**：在 `WoodChipper.checkForAction(Farmer, bool)` 执行前后对比本地玩家背包变化，记录实际收取的碎木机产物与来源机器。
- **对外暴露的事件方法**：`ArtisanGoodsHarvested`（`EventHandler<ArtisanGoodsHarvestEventArgs>`），由 `ArtisanGoodsHarvestEventListener` 订阅。
- **需要注意的事项**：
  - 碎木机重写了 `checkForAction` 并在产物完成时直接收取，不经过 `Object.CheckForActionOnMachine`，因此单独补丁；仅在单人游戏、本地玩家、`readyForHarvest` 为 `true` 且有 `heldObject` 时记录。
  - 只在产物成功收入背包时记录；背包已满收取失败不记录；按实际收入背包的物品、数量与品质记录，来源机器为碎木机的 `QualifiedItemId` 与显示名称。

### `FishPondHarvestPatches.cs`

- **所属事件**：手工制品收获事件（`artisan_goods_harvest`，`category = artisan_goods`，鱼塘收获）
- **概要**：在 `FishPond.doAction(Vector2, Farmer)` 执行前后对比本地玩家背包变化，记录实际收取的鱼塘产物与来源建筑。
- **对外暴露的事件方法**：`ArtisanGoodsHarvested`（`EventHandler<ArtisanGoodsHarvestEventArgs>`），由 `ArtisanGoodsHarvestEventListener` 订阅。
- **需要注意的事项**：
  - 鱼塘为建筑且通过 `doAction` 收取 `output` 产物，不走机器 `CheckForActionOnMachine`，因此单独补丁；仅在单人游戏、本地玩家且交互前 `output` 非空时记录。
  - 只在产物成功收入背包时记录；背包已满收取失败不记录；向鱼塘投入需求物品导致背包减少时不记录。
  - 来源机器 `machine_id` 使用建筑类型标识 `Fish Pond`，`machine_name` 取建筑数据显示名称（如 `鱼塘`）。

### `FarmAnimalPettedPatches.cs`

- **所属事件**：家畜摸摸事件（`animal_petted`，`category = farm_animal`，FarmAnimal 摸摸）
- **概要**：在 `FarmAnimal.pet(Farmer, bool)` 执行前后检测本地玩家手动首次摸摸成功，记录动物类型、个体信息与好感度前后值。
- **对外暴露的事件方法**：`AnimalPetted`（`EventHandler<AnimalPettedEventArgs>`），由 `AnimalPettedEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏、本地玩家 `Game1.player` 手动摸摸（`is_auto_pet` 为 `false`）且摸摸前 `wasPet` 为 `false` 时记录；摸摸后 `wasPet` 变为 `true` 才触发事件。
  - 自动抚摸机 `(BC)272` 的 `is_auto_pet = true` 摸摸、黄金动物饼干喂食、点击已摸摸家畜打开信息界面、19:00 后动物睡觉无法摸摸、背包/条件不满足等未产生摸摸效果的情况均不记录。
  - `animal_type_id` 取 `FarmAnimal.type.Value`，`animal_type_name` 取 `displayType`，`animal_name` 取 `FarmAnimal.Name`，`animal_unique_id` 取 `myID.Value` 文本；`friendship_before` / `friendship_after` 取摸摸前后 `friendshipTowardFarmer` 实际值。
  - 每只家畜每天首次手动摸摸记录一条事件；猫、狗等宠物由 `PetPettedPatches` 处理，马没有摸摸机制与好感度字段，不记录。

### `PetPettedPatches.cs`

- **所属事件**：家畜摸摸事件（`animal_petted`，`category = farm_animal`，猫、狗等 Pet 摸摸）
- **概要**：在 `Pet.checkAction(Farmer, GameLocation)` 执行前后检测本地玩家每日首次摸摸宠物成功，记录宠物类型、个体信息与好感度前后值。
- **对外暴露的事件方法**：`AnimalPetted`（`EventHandler<AnimalPettedEventArgs>`），由 `AnimalPettedEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏、本地玩家 `Game1.player` 交互、当日尚未摸摸过（`lastPetDay` 不等于当天）且 `checkAction` 返回 `true` 时记录；重复点击宠物不记录。
  - `animal_type_id` 取 `petType.Value`（如 `Cat`、`Dog`），`animal_type_name` 取宠物数据显示名称（本地化），`animal_name` 取宠物名字，`animal_unique_id` 取 `petId` GUID 文本。
  - `friendship_before` / `friendship_after` 记录 `friendshipTowardFarmer` 前后值；游戏首次摸摸通过互斥锁回调加 12 点好感，若回调尚未执行则按游戏规则 `min(1000, 前值 + 12)` 计算后值，当日已授予过好感时后值等于前值。
  - 宠物换帽子、使用蝴蝶粉等交互仍可能触发正常摸摸；马没有摸摸机制与好感度字段，不记录。

### `MilkPailHarvestPatches.cs`

- **所属事件**：家畜产物收集事件（`animal_produce_collected`，`category = farm_animal`，挤奶桶收取）
- **概要**：在 `MilkPail.DoFunction(...)` 执行前后对比本地玩家背包变化，记录实际收取的产物与来源动物。
- **对外暴露的事件方法**：`AnimalProduceCollected`（`EventHandler<AnimalProduceCollectedEventArgs>`），由 `AnimalProduceCollectedEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏、本地玩家 `Game1.player` 使用挤奶桶且存在可收取产物`currentProduce` 时记录；背包已满导致 `addItemToInventoryBool` 失败时不记录。
  - Prefix 记录 `MilkPail.animal` 与交互前背包快照；Postfix 按背包实际增量取产物的 `QualifiedItemId`、显示名称、数量与品质（黄金动物饼干双倍数量按实际获得记录）。
  - 来源动物信息取 `type.Value`、`displayType`、`Name` 与 `myID.Value` 文本；不记录工具、来源方式与好感度变化。

### `ShearsHarvestPatches.cs`

- **所属事件**：家畜产物收集事件（`animal_produce_collected`，`category = farm_animal`，剪刀收取）
- **概要**：在 `Shears.DoFunction(...)` 执行前后对比本地玩家背包变化，记录实际收取的产物与来源动物。
- **对外暴露的事件方法**：`AnimalProduceCollected`（`EventHandler<AnimalProduceCollectedEventArgs>`），由 `AnimalProduceCollectedEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏、本地玩家使用剪刀且存在可收取产物时记录；背包已满等收取失败不记录。
  - 按交互前后背包实际增量与来源动物信息创建事件数据；来源动物信息取 `type.Value`、`displayType`、`Name` 与 `myID.Value` 文本。

### `AnimalProduceGroundPatches.cs`

- **所属事件**：家畜产物收集事件（`animal_produce_collected`，`category = farm_animal`，地面过夜产物与松露）
- **概要**：在 `GameLocation.checkAction(...)` 执行前后对比目标瓦片物体与玩家背包变化，获取本地玩家实际拾取的地面过夜家畜产物与松露。
- **对外暴露的事件方法**：`AnimalProduceCollected`（`EventHandler<AnimalProduceCollectedEventArgs>`），由 `AnimalProduceCollectedEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏、本地玩家成功拾取 `IsSpawnedObject` 且属于 `FarmAnimalHarvestType.DropOvernight` 产物列表（`ProduceItemIds` / `DeluxeProduceItemIds`）的物品或松露 `(O)430` 时记录；排除任务物品、`HasBeenInInventory` 物品与无效物品。
  - 地面/自动采集器无法关联具体动物，`animal_type_id`、`animal_type_name`、`animal_name`、`animal_unique_id` 均写入 `NULL`。
  - 与 `ForagePickupPatches` 配合：单人游戏中过夜产物与松露不再写入 `forage_collected`，由本补丁记录到 `animal_produce_collected`。

### `AutoGrabberHarvestPatches.cs`

- **所属事件**：家畜产物收集事件（`animal_produce_collected`，`category = farm_animal`，自动采集器箱子取物）
- **概要**：在 `Object` 的自动采集器取物回调 `grabItemFromAutoGrabber(Item, Farmer)` 执行前后检测本地玩家成功从自动采集器箱子取出物品并触发事件。
- **对外暴露的事件方法**：`AnimalProduceCollected`（`EventHandler<AnimalProduceCollectedEventArgs>`），由 `AnimalProduceCollectedEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏、本地玩家 `Game1.player` 从自动采集器 `(BC)165` 的箱子取物、且 `couldInventoryAcceptThisItem` 为 `true`（背包可接受该物品）时记录；背包已满导致无法取出不记录。
  - 从自动采集器箱子取出的所有物品均记录，不限于动物产物；左键整组、右键单个/半组均按实际取出物品的 `QualifiedItemId`、显示名称、数量与品质记录。
  - 自动采集器在动物每日更新时自动放入箱子的过程不经过该回调，不记录；来源动物信息字段全部写入 `NULL`。

### `SkillLevelUpPatches.cs`

- **所属事件**：玩家技能升级事件（`skill_level_up`，`category = farming / fishing / foraging / mining / combat`）
- **概要**：在 `LevelUpMenu.RemoveLevelFromLevelList()` 执行后读取当前升级菜单的技能、等级与职业信息，记录玩家已确认的技能升级。
- **对外暴露的事件方法**：`SkillLevelUp`（`EventHandler<SkillLevelUpEventArgs>`），由 `SkillLevelUpEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏且 `Game1.player` 本地玩家确认升级时触发；普通等级通过点击升级菜单确认按钮（`okButtonClicked`）触发，5 级与 10 级在玩家点击选择职业后触发；玩家未打开或未确认升级菜单、直接退出游戏时不记录。
  - 仅记录技能索引 `0~4`：`0` farming、`1` fishing、`2` foraging、`3` mining、`4` combat；排除 `5` Luck 与 Mastery。`skill_id` 为技能索引字符串，`skill_name` 取 `Farmer.getSkillDisplayNameFromIndex`。
  - 一次经验增加跨越多级时，游戏会为每个新等级生成独立升级菜单，确认时每个等级各记录一条事件；`level_before` 取 `max(0, currentLevel - 1)`，`level_after` 取 `currentLevel`。
  - 5 级与 10 级选择职业后通过 `Farmer.getProfessionForSkill(skill, level)` 获取职业 ID，`profession_name` 取 `LevelUpMenu.getProfessionTitleFromNumber` 的本地化名称；非职业等级时职业字段为 `null`。
  - 时间与位置沿用确认时的当前游戏状态与玩家瓦片坐标。

### `BombExplosionPatches.cs`

- **所属事件**：炸弹爆炸事件（`bomb_exploded`，`category = cherry_bomb / bomb / mega_bomb`）
- **概要**：在 `GameLocation.explode(Vector2, int, Farmer, bool, int, bool)` 执行前后对比地点物体、地形、怪物与掉落快照，记录本地玩家放置的炸弹实际爆炸造成的被摧毁物与实际掉落。
- **对外暴露的事件方法**：`BombExploded`（`EventHandler<BombExplodedEventArgs>`），由 `BombExplodedEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏、本地玩家 `Game1.player` 放置的炸弹实际爆炸时触发；按爆炸半径识别炸弹：`3` → `(O)286` 樱桃炸弹（`cherry_bomb`）、`5` → `(O)287` 炸弹（`bomb`）、`7` → `(O)288` 大炸弹（`mega_bomb`）。排除半径为 `2` 的爆炸弹丸 `(O)441` 与 Napalm 戒指效果，以及怪物、环境等其他爆炸来源。
  - Prefix 记录爆炸前 `location.objects`、`terrainFeatures`（作物、树、果树、草）、怪物、相关地点 `debris` 快照；Postfix 只记录实际被移除的放置物、作物、树、果树、草和被炸死的怪物，未被移除或仅受损的不记录；其他 terrainFeatures 类型不记录。
  - 被摧毁物按 `target_type + target_id` 合并数量：放置物用 `QualifiedItemId` / 显示名称；作物用收获物 ID / 名称；树和果树用树木类型名称作为 `target_id` / `target_name`；草固定 `Grass` / `草`；怪物用 `Monster.Name` / 显示名称，`target_type` 分别为 `object`、`crop`、`tree`、`fruit_tree`、`grass`、`monster`。
  - 掉落物从相关地点新增 `debris` 中收集实际物品掉落（包括被摧毁石头/树木/草等的掉落以及被炸死怪物掉落），不记录纯视觉碎屑；按 `item_id` 合并数量，不记录品质。
  - 时间与位置沿用爆炸时的当前游戏状态与玩家瓦片坐标；不记录爆炸中心瓦片坐标。

### `NpcGiftPatches.cs`

- **所属事件**：NPC 送礼事件（`npc_gift`，`category = social`，`receiveGift` 流程）
- **概要**：在 `NPC.receiveGift(Object, Farmer, bool, float, bool)` 执行前后记录本地玩家向 NPC 成功送出礼物时的 NPC、礼物、喜好反应与回应文本。
- **对外暴露的事件方法**：`NpcGiftGiven`（`EventHandler<NpcGiftEventArgs>`），由 `NpcGiftEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏、本地玩家 `Game1.player` 作为送礼者且 `NPC.CanReceiveGifts()` 为 `true` 时记录；普通送礼被拒绝（每周/每日上限、已离婚、不可收礼、不可送礼物品等）不经过 `receiveGift`，不记录。
  - 覆盖玩家手动对话送礼以及事件脚本直接调用 `receiveGift`（如冬日星秘密送礼，`showResponse = false`）的情况。
  - 礼物 `item_id` / `item_name` / `quality` 取 `receiveGift` 收到的物品对象；`reaction` 由 `getGiftTasteForThisItem` 映射：`0` love、`2` like、`4` dislike、`6` hate、`7` special（星之果实茶）、`8` neutral。
  - `showResponse` 为 `true` 时读取 `GetGiftReaction` 推入 NPC `CurrentDialogue` 的实际回应文本写入 `response_text`；`showResponse` 为 `false` 的事件脚本送礼不记录回应文本，写入 `NULL`。
  - 花束 `(O)458` 与美人鱼吊坠 `(O)460` 不走 `receiveGift`，由 `NpcSpecialGiftPatches` 处理。

### `NpcSpecialGiftPatches.cs`

- **所属事件**：NPC 送礼事件（`npc_gift`，`category = social`，花束与美人鱼吊坠）
- **概要**：在 `NPC.tryToReceiveActiveObject(Farmer, bool)` 执行前后对比 NPC 关系状态，检测本地玩家成功赠送花束或美人鱼吊坠并触发事件。
- **对外暴露的事件方法**：`NpcGiftGiven`（`EventHandler<NpcGiftEventArgs>`），由 `NpcGiftEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏、本地玩家、非 `probe` 调用、当前手持物品为花束 `(O)458` 或美人鱼吊坠 `(O)460` 时检查。
  - 花束成功接受条件：关系状态由非 `Dating` 变为 `Dating`；美人鱼吊坠成功接受条件：关系状态由非 `Engaged` 变为 `Engaged` 且 `who.spouse == NPC.Name`；被拒绝、已送过、好感不足等关系状态未变化的情况不记录。
  - `reaction` 统一记录为 `special`；`response_text` 不记录，写入 `NULL`；不包含室友求婚物品等其他不走送礼流程的交互。

### `NpcFriendshipChangePatches.cs`

- **所属事件**：NPC 好感度变化事件（`npc_friendship_changed`，`category = social`）
- **概要**：在 `Farmer.changeFriendship(int, NPC)` 执行前后对比 NPC 实际好感度点数并记录变化来源，同时补充记录绕过该方法的枯萎花束分手与离婚直接修改。
- **对外暴露的事件方法**：`NpcFriendshipChanged`（`EventHandler<NpcFriendshipChangedEventArgs>`），由 `NpcFriendshipChangedEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏、本地玩家 `Game1.player` 作为变化对象且 NPC 存在于 `friendshipData` 中时记录；对比 `changeFriendship` 执行前后的实际 `Points`，仅当点数实际变化时触发，`friendship_change` 为变化后减变化前（包含友谊书 +10%、配偶 ×0.66、礼物品质/生日倍率及上下限截断后的实际值）。
  - 无实际变化不记录：达到好感度上限、最低为 0 截断、已离婚 NPC 正向增加、未理解矮人语时矮人拒绝增加、在好感度上限处增加后仍为 0 等；首次创建 `friendshipData`（村民 0、子女 250）不记录；子女（`Child`）包含在内，宠物猫狗与马的好感度不在 `friendshipData` 中，不记录。
  - 覆盖全部 `changeFriendship` 来源并记录英文 `change_reason`（括号内为中文含义）：`talk`（每日首次对话、子女对话）、`gift`（送礼，含事件脚本 `receiveGift`）、`bouquet`（接受花束）、`engagement`（接受求婚）、`proposal_rejected`（求婚被拒）、`kiss`（亲吻配偶）、`quest`（任务奖励，含交付、丢失物品、秘密任务、社交任务与 Lewis 短裤任务）、`special_order`（特别订单好感奖励）、`event`（事件脚本 `friendship` 命令、对话选项与 `friend_` 附加参数）、`festival`（花舞节邀请、Luau 汤、沙漠节 Jas 冰淇淋）、`trash_can`（翻垃圾桶被 NPC 看到）、`slingshot`（弹弓击中 NPC）、`spouse_jealousy`（配偶嫉妒）、`spouse_monster`（配偶在农舍击杀怪物）、`mail`（社区中心公告板感谢信）、`trigger_action`（触发器行动 `AddFriendshipPoints`）、`daily_decay`（每日未对话自动衰减）、`weekly_gift_bonus`（每周送礼达到 2 次后的 +10）、`breakup`（枯萎花束分手直接压低好感度）、`divorce`（离婚直接清零好感度）、`house_upgrade`（潘姆房屋升级奖励）与 `other`（其他未归类来源，如调试命令）。
  - 每日自动结算全部记录：`Farmer.resetFriendshipsForNewDay` 内的未对话衰减记为 `daily_decay`，其中调用的 `Farmer.updateFriendshipGifts` 每周送礼奖励记为 `weekly_gift_bonus`；离婚与枯萎花束分手通过对比交互前后 `Points` 记录 `divorce`、`breakup`，不经过 `changeFriendship`。
  - 与现有事件同时记录：送礼同时产生 `npc_gift` 与该事件；特别订单完成同时产生 `quest_event` 的好感奖励与该事件；接受花束/吊坠同时产生 `npc_gift`（`special`）与该事件（+25/+1）。
  - 测试环境使用控制台调试命令（如 `friendall`、`marry`、`engaged`）触发的好感度变化也会被记录为 `other`；`friend` 调试命令直接赋值 `Points` 不经过 `changeFriendship` 或上述直接修改补丁，不记录。

### `NpcHeartEventPatches.cs`

- **所属事件**：NPC 红心事件（`npc_heart_event`，`category = social`）
- **概要**：在 `GameLocation.startEvent(Event)` 执行后确认事件已开始，解析事件来源 `Data\Events` 键中的 `f <NPC> <好感度点数>` 前置条件，获取参与 NPC、好感度门槛点数与对应心级并触发事件。
- **对外暴露的事件方法**：`NpcHeartEventStarted`（`EventHandler<NpcHeartEventEventArgs>`），由 `NpcHeartEventEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏、本地玩家存在、`Game1.eventUp` / `Game1.eventOver` 原本为 `false`（`startEvent` 未提前返回）且事件实际成为 `currentEvent` 时记录；节日、婚礼、回忆事件忽略。
  - 仅处理 `Event.fromAssetName` 为 `Data\Events\...` 的事件，并按 `Event.id` 匹配事件数据键第一段（`Event.SplitPreconditions`）；只收集非取反的 `f <NPC> <点数>` 条件，没有任何 `f` 条件的事件不记录（如无好感条件的事件、多阶段事件链后续仅 `e` 前置的事件等）；无 `f` 条件的在场 `p <NPC>` 不写入。
  - 支持多个 `f` 条件的事件（含 10 心群组事件与不同门槛的多 NPC 事件），每个 NPC 生成一条详情；`heart_level_event` 按 `heart_points / 250` 向下取整（如 Linus 50 → 0、Shane 1700 → 6）。
  - NPC 显示名称通过 `NPC.GetDisplayName` 获取，无法获取时回退为内部名。
  - 事件开始播放即触发（跳过或中途退出也算触发过）。

### `PlayerOutfitChangedPatches.cs`

- **所属事件**：玩家穿搭事件（`player_outfit_changed`，`category = hat / ring / clothes / shoes`）
- **概要**：在会修改玩家装备槽的界面与操作入口执行前后对比本地玩家 6 个装备槽（帽子、左右戒指、上衣、裤子、鞋子）的物品引用，检测实际变化并触发事件。
- **对外暴露的事件方法**：`PlayerOutfitChanged`（`EventHandler<PlayerOutfitChangedEventArgs>`），由 `PlayerOutfitChangedEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏、本地玩家 `Game1.player` 存在时记录；通过操作前后 `Item` 引用对比识别变化，引用未变化不触发。
  - 覆盖入口：`InventoryPage.receiveLeftClick`、`TailoringMenu.receiveLeftClick`、`ForgeMenu.receiveLeftClick`、`DesertFestival.ReceiveMakeOver(int)`、`Farmer.dayupdate`（被诅咒假人夜间互换）、`Farmer.changeHat(int)`、`Mannequin.updateWhenCurrentLocation`（与普通人体模型互换，仅在 `changeMutex.IsLockHeld()` 时记录）与 `DebugCommands.DefaultHandlers.SkullGear`；读档/新游戏时旧服装字段迁移与角色创建初始化不经过上述入口，不记录。
  - `category` 按槽位映射：帽子为 `hat`；左/右戒指为 `ring`；上衣/裤子为 `clothes`；鞋子为 `shoes`；不记录具体槽位，`item_id` 的 `QualifiedItemId` 前缀（`(H)`、`(R)`、`(S)`、`(P)`、`(B)`）可区分具体物品类别。
  - 一个入口同时改变多个槽位时为每个变化槽位各触发一条事件（如沙漠节化妆、与人体模型互换）；穿戴、替换、脱下均记录，脱下时 `item_id` / `item_name` 为 `null`，原槽位为空时 `previous_item_id` / `previous_item_name` 为 `null`。
  - 不记录染色/颜色变化、物品品质与合成戒指组件。

### `TvWatchedPatches.cs`

- **所属事件**：看电视事件（`tv_watched`，`category = entertainment`）
- **概要**：在 `TV.selectChannel(Farmer, string)` 执行前后根据玩家选择的频道回答与绿雨状态解析实际播放的电视节目并触发事件。
- **对外暴露的事件方法**：`TvWatched`（`EventHandler<TvWatchedEventArgs>`），由 `TvWatchedEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏、本地玩家 `Game1.player` 选择频道时记录；`(Leave)` 离开电视不记录；无法识别的频道回答不记录。
  - 频道回答映射：`Weather` → `weather`（天气预报）、`Fortune` → `fortune`（运势占卜）、`Livin'` → `livin_off_the_land`（离地生活）、`The` → `queen_of_sauce`（酱料女皇，周日新菜谱与周三重播合并）、`Fishing` → `fishing`（钓鱼频道）、`???` → `cursed_doll`（`???`）。
  - 绿雨天 `Game1.IsGreenRainingHere()` 为 `true` 时，除 `(Leave)` 外选择任意频道选项都按实际播放的绿雨雪花屏记录：`program_id = green_rain`、`program_name = 绿雨雪花屏`；绿雨天选择 `(Leave)` 仍不记录。
  - 同一天重复观看同一频道每次记录一条；不记录节目内容文本，仅通过通用事件 `game_time` 记录观看时间。

### `HomeDecorationPatches.cs`

- **所属事件**：装修事件（`home_decoration`，`category = furniture / wallpaper / flooring`）
- **概要**：在 `Furniture.placementAction(GameLocation, int, int, Farmer)` 与 `Wallpaper.placementAction(GameLocation, int, int, Farmer)` 执行后检测本地玩家在室内成功放置家具、壁纸或地板并触发事件。
- **对外暴露的事件方法**：`HomeDecorationPlaced`（`EventHandler<HomeDecorationEventArgs>`），由 `HomeDecorationEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏、本地玩家 `Game1.player`、当前所在地点为室内（`location.IsOutdoors == false`）且 `placementAction` 返回 `true` 时触发；户外放置、放置失败、非本地玩家与其他地点放置不记录。
  - 家具（`Furniture` 及其子类）分类为 `furniture`；`Wallpaper` 按 `isFloor` 分为 `wallpaper`（壁纸）与 `flooring`（地板）；`item_id` 取物品 `QualifiedItemId`（前缀 `(F)`、`(WP)`、`(FL)`），`item_name` 取显示名称。
  - 覆盖从背包新放、家具目录购买后放置以及挪动已有家具后重新放下；拿起/移除不记录；房屋升级时的家具移动与新增（`moveObjectsForHouseUpgrade`、`setMapForUpgradeLevel` 等）不经过这两个入口，不记录。
  - 事件不携带瓦片坐标；`GameEvent.TileX` / `TileY` 由监听器取玩家所在瓦片 `Game1.player.TilePoint`，`LocationName` 取当前地图。

### `PhoneCallPatches.cs`

- **所属事件**：通电话事件（`phone_call`，`category = outgoing / incoming`）
- **概要**：在 `GameLocation.answerDialogueAction(string, string[])` 执行后识别电话第二级事项选择，在 `DefaultPhoneHandler.TryHandleOutgoingCall(string)` 执行后识别无第二级事项的号码拨通，在 `Phone.HandleIncomingCall(string)` 执行后识别成功接听来电，并触发通电话事件。
- **对外暴露的事件方法**：`PhoneCallOccurred`（`EventHandler<PhoneCallEventArgs>`），由 `PhoneCallEventListener` 订阅。
- **需要注意的事项**：
  - 仅在单人游戏、本地玩家 `Game1.player` 存在时记录；在拨号或事项菜单中选择「挂断」、按 ESC/关闭菜单退出、拨通失败与来电未接听均不记录。
  - 外拨 Robin（`Carpenter`）、Clint（`Blacksmith`）、Pierre（`SeedShop`）、Marnie（`AnimalShop`）：在第二级事项菜单选择具体事项时记录，`category = outgoing`，`action_id` 为游戏原始选项键（如 `Carpenter_HouseCost`、`SeedShop_CheckSeedStock`），`action_name` 为固定中文名称；被叫 NPC 通过选项键前缀的号码标识映射。
  - 外拨 Gus（`Saloon`）与 Marlon（`AdventureGuild`）：没有第二级事项菜单，在 `TryHandleOutgoingCall` 返回 `true` 时立即记录，`action_id` 为原始号码键 `Saloon` / `AdventureGuild`，`action_name` 分别为 `询问营业与今日菜品` / `找回矿洞丢失物品`。
  - 来电：在 `Phone.HandleIncomingCall` 返回 `true`（玩家成功接听响铃电话）时记录，`category = incoming`，`action_id` 为 `Data\IncomingPhoneCalls` 原始键（原版为 `0`~`7`），`action_name` 为固定中文主题；无法识别的键回退为来电显示名或原始键。来电人取 `Data\IncomingPhoneCalls` 的 `FromNpc` / `FromDisplayName`：有 `FromNpc` 时记录 `npc_id` 与显示名，仅有显示名（如 Bear）时 `npc_id` 为 `null`、`npc_name` 为显示名，无身份信息时均为 `null`。
  - 事件不携带瓦片坐标；`GameEvent.TileX` / `TileY` 由监听器取玩家所在瓦片 `Game1.player.TilePoint`，`LocationName` 取当前地图。

### `CalendarViewedPatches.cs`

- **所属事件**：看日历事件（`calendar_viewed`，`category = billboard / furniture`）
- **概要**：在 `GameLocation.performAction(string[], Farmer, Location)` 与 `Furniture.checkForAction(Farmer, bool)` 执行后检测本地玩家打开日历菜单并触发看日历事件。
- **对外暴露的事件方法**：`CalendarViewed`（`EventHandler<CalendarViewedEventArgs>`），由 `CalendarViewedEventListener` 订阅。
- **需要注意的事项**：
  - 仅处理单人游戏且为本地玩家 `Game1.player`；`performAction` 仅在 `action[0] == "Billboard"`、非每日任务板参数 `"3"` 且返回 `true` 时记录为 `billboard`；每日任务板（`Billboard 3`）不记录。
  - `Furniture.checkForAction` 仅在点击日历家具 `(F)1402`、`justCheckingForActivity` 为 `false` 且返回 `true` 时记录为 `furniture`；其他家具与仅检查互动不记录。
  - 每次打开日历菜单记录一条；点击具体日期、关闭日历不触发；窗口大小调整重建 `Billboard` 菜单不经过上述入口，不重复记录。
  - 事件不携带瓦片坐标；`GameEvent.TileX` / `TileY` 由监听器取玩家所在瓦片 `Game1.player.TilePoint`，`LocationName` 取当前地图。
