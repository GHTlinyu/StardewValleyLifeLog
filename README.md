# StardewValleyLifeLog

基于 SMAPI 的《星露谷物语》（Stardew Valley）Mod 项目，用于记录玩家在游戏中的生活日志和事件数据；数据存放进 SQLite；Mod 支持多平台。

## 环境要求

- 《星露谷物语》以及 SMAPI 4.0.0 或更高版本（见 [manifest.json](StardewValleyLifeLog/manifest.json)）
- .NET SDK（项目目标框架为 `net6.0`）
- 可选：Visual Studio 打开 [StardewValleyLifeLog.slnx](StardewValleyLifeLog.slnx)

## 项目结构

- `StardewValleyLifeLog/` —— Mod 源码、清单与项目文件
  - `ModEntry.cs` —— SMAPI 入口
  - `manifest.json` —— Mod 清单
- `docs/` —— 架构文档
- `AGENTS.md` —— 给 AI 编码代理的开发指南

## 开发文档

- [架构说明](docs/architecture.md)
- [事件数据库结构与表关系（Flutter 解析用）](docs/event-database-schema.md)
- [每日记忆模块](docs/daily-memory.md)
- [季节回忆模块](docs/season-memory.md)
- [开发异常记录](docs/troubleshooting.md)
- [Agent 开发指南](AGENTS.md)

## 许可

[MIT](LICENSE)
