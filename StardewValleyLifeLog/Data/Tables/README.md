# Data/Tables

数据库表定义模块：每个表对应一个静态类，提供建表与索引 SQL。

## 文件

- `GameEventTable.cs`：`game_events` 表的建表 SQL（`CreateTableSql`）与索引 SQL（`CreateIndexSqls`）。
  - 字段：
    - `id`（`INTEGER PRIMARY KEY AUTOINCREMENT`）：事件唯一 ID
    - `event_type`（`TEXT NOT NULL`）：事件类型，如 `item_purchased`
    - `category`（`TEXT NOT NULL`）：行为大类，如 `economy`、`combat`
    - `save_id`（`TEXT NOT NULL`）：所属存档
    - `game_day`（`TEXT NOT NULL`）：所属游戏日期
    - `game_time`（`TEXT NOT NULL`）：游戏内时间
    - `occurred_at`（`DATETIME NOT NULL`）：现实时间（Microsoft.Data.Sqlite 默认按 ISO 8601 文本存储），便于排查和排序
    - `which_farm`（`TEXT NOT NULL DEFAULT ''`）：农场类型
    - `location_name`（`TEXT`，可空）：地图名称
    - `tile_x`（`INTEGER`，可空）：发生事件时的瓦片 X 坐标
    - `tile_y`（`INTEGER`，可空）：发生事件时的瓦片 Y 坐标
  - 索引：`save_id + occurred_at`、`save_id + game_day`、`event_type`、`category`。
