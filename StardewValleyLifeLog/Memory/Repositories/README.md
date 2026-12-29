# Memory/Repositories

记忆模块数据查询层：按存档只读查询 `life_log.db` 的事件与详情数据，不包含领域统计、亮点规则或文案。

## 文件

- `DailyMemoryRepository.cs`：按存档与游戏日期只读查询 `game_events` 及所需详情表 / 子表，并提供指定存档是否存在日志数据的检查。
- `SeasonMemoryRepository.cs`：按存档查询有记录的季节列表、单季事件（按日期复用每日查询加载详情）与全存档各类首次事件。
