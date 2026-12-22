# Events/Models

事件模型模块：定义需要记录的游戏事件数据结构。

## 文件

- `GameEvent.cs`：游戏事件模型 `GameEvent`，对应数据库 `game_events` 表（建表定义见 `Data/Tables/GameEventTable.cs`），属性与字段一一对应：`Id`→`id`、`EventType`→`event_type`、`Category`→`category`、`SaveId`→`save_id`、`GameDay`→`game_day`、`GameTime`→`game_time`、`OccurredAt`→`occurred_at`、`WhichFarm`→`which_farm`、`LocationName`→`location_name`、`TileX`→`tile_x`、`TileY`→`tile_y`；其中 `LocationName`、`TileX`、`TileY` 可为 `null`。
- `NpcDialogueEventArgs.cs`：NPC 对话事件数据 `NpcDialogueEventArgs`，保存无法映射到 `GameEvent` 的 `NpcName`（NPC 内部名称）、`NpcDisplayName`（显示名称）与 `DialogueText`（对话内容），由 `NpcDialoguePatches` 创建并传给 `NpcDialogueEventListener`。
