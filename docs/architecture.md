# 架构说明

> 本文件描述**当前实际实现**和已确定的架构设计，随代码同步更新。技术取舍见 [decisions.md](decisions.md)。

## 当前状态

- 单项目 SMAPI Mod，目标框架 `net6.0`。
- 启动流程：SMAPI 读取 `manifest.json` → 加载 `StardewValleyLifeLog.dll` → 调用 `ModEntry.Entry(IModHelper helper)` → `Monitor.Log(...)` 输出一条加载成功日志。
- 目前没有订阅游戏事件，没有控制台命令、配置、UI 或持久化代码。
- 已引用 SQLite 相关包，但代码中尚未使用。
- 暂无测试项目。

## 目录结构

结构只列到文件夹，各模块内的具体文件说明见“组件与职责”表中的 `README.md` 路径。

```text
.
├── StardewValleyLifeLog.slnx
├── StardewValleyLifeLog/
│   ├── Data/
│   │   └── Repositories/
│   └── Events/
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
| 事件服务 | `StardewValleyLifeLog/Events/Services/` | 事件异步队列等服务，详见 `StardewValleyLifeLog/Events/Services/README.md` |
| 事件模型 | `StardewValleyLifeLog/Events/Models/` | 事件数据结构，详见 `StardewValleyLifeLog/Events/Models/README.md` |
| 数据 | `StardewValleyLifeLog/Data/` | 数据库访问入口，详见 `StardewValleyLifeLog/Data/README.md` |
| 数据仓储 | `StardewValleyLifeLog/Data/Repositories/` | 数据读写，详见 `StardewValleyLifeLog/Data/Repositories/README.md` |

## 数据流

- 事件采集与存储链路已搭建队列层：[`GameEventQueue<T>`](../StardewValleyLifeLog/Events/Services/GameEventQueue.cs) 基于 `System.Threading.Channels` 的有界队列（默认容量 10000），游戏主线程只调用 `Enqueue` 入队；队列写满后新事件直接丢弃，直到队列被取空后才恢复接收；后台消费者通过 `ReadAllAsync` 异步取出并写入数据库。
- 待接入：事件监听器、事件模型、后台消费者与数据库写入代码尚未实现。



## 配置与本地化

待补充。当前没有配置项、控制台命令、快捷键或本地化资源。

## 构建、部署与发布

- `Pathoschild.Stardew.ModBuildConfig` 4.4.0 负责引用游戏与 SMAPI 程序集；默认构建会部署到游戏 `Mods/StardewValleyLifeLog` 并生成 `bin/Debug/net6.0/StardewValleyLifeLog 1.0.0.zip`。
- 设置 `EnableModDeploy=false`、`EnableModZip=false` 可以只编译不部署、不打包。

