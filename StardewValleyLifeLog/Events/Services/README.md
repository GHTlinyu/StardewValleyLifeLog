# Events/Services

事件服务模块：负责事件异步队列写入。

- 所有事件仅在单人游戏中记录；多人联机（`Context.IsMultiplayer` 为 `true`）时 `GameEventService` 不将事件加入写入队列。
