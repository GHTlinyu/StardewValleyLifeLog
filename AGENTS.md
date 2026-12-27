# AGENTS.md

本文件是本仓库所有 AI 编码代理的共用开发指南（Codex、Claude Code、GitHub Copilot、Cursor 等均适用）。开始任何任务前，请先读完本文件，再读与任务相关的文档和源码。

## 项目概览

- **StardewValleyLifeLog**：基于 SMAPI 的《星露谷物语》（Stardew Valley）Mod，用于记录玩家在游戏中的生活日志和事件数据；数据存放进 SQLite；Mod 支持多平台。
- 所有事件仅在单人游戏中记录：多人联机（`Context.IsMultiplayer` 为 `true`）时不记录任何事件数据。
- **技术栈**：C#、.NET 6（`net6.0`）、SMAPI 4+（`manifest.json` 中 `MinimumApiVersion` 为 `4.0.0`）。
- **依赖**：
  - `Pathoschild.Stardew.ModBuildConfig` 4.4.0 —— 自动引用游戏与 SMAPI 程序集，构建后部署到游戏并生成发布 zip。
  - `Microsoft.Data.Sqlite` 6.0.36、`SQLitePCLRaw.bundle_e_sqlite3` 2.1.14 —— SQLite 依赖，已在项目中引用。

## 工作流程

1. 先读本文件、`docs/architecture.md`，再按需读取相关模块的 `README.md`（路径见“目录与职责”表）与源码。
2. 只做任务要求的改动，不顺手重构、不升级依赖、不改目标框架，也不擅自修改 `manifest.json` 的身份信息。
3. 完成后至少运行一次编译；有测试后运行相关测试。只报告实际执行并通过的结果，未验证的内容要明确说明。
4. 按“文档维护”一节同步更新文档。

## 常用命令

在仓库根目录执行：

| 目的 | 命令 |
| --- | --- |
| 还原依赖 | `dotnet restore StardewValleyLifeLog.slnx` |
| 编译 | `dotnet build StardewValleyLifeLog.slnx` |
| 只编译，不部署、不打包 | `dotnet build StardewValleyLifeLog.slnx -p:EnableModDeploy=false -p:EnableModZip=false` |

## 目录与职责

| 路径 | 说明 |
| --- | --- |
| `StardewValleyLifeLog/` | Mod 源码项目目录，详见 `StardewValleyLifeLog/README.md` |
| `StardewValleyLifeLog/Events/` | 事件模块，详见 `StardewValleyLifeLog/Events/README.md` |
| `StardewValleyLifeLog/Data/` | 数据模块，详见 `StardewValleyLifeLog/Data/README.md` |
| `StardewValleyLifeLog/Data/Entity/` | 数据实体模块，详见 `StardewValleyLifeLog/Data/Entity/README.md` |
| `StardewValleyLifeLog/Logger/` | 数据模块，详见 `StardewValleyLifeLog/Logger/README.md` |
| `docs/` | 架构文档 |

## 编码约定

- 遵循现有代码风格与 `.editorconfig`：文件作用域命名空间、4 空格缩进、启用了可空引用类型（不要随意用 `!` 压制可空警告）。
- 代码标识符、类型名、文件名用英文；注释、文档以及面向用户的文案默认用中文，除非细则另有规定。
- 对程序代码添加注释时，只写功能介绍或使用示例含义的文本；不属于这两类的说明不写注释。
- 文件命名约定：`StardewValleyLifeLog/Events/Listeners/` 下的监听器文件通常以 `Listener` 结尾（如 `NpcDialogueEventListener.cs`）；`StardewValleyLifeLog/Events/HarmonyPatches/` 下的 Harmony 补丁文件以 `Patches` 结尾；`StardewValleyLifeLog/Data/Tables/` 下的文件以 `Table` 结尾；`StardewValleyLifeLog/Data/Repositories/` 下的文件以 `Repository` 结尾；`StardewValleyLifeLog/Events/Services/` 下的文件以 `Service` 结尾。已存在但命名后缀不符合规则的文件不用修改。
- 不要在模块文件夹中加入不符合该模块职责的代码文件，模块职责参考 `docs/architecture.md` 中的“组件与职责”章节；如果新增的文件在所有现有模块中都不符合，应先询问开发者是否新建模块文件夹来保存。
- `Events/HarmonyPatches/` 模块仅在 SMAPI 没有提供所需 API/事件、无法从 SMAPI 获取数据时，才通过 Harmony 新增补丁获取；能从 SMAPI 获得的事件或数据应优先从 SMAPI 获取。每个 `Patches` 类只对外暴露一个事件方法，该事件方法在 `Events/Listeners/` 模块中的监听器里使用。
- 代码模块间的方法不要随意复用，例如：`Events/HarmonyPatches/` 下每个补丁类保持独立，不调用其他补丁类的方法；如需复用的方法使用处较多，可提取为工具方法放到 `Events/Utils/` 模块下。
- 运行时日志统一使用 SMAPI 的 `Monitor.Log(..., LogLevel.X)`，不要用 `Console.WriteLine` 作为 Mod 日志。
- 使用 SMAPI（及相关游戏）API 时，严格依据官方 API 文档，不得假定不存在的 API；无法确认的接口应先查官方文档或向用户确认。
- 不要吞掉异常；必须容错时记录带上下文的日志。
- 新增第三方依赖或调整包版本前先征得用户同意。
- 不要写与实现不符的文档，也不要留下与任务无关的改动。

## 数据与安全底线

- 不提交密钥、令牌、`.env`、本机绝对路径、游戏存档、玩家个人数据或运行日志。
- 未经用户明确要求，不执行可能丢失数据的操作（覆盖游戏存档、清理游戏 `Mods`、删除数据库等）；不使用 `git reset --hard`、`git clean -fd`、强推或改写历史等破坏性命令。
- SQLite 数据文件位置固定为 `Path.Combine(helper.DirectoryPath, "life_log.db")`（SMAPI Mod 目录下的 `life_log.db`）不要更改存放位置。


## 文档维护

- 需求、行为、验收标准变化 → 更新本文件（`AGENTS.md`）。
- 模块、流程、数据结构、持久化方式或构建方式变化 → 更新 `docs/architecture.md`。
- 模块目录内新增、修改或删除文件 → 更新该目录下的 `README.md`。
- `StardewValleyLifeLog/Events/HarmonyPatches/README.md` 的“文件”章节：每个补丁文件独立成一个子章节，按“所属事件、概要、对外暴露的事件方法、需要注意的事项”四项编写。
- `StardewValleyLifeLog/Events/Listeners/README.md` 的“文件”章节：每个监听器文件独立成一个子章节，按“监听事件源、概要”两项编写；“概要”只说明监听器的作用，不写字段映射、表名、写入流程等实现细节。
- 命令、约定、目录结构变化 → 更新本文件。
- 若发现代码与细则不一致，先指出并向用户确认，不要默默选择一方。
- 开发中发生故障异常，记录在[docs/troubleshooting.md](docs/troubleshooting.md)。