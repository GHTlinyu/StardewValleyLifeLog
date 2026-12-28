# 开发异常记录

该文档记录程序开发过程遇到的故障

## 依赖部署的故障排查

- 现象：游戏启动后 Mod 完全没有生效，`Monitor.Log` 等代码日志都不出现；SMAPI 日志（Windows 位于 `%AppData%\StardewValley\ErrorLogs\SMAPI-latest.txt`，其他平台见 SMAPI 日志目录）中出现：
  - `Skipped mods` / `... because its DLL couldn't be loaded.`
  - `Rewriting StardewValleyLifeLog.dll failed ... Failed to resolve assembly: 'Microsoft.Data.Sqlite, Version=6.0.36.0, ...'`
- 原因：ModBuildConfig 默认只把 Mod 自身程序集部署到 `Mods/StardewValleyLifeLog`，不会自动复制 NuGet 依赖 DLL；但 SMAPI 在重写程序集时就需要解析所有引用的程序集，因此缺少依赖时 Mod 在加载阶段就被跳过，`ModEntry.Entry` 与事件监听器都不会执行，与监听器代码无关。
- 解决 / 预防：
  - 保持 csproj 中的 `<BundleExtraAssemblies>System,ThirdParty</BundleExtraAssemblies>`，确保 `Microsoft.Data.Sqlite.dll`、`SQLitePCLRaw.*.dll` 及 `runtimes/` 下的 SQLite 原生库进入构建输出、部署目录与发布 zip。
  - 新增或调整 NuGet 依赖后，检查部署目录 `Mods/StardewValleyLifeLog`（及发布 zip）是否包含其运行时 DLL/原生库；如依赖属于其他分类需相应调整 `BundleExtraAssemblies`（可选值见 ModBuildConfig 文档：`System`、`ThirdParty`、`Game`、`All`）。
  - 游戏内测试前先用默认 `dotnet build StardewValleyLifeLog.slnx` 部署，并查看 SMAPI 日志确认本 Mod 加载成功（如 `Loaded N mods` 与本 Mod 的加载日志）且没有 `Skipped mods`。
  - 当前发布 zip 会包含所有平台的 SQLite 原生库（含当前用不到的 `browser-wasm`），体积约 34 MB；如需精简可用 `IgnoreModFilePaths` 排除不需要的平台。

## SQLite 原生库加载失败

- 现象：游戏启动时输出 `数据库初始化失败`，异常为 `System.DllNotFoundException: Unable to load DLL 'e_sqlite3' or one of its dependencies`（调用栈经过 `SQLitePCL.SQLite3Provider_e_sqlite3` / `Microsoft.Data.Sqlite`）。
- 原因：原生库虽然已被 ModBuildConfig 部署到 Mod 目录的 `runtimes/<rid>/native/` 下，但 SMAPI 加载的 Mod 程序集不会按 `deps.json` 自动探测该目录，`DllImport("e_sqlite3")` 找不到原生库。
- 解决：`Data/Database.cs` 的 `Initialize` 在创建 `SqliteConnection` 前，根据当前操作系统和 CPU 架构找到 `runtimes/<rid>/native/` 下的 `e_sqlite3`（Windows 为 `e_sqlite3.dll`，macOS 为 `libe_sqlite3.dylib`，Linux 为 `libe_sqlite3.so`，Linux 同时兼容 `linux-musl-*`），并通过 `NativeLibrary.SetDllImportResolver` 为 `SQLitePCLRaw.provider.e_sqlite3` 程序集注册解析器。

## `game_events.weather` 与 `daily_luck` 始终为 NULL

- 现象：数据库中所有事件的 `weather` 与 `daily_luck` 字段均为 `NULL`。
- 原因：`GameEventTable` 已包含两列，各监听器也已为 `GameEvent.Weather` / `DailyLuck` 赋值，但 `GameEventRepository.Insert` 的 `INSERT` 语句遗漏了 `weather` 与 `daily_luck` 两列及对应参数，导致写入时未保存这两个字段。
- 解决：在 `GameEventRepository.Insert` 的 `INSERT` 语句和参数中加入 `weather`（`$weather`）与 `daily_luck`（`$dailyLuck`），值为 `null` 时写入 `NULL`；修复前已写入的历史记录无法回填，保持 `NULL`。

