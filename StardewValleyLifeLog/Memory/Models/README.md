# Memory/Models

每日记忆与季节回忆使用的数据模型。

## 文件

- `DailyMemoryEvent.cs`：每日事件模型，包含 `game_events` 公共字段与各事件详情中与展示、统计相关的字段（季节回忆复用）。
- `DailyMemoryHeartNpc.cs`：NPC 红心事件详情中的单个 NPC 数据。
- `DailyMemoryItemStack.cs`：物品、掉落物、宝箱物品数据。
- `DailyMemoryReward.cs`：事件奖励数据。
- `DailyMemoryReport.cs`：每日记忆报告模型，包含活动分类、时间轴节点、重要时刻、收获统计及相关枚举。
- `SeasonMemoryReport.cs`：季节回忆报告模型，包含季节标识、生活领域、季节重要时刻、首次事件数据与 NPC 关系回顾及相关枚举。
