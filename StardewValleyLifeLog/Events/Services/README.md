# Events/Services

事件服务模块。

## 文件

- `GameEventQueue.cs`：基于 `System.Threading.Channels` 的游戏事件异步队列。`GameEventQueue<T>` 使用无界 `Channel<T>`（单消费者），主线程只调用非阻塞的 `Enqueue` 入队，后台消费者通过 `ReadAllAsync` 异步取出并写入数据库，`Complete` 用于关闭队列；用于避免在游戏主线程直接操作数据库造成卡顿。
