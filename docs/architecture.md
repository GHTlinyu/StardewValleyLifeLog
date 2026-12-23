# 架构说明

> 本文件描述**当前实际实现**和已确定的架构设计，随代码同步更新。

## 当前状态

- 单项目 SMAPI Mod，目标框架 `net6.0`。
- 启动流程：SMAPI 读取 `manifest.json` → 加载 `StardewValleyLifeLog.dll` → 调用 `ModEntry.Entry(IModHelper helper)` → 创建 `Harmony` 实例并 `PatchAll` 应用 `Events/HarmonyPatches/` 中的补丁 → 订阅 `GameLaunched` 并在触发时调用 `Database.Initialize(helper.DirectoryPath, Monitor)` → 创建 `GameEventService(Monitor)`，创建注入该服务的 `NpcDialogueEventListener(helper, Monitor, gameEventService)`、`HoeDiggingEventListener(helper, Monitor, gameEventService)`、`ItemPurchasedEventListener(helper, Monitor, gameEventService)`、`ItemSoldEventListener(helper, Monitor, gameEventService)` 与 `TrashCanSearchEventListener(helper, Monitor, gameEventService)` 并分别调用 `Register()`，然后 `Monitor.Log(...)` 输出一条加载成功日志。
- 目前已实现的事件监听：`NpcDialogueEventListener` 监听 NPC 对话事件，将可映射信息写入 `GameEvent`，无法映射的对话对象与对话内容随日志输出，并调用 `GameEventService.SaveNpcDialogueEvent` 直接通过 Repositories 写入 `game_events` 与 `npc_dialogue_event_details` 表；`HoeDiggingEventListener` 监听锄头挖掘事件，`GameEvent.EventType` 为 `hoe_digging`，`GameEvent.Category` 为行为分类（`tillage` 开垦：新增 `HoeDirt` 且地点可播种；`artifact_spot` 远古斑点；`wild_digging` 野外挖掘：地点不可播种且地形发生变化，包括不可种植地点锄出 `HoeDirt`；`empty_dig` 空挖），并调用 `GameEventService.SaveHoeDiggingEvent` 写入 `game_events`、`hoe_digging_event_details`（锄头等级、消耗体力、是否蓄力）与 `hoe_digging_event_drops`（物品掉落，同一物品与品质合并数量）表；`ItemPurchasedEventListener` 监听物品购买事件（普通商店物品、建筑、动物），`GameEvent.EventType` 为 `item_purchased`，`GameEvent.Category` 为 `economy`，调用 `GameEventService.SaveItemPurchasedEvent` 写入 `game_events` 与 `item_purchased_event_details`（商品、数量、品质、实际单价/总价、商店信息）表；`ItemSoldEventListener` 监听物品出售事件（商店出售、出货箱次日结算），`GameEvent.EventType` 为 `item_sold`，`GameEvent.Category` 为 `economy`，调用 `GameEventService.SaveItemSoldEvent` 写入 `game_events` 与 `item_sold_event_details`（商品、数量、品质、实际单价/总价、交易渠道与商店信息）表；`TrashCanSearchEventListener` 监听翻垃圾桶事件，`GameEvent.EventType` 为 `trash_can_search`，`GameEvent.Category` 为 `exploration`，调用 `GameEventService.SaveTrashCanSearchEvent` 写入 `game_events` 与 `trash_can_search_event_details`（垃圾桶 ID、物品结果、超级成功状态、目击 NPC、好感度变化）表；当前暂未使用 `GameEventQueue`。没有控制台命令、配置或 UI；数据库连接在 `GameLaunched` 时由 `Database.Initialize` 初始化并建表。
- 使用 SQLite（`Microsoft.Data.Sqlite`）：`Data/Tables/GameEventTable.cs` 定义 `game_events` 表的建表与索引 SQL，`Data/Tables/NpcDialogueEventDetailTable.cs` 定义 `npc_dialogue_event_details` 表的建表与索引 SQL，`Data/Tables/HoeDiggingEventDetailTable.cs` 定义 `hoe_digging_event_details` 表的建表与索引 SQL，`Data/Tables/HoeDiggingEventDropTable.cs` 定义 `hoe_digging_event_drops` 表的建表与索引 SQL，`Data/Tables/ItemPurchasedEventDetailTable.cs` 定义 `item_purchased_event_details` 表的建表与索引 SQL，`Data/Tables/ItemSoldEventDetailTable.cs` 定义 `item_sold_event_details` 表的建表与索引 SQL，`Data/Tables/TrashCanSearchEventDetailTable.cs` 定义 `trash_can_search_event_details` 表的建表与索引 SQL，`Data/Database.cs` 的 `Initialize` 会依次执行这些 SQL。
- 暂无测试项目。

## 目录结构

结构只列到文件夹，各模块内的具体文件说明见“组件与职责”表中的 `README.md` 路径。

```text
.
├── StardewValleyLifeLog.slnx
├── StardewValleyLifeLog/
│   ├── Data/
│   │   ├── Entity/
│   │   ├── Repositories/
│   │   └── Tables/
│   └── Events/
│       ├── HarmonyPatches/
│       ├── Listeners/
│       ├── Models/
│       └── Services/
├── docs/
├── AGENTS.md
├── CLAUDE.md
├── .editorconfig
└── README.md
```

## 组件与职责

