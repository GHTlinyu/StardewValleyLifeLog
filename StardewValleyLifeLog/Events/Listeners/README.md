# Events/Listeners

事件监听器模块：负责订阅 SMAPI / 游戏事件，并将需要记录的事件交给事件服务处理。

## 文件

- `NpcDialogueEventListener.cs`：NPC 对话事件监听器 `NpcDialogueEventListener`，持有 `Helper` 与 `Monitor` 属性，构造时注入 `GameEventService`，提供 `Register()` / `Unregister()` 方法；订阅 `NpcDialoguePatches.NpcDialogueShown`，触发时构造 `GameEvent`、用 `Monitor.Log` 输出，并调用 `GameEventService.SaveNpcDialogueEvent` 写入数据库。
  - `GameEvent` 映射：`EventType` 为 `npc_dialogue`，`Category` 为 `social`，`SaveId` 取 `Constants.SaveFolderName`，`GameDay` 取 `Game1.Date.ToString()`，`GameTime` 取 `Game1.getTimeOfDayString(Game1.timeOfDay)`，`OccurredAt` 取 `DateTime.Now`，`WhichFarm` 取 `Game1.GetFarmTypeKey()`，`LocationName` 取当前地图 `Game1.currentLocation.Name`，`TileX` / `TileY` 取玩家当前瓦片坐标 `Game1.player.TilePoint`。
  - 无法映射到 `GameEvent` 的对话对象（NPC 名称）与对话内容保留在 `NpcDialogueEventArgs` 中，随日志一起输出，并由 `GameEventService` 写入 `npc_dialogue_event_details` 表。
- `HoeDiggingEventListener.cs`：锄头挖掘事件监听器 `HoeDiggingEventListener`，持有 `Helper` 与 `Monitor` 属性，构造时注入 `GameEventService`，提供 `Register()` / `Unregister()` 方法；订阅 `HoeDiggingPatches.HoeDiggingCompleted`，触发时构造 `GameEvent`、用 `Monitor.Log` 输出，并调用 `GameEventService.SaveHoeDiggingEvent` 写入数据库。
  - `GameEvent` 映射：`EventType` 为 `hoe_digging`，`Category` 取事件数据中的行为分类（`tillage`、`artifact_spot`、`wild_digging`、`empty_dig`；其中 `tillage` 要求新增 `HoeDirt` 且地点可播种，不可播种地点锄出 `HoeDirt` 归为 `wild_digging`），其余字段（`SaveId`、`GameDay`、`GameTime`、`OccurredAt`、`WhichFarm`、`LocationName`、`TileX` / `TileY`）与 NPC 对话事件映射一致，其中 `LocationName`、`TileX` / `TileY` 取当前地图与玩家当前瓦片坐标。
  - `HoeDiggingEventArgs` 中的锄头等级、消耗体力、是否蓄力写入 `hoe_digging_event_details` 表；`Drops` 物品掉落写入 `hoe_digging_event_drops` 表。

