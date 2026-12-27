# Events/Utils

事件工具模块：提供事件数据读取与构造相关的通用工具类。

## 文件

- `GameEventContextHandler.cs`：事件上下文处理方法集合 `GameEventContextHandler`，提供 `GetSaveId()`、`GetGameDay()`、`GetGameTime()`、`GetOccurredAt()`、`GetWhichFarm()`、`GetLocationName()`、`GetWeather(GameLocation?)`、`GetDailyLuck()`、`GetTileX(int? tileX = null)` 与 `GetTileY(int? tileY = null)`，供各监听器创建 `GameEvent` 时读取固定上下文、天气、运势与瓦片坐标。