| 模块 | 位置 | 职责 |
| --- | --- | --- |
| Mod 项目 | `StardewValleyLifeLog/` | SMAPI 入口 `ModEntry`、清单 `manifest.json` 与项目文件，详见 `StardewValleyLifeLog/README.md` |
| 事件监听器 | `StardewValleyLifeLog/Events/Listeners/` | 监听 SMAPI / 游戏事件，详见 `StardewValleyLifeLog/Events/Listeners/README.md` |
| Harmony 补丁 | `StardewValleyLifeLog/Events/HarmonyPatches/` | 仅在 SMAPI 未提供所需 API 时通过 Harmony 补充事件，详见 `StardewValleyLifeLog/Events/HarmonyPatches/README.md` |
| 事件服务 | `StardewValleyLifeLog/Events/Services/` | 事件异步队列等服务，详见 `StardewValleyLifeLog/Events/Services/README.md` |
| 事件模型 | `StardewValleyLifeLog/Events/Models/` | 事件数据结构：共用事件模型 `GameEvent`（映射 `game_events` 表）与各事件详细数据模型，详见 `StardewValleyLifeLog/Events/Models/README.md` |
| 数据 | `StardewValleyLifeLog/Data/` | 数据库访问入口，详见 `StardewValleyLifeLog/Data/README.md` |
| 数据实体 | `StardewValleyLifeLog/Data/Entity/` | 数据库表对应的持久化实体模型，详见 `StardewValleyLifeLog/Data/Entity/README.md` |
| 数据仓储 | `StardewValleyLifeLog/Data/Repositories/` | 数据读写，详见 `StardewValleyLifeLog/Data/Repositories/README.md` |
| 数据表定义 | `StardewValleyLifeLog/Data/Tables/` | 数据库表结构 SQL 定义，详见 `StardewValleyLifeLog/Data/Tables/README.md` |

## 事件记录模型

- Mod 程序架构采用事件监听记录模型：监听器捕获游戏事件后，将其记录为结构化事件数据并持久化。
- 事件数据结构拆分为两部分：
  - **共用事件模型**：记录事件类型、发生时间、发生地点（位置/坐标）等所有事件共用的数据，已定义为 `Events/Models/GameEvent.cs`（对应 `game_events` 表）。
  - **事件详细数据模型**：记录具体事件的详细事由，每种事件各自定义详细数据模型（例如：当前 NPC 对话事件对应 `npc_dialogue_event_details` 表）。
- 共用事件模型与事件详细数据模型是一一对应关系：一条共用事件记录对应一条该事件的详细数据记录；事件详细数据模型通过 `GameEventId` 与共用事件模型的 `Id`（`game_events.id`）关联。
- 后续新建事件的结构都按上述“共用事件模型 + 事件详细数据模型”的方式开发。

## 数据流

- 事件采集与写入链路：监听器（[Events/Listeners/README.md](../StardewValleyLifeLog/Events/Listeners/README.md)）接收事件后交由事件服务（[Events/Services/README.md](../StardewValleyLifeLog/Events/Services/README.md)）处理，再通过数据仓储（[Data/Repositories/README.md](../StardewValleyLifeLog/Data/Repositories/README.md)）写入 SQLite。
- 具体事件流程与模块细节见各模块文档，例如 NPC 对话事件流程见 [Events/Listeners/README.md](../StardewValleyLifeLog/Events/Listeners/README.md)，其数据来源补丁见 [Events/HarmonyPatches/README.md](../StardewValleyLifeLog/Events/HarmonyPatches/README.md)。
## 数据库

- 数据库采用 SQLite，数据文件位置固定为 `Path.Combine(helper.DirectoryPath, "life_log.db")`，详见 [Data/README.md](../StardewValleyLifeLog/Data/README.md)。
- 表结构与字段定义见 [Data/Tables/README.md](../StardewValleyLifeLog/Data/Tables/README.md)，由 `Database.Initialize` 依次执行建表与索引 SQL。
- 数据实体与仓储 API 见 [Data/Entity/README.md](../StardewValleyLifeLog/Data/Entity/README.md) 与 [Data/Repositories/README.md](../StardewValleyLifeLog/Data/Repositories/README.md)。

## 配置与本地化

待补充。当前没有配置项、控制台命令、快捷键或本地化资源。

## 构建、部署与发布

- `Pathoschild.Stardew.ModBuildConfig` 4.4.0 负责引用游戏与 SMAPI 程序集；默认构建会部署到游戏 `Mods/StardewValleyLifeLog` 并生成 `bin/Debug/net6.0/StardewValleyLifeLog 1.0.0.zip`。
- 项目设置了 `<BundleExtraAssemblies>System,ThirdParty</BundleExtraAssemblies>`，用于把 `Microsoft.Data.Sqlite`、`SQLitePCLRaw.*` 及 `runtimes/` 下的 SQLite 原生库一并部署到 Mod 目录并打入发布 zip，否则 SMAPI 加载 Mod 时会因找不到 `Microsoft.Data.Sqlite` 而跳过该 Mod。
- 设置 `EnableModDeploy=false`、`EnableModZip=false` 可以只编译不部署、不打包。只编译不会更新游戏 `Mods` 目录，游戏内测试必须使用默认构建（会部署）或手动确认部署目录已更新。
- 项目设置了 `<EnableHarmony>true</EnableHarmony>`，引用 SMAPI 自带的 `0Harmony.dll`，供 `Events/HarmonyPatches/` 中的补丁使用。

