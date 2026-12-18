# Data

数据模块：负责数据库访问与数据仓储。子目录的文件说明见各自目录下的 `README.md`。

## 文件

- `Database.cs`：数据库访问入口（目前为空占位；SQLite 初始化、表结构与连接管理等具体逻辑待实现）。

## 数据库文件

- 位置：`Path.Combine(helper.DataDirectory, "life_log.db")`，即 SMAPI 的 Mod 数据目录下的 `life_log.db`。
- 该文件后续需要能拷贝到其他地方使用；不要更改存放位置。
