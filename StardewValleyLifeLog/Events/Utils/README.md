# Events/Utils

事件工具模块：提供事件数据读取与构造相关的通用工具类。

## 文件

- `GameEventContextHandler.cs`：事件上下文处理方法集合 `GameEventContextHandler`，提供 `GetSaveId()`、`GetGameDay()`、`GetGameTime()`、`GetOccurredAt()`、`GetWhichFarm()`、`GetLocationName()`、`GetWeather(GameLocation?)`、`GetDailyLuck()`、`GetTileX(int? tileX = null)` 与 `GetTileY(int? tileY = null)`，供各监听器创建 `GameEvent` 时读取固定上下文、天气、运势与瓦片坐标。
- `ItemProductCollector.cs`：物品产物收集工具集合 `ItemProductCollector`，提供 `SnapshotInventory()`（记录当前背包中各物品与品质的数量快照）、`AddInventoryGains(...)`（按交互前后背包快照收集实际增加的物品）、`AddDebrisProducts(...)`（收集地图新增掉落物品）、`AddProduct(...)`（按物品 ID 与品质合并产物数量）以及 `HarvestProduct`、`InventoryEntry` 数据结构，供各补丁收集实际获得的物品产物。
- `FarmAnimalProduceHelper.cs`：家畜产物工具集合 `FarmAnimalProduceHelper`，提供 `IsTruffle(string)`（是否为松露 `(O)430`）、`IsDropOvernightProduct(string)`（是否为 `FarmAnimalHarvestType.DropOvernight` 过夜产物）与 `IsGroundAnimalProduce(string)`（是否为地面生成的家畜产物，即过夜产物或松露），供采集与家畜产物收集补丁判定地面物品归属。
