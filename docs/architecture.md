# 架构说明

> 本文件描述**当前实际实现**和已确定的架构设计，随代码同步更新。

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
│   ├── Events/
│   │   ├── HarmonyPatches/
│   │   ├── Listeners/
│   │   ├── Models/
│   │   ├── Services/
│   │   └── Utils/
│   ├── Memory/
│   │   ├── Copy/
│   │   ├── Models/
│   │   ├── Pages/
│   │   ├── Repositories/
│   │   ├── Rules/
│   │   └── Utils/
│   ├── UI/
│   ├── assets/
│   │   ├── fonts/
│   │   └── images/
│   └── i18n/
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
| 事件工具 | `StardewValleyLifeLog/Events/Utils/` | 详见 `StardewValleyLifeLog/Events/Utils/README.md` |
| 数据 | `StardewValleyLifeLog/Data/` | 数据库访问入口，详见 `StardewValleyLifeLog/Data/README.md` |
| 数据实体 | `StardewValleyLifeLog/Data/Entity/` | 数据库表对应的持久化实体模型，详见 `StardewValleyLifeLog/Data/Entity/README.md` |
| 数据仓储 | `StardewValleyLifeLog/Data/Repositories/` | 数据读写，详见 `StardewValleyLifeLog/Data/Repositories/README.md` |
| 数据表定义 | `StardewValleyLifeLog/Data/Tables/` | 数据库表结构 SQL 定义，详见 `StardewValleyLifeLog/Data/Tables/README.md` |
| 界面模块 | `StardewValleyLifeLog/UI/` | 加载页面存档日志入口、日志查看菜单框架、通用界面绘制、图标渲染与素材 / 多语言运行时，详见 `StardewValleyLifeLog/UI/README.md` |
| 记忆模块 | `StardewValleyLifeLog/Memory/` | 每日记忆与季节回忆的数据查询、规则引擎、文案渲染与页面，详见 `StardewValleyLifeLog/Memory/README.md` |
| 记忆数据查询 | `StardewValleyLifeLog/Memory/Repositories/` | 按存档只读查询 `life_log.db` 事件与详情数据，详见 `StardewValleyLifeLog/Memory/Repositories/README.md` |
| 记忆规则引擎 | `StardewValleyLifeLog/Memory/Rules/` | 活动 / 领域统计、时间轴聚合、亮点识别与报告构建，详见 `StardewValleyLifeLog/Memory/Rules/README.md` |
| 记忆文案模板 | `StardewValleyLifeLog/Memory/Copy/` | 把结构化报告转换为当前语言界面文本，详见 `StardewValleyLifeLog/Memory/Copy/README.md` |
| 记忆页面 | `StardewValleyLifeLog/Memory/Pages/` | 每日记忆与季节回忆页签的界面绘制与交互，详见 `StardewValleyLifeLog/Memory/Pages/README.md` |
| 记忆模型 | `StardewValleyLifeLog/Memory/Models/` | 每日 / 季节回忆报告、事件与公共条目模型，详见 `StardewValleyLifeLog/Memory/Models/README.md` |
| 记忆工具 | `StardewValleyLifeLog/Memory/Utils/` | 日历日期解析与读取异常类型，详见 `StardewValleyLifeLog/Memory/Utils/README.md` |
| 资产素材 | `StardewValleyLifeLog/assets/` | 界面图片素材（NPC 头像、可选美化素材）与图标字体（Font Awesome Free Solid） |
| 多语言资源 | `StardewValleyLifeLog/i18n/` | SMAPI i18n 文案（`default.json` 英文、`zh.json` 中文） |

## 事件记录模型

- Mod 程序架构采用事件监听记录模型：监听器捕获游戏事件后，将其记录为结构化事件数据并持久化。
- 所有事件仅在单人游戏中记录：多人联机（`Context.IsMultiplayer` 为 `true`）时监听器忽略事件，事件服务也不入队写入。
- 事件数据结构拆分为两部分：
  - **共用事件模型**：记录事件类型、发生时间、发生地点（位置/坐标）等所有事件共用的数据，已定义为 `Events/Models/GameEvent.cs`（对应 `game_events` 表）。
  - **事件详细数据模型**：记录具体事件的详细事由，每种事件各自定义详细数据模型（例如：当前 NPC 对话事件对应 `npc_dialogue_event_details` 表）。
- 共用事件模型与事件详细数据模型通常是一一对应关系：一条共用事件记录对应一条该事件的详细数据记录；若事件天然涉及多个对象（如 NPC 红心事件的多 NPC 群组事件），一条共用事件记录可对应多条详细数据记录。事件详细数据模型通过 `GameEventId` 与共用事件模型的 `Id`（`game_events.id`）关联。
- 没有额外详情的事件（如看日历事件 `calendar_viewed`）不建详情表，仅写入共用事件表 `game_events`。
- 后续新建事件的结构都按上述“共用事件模型 + 事件详细数据模型”的方式开发。

## 数据流

