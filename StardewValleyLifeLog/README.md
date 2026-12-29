# StardewValleyLifeLog（Mod 项目）

Mod 源码项目目录。子模块的文件说明见各自目录下的 `README.md`。

## 文件

| 文件 | 说明 |
| --- | --- |
| `ModEntry.cs` | SMAPI 入口 `ModEntry : Mod`；在 `Entry` 中先调用 `UiRuntime.Initialize(helper, Monitor)` 初始化界面运行时，再创建 `Harmony` 并 `PatchAll` 应用 `Events/HarmonyPatches/` 与 `UI/` 补丁，订阅 `GameLaunched` 调用 `Database.Initialize`，初始化成功后调用 `GameEventService.Start()` 启动后台事件写入线程；订阅 `AppDomain.CurrentDomain.ProcessExit` 调用 `GameEventService.Shutdown` 等待队列剩余事件写入（5 秒超时）；创建 `GameEventService`，创建注入该服务的 `NpcDialogueEventListener`、`HoeDiggingEventListener`、`ItemPurchasedEventListener`、`ItemSoldEventListener`、`TrashCanSearchEventListener`、`CropPlantingEventListener`、`CropWateringEventListener`、`CropFertilizingEventListener`、`TreePlantingEventListener`、`GrassPlantingEventListener`、`CropHarvestEventListener`、`FishCaughtEventListener`、`ForageCollectedEventListener`、`TreeChoppedEventListener`、`OreMinedEventListener`、`MuseumDonationEventListener`、`QuestEventListener`、`ItemCraftedEventListener`、`ItemCookedEventListener`、`MonsterDefeatedEventListener`、`PlayerFaintedEventListener`、`MilestoneEventListener`、`ArtisanGoodsHarvestEventListener`、`AnimalPettedEventListener`、`AnimalProduceCollectedEventListener`、`SkillLevelUpEventListener`、`BombExplodedEventListener`、`NpcGiftEventListener`、`NpcFriendshipChangedEventListener`、`NpcHeartEventEventListener`、`PlayerOutfitChangedEventListener`、`TvWatchedEventListener`、`HomeDecorationEventListener`、`PhoneCallEventListener` 与 `CalendarViewedEventListener` 并分别调用 `Register()`，同时输出加载成功日志 |
| `manifest.json` | SMAPI 清单。包含 Mod 名称、作者、版本、描述、唯一 ID（`GHTlinyu.StardewValleyLifeLog`）、入口程序集与最低 SMAPI 版本；`EntryDll` 必须与输出程序集 `StardewValleyLifeLog.dll` 保持一致 |
| `StardewValleyLifeLog.csproj` | 目标框架（`net6.0`）与包依赖 |
