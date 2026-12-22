# 依赖部署与故障排查（已踩过的坑）

- 现象：游戏启动后 Mod 完全没有生效，`Monitor.Log` 等代码日志都不出现；SMAPI 日志（Windows 位于 `%AppData%\StardewValley\ErrorLogs\SMAPI-latest.txt`，其他平台见 SMAPI 日志目录）中出现：
  - `Skipped mods` / `... because its DLL couldn't be loaded.`
  - `Rewriting StardewValleyLifeLog.dll failed ... Failed to resolve assembly: 'Microsoft.Data.Sqlite, Version=6.0.36.0, ...'`
- 原因：ModBuildConfig 默认只把 Mod 自身程序集部署到 `Mods/StardewValleyLifeLog`，不会自动复制 NuGet 依赖 DLL；但 SMAPI 在重写程序集时就需要解析所有引用的程序集，因此缺少依赖时 Mod 在加载阶段就被跳过，`ModEntry.Entry` 与事件监听器都不会执行，与监听器代码无关。
- 解决 / 预防：
  - 保持 csproj 中的 `<BundleExtraAssemblies>System,ThirdParty</BundleExtraAssemblies>`，确保 `Microsoft.Data.Sqlite.dll`、`SQLitePCLRaw.*.dll` 及 `runtimes/` 下的 SQLite 原生库进入构建输出、部署目录与发布 zip。
  - 新增或调整 NuGet 依赖后，检查部署目录 `Mods/StardewValleyLifeLog`（及发布 zip）是否包含其运行时 DLL/原生库；如依赖属于其他分类需相应调整 `BundleExtraAssemblies`（可选值见 ModBuildConfig 文档：`System`、`ThirdParty`、`Game`、`All`）。
  - 游戏内测试前先用默认 `dotnet build StardewValleyLifeLog.slnx` 部署，并查看 SMAPI 日志确认本 Mod 加载成功（如 `Loaded N mods` 与本 Mod 的加载日志）且没有 `Skipped mods`。
  - 当前发布 zip 会包含所有平台的 SQLite 原生库（含当前用不到的 `browser-wasm`），体积约 34 MB；如需精简可用 `IgnoreModFilePaths` 排除不需要的平台。
