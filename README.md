# StardewValleyLifeLog

基于 SMAPI 的《星露谷物语》（Stardew Valley）Mod 项目，用于记录玩家在游戏中的生活日志和事件数据；数据存放进 SQLite；Mod 支持多平台。

> 当前处于初始骨架阶段：Mod 可以加载并输出一条日志，尚未实现业务功能。

## 环境要求

- 《星露谷物语》以及 SMAPI 4.0.0 或更高版本（见 [manifest.json](StardewValleyLifeLog/manifest.json)）
- .NET SDK（项目目标框架为 `net6.0`）
- 可选：Visual Studio 打开 [StardewValleyLifeLog.slnx](StardewValleyLifeLog.slnx)

## 构建

在仓库根目录执行：

```powershell
dotnet build StardewValleyLifeLog.slnx
```

构建由 `Pathoschild.Stardew.ModBuildConfig` 接管：编译完成后会自动把 Mod 部署到游戏 `Mods` 目录，并在 `StardewValleyLifeLog/bin/Debug/net6.0/` 生成发布 zip。如果只想编译、不部署也不打包：

```powershell
dotnet build StardewValleyLifeLog.slnx -p:EnableModDeploy=false -p:EnableModZip=false
```

## 项目结构

- `StardewValleyLifeLog/` —— Mod 源码、清单与项目文件
  - `ModEntry.cs` —— SMAPI 入口
  - `manifest.json` —— Mod 清单（占位信息待完善）
- `docs/` —— 架构与技术决策文档
- `AGENTS.md` —— 给 AI 编码代理的开发指南

## 开发文档

- [架构说明](docs/architecture.md)
- [技术决策记录](docs/decisions.md)
- [Agent 开发指南](AGENTS.md)

## 许可

[MIT](LICENSE)
