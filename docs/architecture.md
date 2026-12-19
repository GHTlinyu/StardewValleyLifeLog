# 架构说明

> 本文件描述**当前实际实现**和已确定的架构设计，随代码同步更新。

## 当前状态

- 单项目 SMAPI Mod，目标框架 `net6.0`。
- 启动流程：SMAPI 读取 `manifest.json` → 加载 `StardewValleyLifeLog.dll` → 调用 `ModEntry.Entry(IModHelper helper)` → 创建 `CropEventListener(helper, Monitor)` 并调用 `Register()`，然后 `Monitor.Log(...)` 输出一条加载成功日志。
- 目前没有订阅游戏事件，没有控制台命令、配置或 UI；数据库访问入口 `Data/Database.cs` 已实现连接管理与建表初始化，但尚未在 `ModEntry` 中调用（尚未接入 `GameLaunched`），也没有事件写入代码。
- 使用 SQLite（`Microsoft.Data.Sqlite`）：`Data/Tables/GameEventTable.cs` 定义 `game_events` 表的建表与索引 SQL，`Data/Database.cs` 的 `Initialize` 会依次执行这些 SQL。
- 暂无测试项目。

## 目录结构

结构只列到文件夹，各模块内的具体文件说明见“组件与职责”表中的 `README.md` 路径。

```text
.
├── StardewValleyLifeLog.slnx
├── StardewValleyLifeLog/
│   ├── Data/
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
| 事件模型 | `StardewValleyLifeLog/Events/Models/` | 事件数据结构（`GameEvent` 映射 `game_events` 表），详见 `StardewValleyLifeLog/Events/Models/README.md` |
| 数据 | `StardewValleyLifeLog/Data/` | 数据库访问入口，详见 `StardewValleyLifeLog/Data/README.md` |
| 数据仓储 | `StardewValleyLifeLog/Data/Repositories/` | 数据读写，详见 `StardewValleyLifeLog/Data/Repositories/README.md` |
| 数据表定义 | `StardewValleyLifeLog/Data/Tables/` | 数据库表结构 SQL 定义，详见 `StardewValleyLifeLog/Data/Tables/README.md` |

## 数据流

- 事件采集与存储链路已搭建队列层：[`GameEventQueue<T>`](../StardewValleyLifeLog/Events/Services/GameEventQueue.cs) 基于 `System.Threading.Channels` 的有界队列（默认容量 10000），游戏主线程只调用 `Enqueue` 入队；队列写满后新事件直接丢弃，直到队列被取空后才恢复接收；后台消费者通过 `ReadAllAsync` 异步取出并写入数据库。

## 数据库

- 数据文件位置固定为 `Path.Combine(helper.DataDirectory, "life_log.db")`。
- 表结构定义在 `Data/Tables/`，由 `Database.Initialize` 依次执行建表与索引 SQL。
- `game_events` 表字段：`id`、`event_type`、`category`、`save_id`、`game_day`、`game_time`、`occurred_at`、`which_farm`、`location_name`、`tile_x`、`tile_y`；位置相关字段（`location_name`、`tile_x`、`tile_y`）允许为 `NULL`。详细说明见 `Data/Tables/README.md`。

## 配置与本地化

待补充。当前没有配置项、控制台命令、快捷键或本地化资源。

## 构建、部署与发布

- `Pathoschild.Stardew.ModBuildConfig` 4.4.0 负责引用游戏与 SMAPI 程序集；默认构建会部署到游戏 `Mods/StardewValleyLifeLog` 并生成 `bin/Debug/net6.0/StardewValleyLifeLog 1.0.0.zip`。
- 项目设置了 `<BundleExtraAssemblies>System,ThirdParty</BundleExtraAssemblies>`，用于把 `Microsoft.Data.Sqlite`、`SQLitePCLRaw.*` 及 `runtimes/` 下的 SQLite 原生库一并部署到 Mod 目录并打入发布 zip，否则 SMAPI 加载 Mod 时会因找不到 `Microsoft.Data.Sqlite` 而跳过该 Mod。
- 设置 `EnableModDeploy=false`、`EnableModZip=false` 可以只编译不部署、不打包。只编译不会更新游戏 `Mods` 目录，游戏内测试必须使用默认构建（会部署）或手动确认部署目录已更新。
- 项目设置了 `<EnableHarmony>true</EnableHarmony>`，引用 SMAPI 自带的 `0Harmony.dll`，供 `Events/HarmonyPatches/` 中的补丁使用。

### 依赖部署与故障排查（已踩过的坑）

- 现象：游戏启动后 Mod 完全没有生效，`Monitor.Log` 等代码日志都不出现；SMAPI 日志（Windows 位于 `%AppData%\StardewValley\ErrorLogs\SMAPI-latest.txt`，其他平台见 SMAPI 日志目录）中出现：
  - `Skipped mods` / `... because its DLL couldn't be loaded.`
  - `Rewriting StardewValleyLifeLog.dll failed ... Failed to resolve assembly: 'Microsoft.Data.Sqlite, Version=6.0.36.0, ...'`
- 原因：ModBuildConfig 默认只把 Mod 自身程序集部署到 `Mods/StardewValleyLifeLog`，不会自动复制 NuGet 依赖 DLL；但 SMAPI 在重写程序集时就需要解析所有引用的程序集，因此缺少依赖时 Mod 在加载阶段就被跳过，`ModEntry.Entry` 与事件监听器都不会执行，与监听器代码无关。
- 解决 / 预防：
  - 保持 csproj 中的 `<BundleExtraAssemblies>System,ThirdParty</BundleExtraAssemblies>`，确保 `Microsoft.Data.Sqlite.dll`、`SQLitePCLRaw.*.dll` 及 `runtimes/` 下的 SQLite 原生库进入构建输出、部署目录与发布 zip。
  - 新增或调整 NuGet 依赖后，检查部署目录 `Mods/StardewValleyLifeLog`（及发布 zip）是否包含其运行时 DLL/原生库；如依赖属于其他分类需相应调整 `BundleExtraAssemblies`（可选值见 ModBuildConfig 文档：`System`、`ThirdParty`、`Game`、`All`）。
  - 游戏内测试前先用默认 `dotnet build StardewValleyLifeLog.slnx` 部署，并查看 SMAPI 日志确认本 Mod 加载成功（如 `Loaded N mods` 与本 Mod 的加载日志）且没有 `Skipped mods`。
  - 当前发布 zip 会包含所有平台的 SQLite 原生库（含当前用不到的 `browser-wasm`），体积约 34 MB；如需精简可用 `IgnoreModFilePaths` 排除不需要的平台。

