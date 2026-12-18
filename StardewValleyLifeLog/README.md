# StardewValleyLifeLog（Mod 项目）

Mod 源码项目目录。子模块的文件说明见各自目录下的 `README.md`。

## 文件

| 文件 | 说明 |
| --- | --- |
| `ModEntry.cs` | SMAPI 入口 `ModEntry : Mod`；在 `Entry` 中创建 `CropEventListener` 并调用 `Register()`，同时输出加载成功日志 |
| `manifest.json` | SMAPI 清单。`Name`、`Author`、`UniqueID`、`Description` 仍是占位值，待用户确认后修改；`EntryDll` 必须与输出程序集 `StardewValleyLifeLog.dll` 保持一致 |
| `StardewValleyLifeLog.csproj` | 目标框架（`net6.0`）与包依赖 |
