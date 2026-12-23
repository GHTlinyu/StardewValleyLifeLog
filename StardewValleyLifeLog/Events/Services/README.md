# Events/Services

事件服务模块。

## 文件

- `GameEventQueue.cs`：基于 `System.Threading.Channels` 的游戏事件异步队列。`GameEventQueue<T>` 使用有界 `Channel<T>`（单消费者，默认容量 10000，可在构造函数中指定），主线程只调用非阻塞的 `Enqueue` 入队；队列写满后进入“丢弃”状态，新事件直接丢弃（`Enqueue` 返回 `false`），直到队列被取空后才恢复接收；后台消费者通过 `ReadAllAsync` 异步取出并写入数据库，`Complete` 用于关闭队列；用于避免在游戏主线程直接操作数据库造成卡顿。
- `GameEventService.cs`：游戏事件入库服务，构造时注入 `IMonitor`；`SaveNpcDialogueEvent(GameEvent, NpcDialogueEventArgs)` 直接调用 `GameEventRepository.Insert` 写入 `game_events`，拿到的 `game_events.id` 写入 `NpcDialogueEventDetail.GameEventId` 后调用 `NpcDialogueEventDetailRepository.Insert` 写入 `npc_dialogue_event_details`。通用事件写入失败时记录警告并跳过详情写入；当前暂未使用 `GameEventQueue`。
  - `SaveHoeDiggingEvent(GameEvent, HoeDiggingEventArgs)`：先调用 `GameEventRepository.Insert` 写入 `game_events`；成功后调用 `HoeDiggingEventDetailRepository.Insert` 写入 `hoe_digging_event_details`（设置 `GameEventId`、`HoeLevel`、`StaminaCost`、`IsCharged`）；再逐条调用 `HoeDiggingEventDropRepository.Insert` 写入 `hoe_digging_event_drops`（设置 `HoeDiggingEventDetailId` 为详情 ID）。通用事件或详情写入失败时记录警告并跳过后续写入并返回 `false`；任一条掉落写入失败时继续写入其余掉落并返回 `false`。