- 事件采集与写入链路：监听器（[Events/Listeners/README.md](../StardewValleyLifeLog/Events/Listeners/README.md)）接收事件后交由事件服务（[Events/Services/README.md](../StardewValleyLifeLog/Events/Services/README.md)）处理，再通过数据仓储（[Data/Repositories/README.md](../StardewValleyLifeLog/Data/Repositories/README.md)）写入 SQLite。
- 事件服务采用异步队列写入：监听器在主线程调用 `GameEventService.SaveXxxEvent` 时，事件只被封装为待写入任务加入 `GameEventQueue<T>`（默认容量 10000，有界队列；队列写满或关闭时丢弃新事件直到队列被取空，并通过 `IMonitor` 记录丢弃与恢复警告），不在主线程执行数据库操作。
- 后台消费：`Database.Initialize` 在 `GameLaunched` 中成功完成后，`GameEventService.Start()` 启动独立后台线程（`IsBackground = true`）消费 `GameEventQueue<T>.ReadAllAsync`，按入队顺序执行原仓储写入；写入失败时记录错误并跳过，不自动重试。初始化失败时不启动消费者线程。
- 队列关闭：在 `AppDomain.CurrentDomain.ProcessExit` 中调用 `GameEventService.Shutdown`，关闭队列并最多等待 5 秒让后台线程写完剩余事件；超时后取消剩余写入并记录未写入数量。强制结束进程或崩溃时队列中的事件可能丢失。
- 队列跨存档持续存在，不因切换存档或回到标题清空，仅在退出游戏时关闭；`player_fainted` 等延迟结算事件在监听器完成业务逻辑后同样入队。
- 具体事件流程与模块细节见各模块文档，例如 NPC 对话事件流程见 [Events/Listeners/README.md](../StardewValleyLifeLog/Events/Listeners/README.md)，其数据来源补丁见 [Events/HarmonyPatches/README.md](../StardewValleyLifeLog/Events/HarmonyPatches/README.md)。
- 日志查看链路：加载页面每个存档槽位由 `UI/LoadGameLogEntryPatches.cs` 检查 `game_events` 中是否存在对应 `save_id` 的记录，存在时显示日志按钮；点击打开 `UI/LogViewerMenu.cs`，在「每日记忆」页签中由 `Memory/Repositories/DailyMemoryRepository.cs` 按 `save_id` 与所选 `game_day` 只读查询数据库，经 `Memory/Rules/DailyMemoryReportBuilder.cs` 规则引擎生成结构化报告，再由 `Memory/Copy/DailyMemoryCopy.cs` 与 `Memory/Pages/DailyMemoryPage.cs` 渲染为界面内容；「季节回忆」页签由 `Memory/Repositories/SeasonMemoryRepository.cs` 按存档与所选季节只读查询事件及全存档首次事件，经 `Memory/Rules/SeasonMemoryReportBuilder.cs` 生成报告，再由 `Memory/Copy/SeasonMemoryCopy.cs` 与 `Memory/Pages/SeasonMemoryPage.cs` 渲染。
## 数据库

- 数据库采用 SQLite，数据文件位置固定为 `Path.Combine(helper.DirectoryPath, "life_log.db")`，详见 [Data/README.md](../StardewValleyLifeLog/Data/README.md)。
- 表结构与字段定义见 [Data/Tables/README.md](../StardewValleyLifeLog/Data/Tables/README.md)，由 `Database.Initialize` 依次执行建表与索引 SQL。
- 面向 Flutter 解析的完整事件表结构、字段注释与表间关系见 [event-database-schema.md](event-database-schema.md)。
- 数据实体与仓储 API 见 [Data/Entity/README.md](../StardewValleyLifeLog/Data/Entity/README.md) 与 [Data/Repositories/README.md](../StardewValleyLifeLog/Data/Repositories/README.md)。

## 配置与本地化

待补充。当前没有配置项、控制台命令或快捷键。界面文案通过 SMAPI i18n 多语言资源提供，文件位于 `StardewValleyLifeLog/i18n/`：`default.json` 为英文回退，`zh.json` 为中文，跟随游戏语言显示。界面图片素材位于 `StardewValleyLifeLog/assets/images/`（`npc/` 与 `animals/` 为头像 / 动物素材，`ui/` 为可选美化素材）；界面图标使用 `FontStashSharp.MonoGame` 渲染 `StardewValleyLifeLog/assets/fonts/fa-solid-900.ttf`（Font Awesome Free 6.2.0 Solid，许可证见同目录 `FontAwesome-LICENSE.txt`）。

## 构建、部署与发布

- `Pathoschild.Stardew.ModBuildConfig` 4.4.0 负责引用游戏与 SMAPI 程序集；默认构建会部署到游戏 `Mods/StardewValleyLifeLog` 并生成 `bin/Debug/net6.0/StardewValleyLifeLog 1.0.0.zip`。
- 项目设置了 `<BundleExtraAssemblies>System,ThirdParty</BundleExtraAssemblies>`，用于把 `Microsoft.Data.Sqlite`、`SQLitePCLRaw.*` 及 `runtimes/` 下的 SQLite 原生库、`FontStashSharp.MonoGame` 及其依赖程序集一并部署到 Mod 目录并打入发布 zip，否则 SMAPI 加载 Mod 时会因找不到依赖程序集而跳过该 Mod。
- 设置 `EnableModDeploy=false`、`EnableModZip=false` 可以只编译不部署、不打包。只编译不会更新游戏 `Mods` 目录，游戏内测试必须使用默认构建（会部署）或手动确认部署目录已更新。
- 项目设置了 `<EnableHarmony>true</EnableHarmony>`，引用 SMAPI 自带的 `0Harmony.dll`，供 `Events/HarmonyPatches/` 与 `UI/` 中的补丁使用。
- `StardewValleyLifeLog.csproj` 通过 `Content` 将 `assets/**` 与 `i18n/**` 复制到构建输出，随 Mod 部署到游戏 `Mods/StardewValleyLifeLog` 并打入发布 zip。

