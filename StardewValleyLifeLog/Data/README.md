# Data

数据模块：负责数据库访问与数据仓储。子目录的文件说明见各自目录下的 `README.md`。

## 文件

- `Database.cs`：数据库访问入口。`Initialize(dataDirectory, monitor)` 先为 SQLitePCLRaw 的 `e_sqlite3` 原生库注册当前 Mod 目录 `runtimes/<rid>/native/` 下的加载路径，再创建并打开固定位置的 `life_log.db`、执行旧表结构迁移（如 `hoe_digging_event_drops` 的 `hoe_digging_event_detail_id` → `game_event_id`，按 `hoe_digging_event_details.id` 关联转换并保留已有记录），再执行 `Tables/` 中的建表与索引 SQL，初始化一次后全局复用同一个 `SqliteConnection`；`Connection` 返回全局连接，`Execute` 在锁内使用该连接执行数据库操作。重复调用 `Initialize` 不会重复初始化，失败时记录带上下文的错误日志并返回 `false`。

## 数据库文件

- 位置：`Path.Combine(helper.DirectoryPath, "life_log.db")`，即 SMAPI 的 Mod 目录下的 `life_log.db`。
- 该文件后续需要能拷贝到其他地方使用；不要更改存放位置。
