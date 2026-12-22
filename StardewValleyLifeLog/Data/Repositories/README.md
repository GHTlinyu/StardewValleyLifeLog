# Data/Repositories

数据仓储模块：负责数据的读写操作。

## 文件

- `GameEventRepository.cs`：通用事件表 `game_events` 的仓储。`Insert(GameEvent, IMonitor)` 插入一条通用事件并返回新生成的 `game_events.id`，失败返回 `0`。
- `NpcDialogueEventDetailRepository.cs`：NPC 对话事件详情表 `npc_dialogue_event_details` 的仓储。`Insert(NpcDialogueEventDetail, IMonitor)` 插入一条对话详情并返回新生成的 `npc_dialogue_event_details.id`，失败返回 `0`。

## 错误处理

- 两个 `Insert` 方法均在内部捕获异常，使用传入的 `IMonitor` 记录带上下文的错误日志（`LogLevel.Error`），不向调用方抛出异常，避免导致游戏崩溃。
- 通用事件与对话详情分别独立插入，不要求放在同一事务中。
