# AGENTS.md

本文件是本仓库所有 AI 编码代理的共用开发指南（Codex、Claude Code、GitHub Copilot、Cursor 等均适用）。开始任何任务前，请先读完本文件，再读与任务相关的文档和源码。

> 本文件是开发规则与命令的唯一来源。`CLAUDE.md`、`.github/copilot-instructions.md` 只是指向这里的入口，不要另写一份规则。

## 项目概览

- **StardewValleyLifeLog**：基于 SMAPI 的《星露谷物语》（Stardew Valley）Mod，用于记录玩家在游戏中的生活日志和事件数据；数据存放进 SQLite；Mod 支持多平台。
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
| `StardewValleyLifeLog/Logger/` | 数据模块，详见 `StardewValleyLifeLog/Logger/README.md` |
| `docs/` | 架构文档 |

## 编码约定

- 遵循现有代码风格与 `.editorconfig`：文件作用域命名空间、4 空格缩进、启用了可空引用类型（不要随意用 `!` 压制可空警告）。
- 代码标识符、类型名、文件名用英文；注释、文档以及面向用户的文案默认用中文，除非细则另有规定。
- 运行时日志统一使用 SMAPI 的 `Monitor.Log(..., LogLevel.X)`，不要用 `Console.WriteLine` 作为 Mod 日志。
- 使用 SMAPI（及相关游戏）API 时，严格依据官方 API 文档，不得假定不存在的 API；无法确认的接口应先查官方文档或向用户确认。
- 不要吞掉异常；必须容错时记录带上下文的日志。
- 新增第三方依赖或调整包版本前先征得用户同意。
- NuGet 依赖的运行时 DLL/原生库不会由 ModBuildConfig 自动部署，必须保证它们进入构建输出和 `Mods` 部署目录（当前 csproj 已配置 `<BundleExtraAssemblies>System,ThirdParty</BundleExtraAssemblies>` 用于 SQLite 依赖）。若 SMAPI 日志出现 `Skipped mods`、`DLL couldn't be loaded` 或 `Failed to resolve assembly`，说明 Mod 在加载阶段被跳过，`ModEntry.Entry` 及监听器代码不会执行，应先检查部署目录与依赖部署配置，而不是排查监听器逻辑。详见 `docs/architecture.md` 的“构建、部署与发布”一节。
- 不要写与实现不符的文档，也不要留下与任务无关的改动。

## 数据与安全底线

- 不提交密钥、令牌、`.env`、本机绝对路径、游戏存档、玩家个人数据或运行日志。
- 未经用户明确要求，不执行可能丢失数据的操作（覆盖游戏存档、清理游戏 `Mods`、删除数据库等）；不使用 `git reset --hard`、`git clean -fd`、强推或改写历史等破坏性命令。
- SQLite 数据文件位置固定为 `Path.Combine(helper.DataDirectory, "life_log.db")`（SMAPI Mod 数据目录下的 `life_log.db`）不要更改存放位置。


## 文档维护

- 需求、行为、验收标准变化 → 更新本文件（`AGENTS.md`）。
- 模块、流程、数据结构、持久化方式或构建方式变化 → 更新 `docs/architecture.md`。
- 模块目录内新增、修改或删除文件 → 更新该目录下的 `README.md`。
- 命令、约定、目录结构变化 → 更新本文件。
- 若发现代码与细则不一致，先指出并向用户确认，不要默默选择一方。
