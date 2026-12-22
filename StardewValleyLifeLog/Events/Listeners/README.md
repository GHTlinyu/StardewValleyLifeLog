# Events/Listeners

事件监听器模块：负责订阅 SMAPI / 游戏事件，并将需要记录的事件交给事件服务处理。

## 文件

- `CropEventListener.cs`：农作物操作事件监听器 `CropEventListener`，持有 `Helper`（`IModHelper`）与 `Monitor`（`IMonitor`）属性，提供 `Register()` / `Unregister()` 方法。
- `NpcDialogueEventListener.cs`：NPC 对话事件监听器 `NpcDialogueEventListener`，持有 `Helper` 与 `Monitor` 属性，构造时注入 `GameEventService`，提供 `Register()` / `Unregister()` 方法；订阅 `NpcDialoguePatches.NpcDialogueShown`，触发时构造 `GameEvent`、用 `Monitor.Log` 输出，并调用 `GameEventService.SaveNpcDialogueEvent` 写入数据库。
  - `GameEvent` 映射：`EventType` 为 `npc_dialogue`，`Category` 为 `social`，`SaveId` 取 `Constants.SaveFolderName`，`GameDay` 取 `Game1.Date.ToString()`，`GameTime` 取 `Game1.getTimeOfDayString(Game1.timeOfDay)`，`OccurredAt` 取 `DateTime.Now`，`WhichFarm` 取 `Game1.GetFarmTypeKey()`，`LocationName` 取当前地图 `Game1.currentLocation.Name`，`TileX` / `TileY` 取玩家当前瓦片坐标 `Game1.player.TilePoint`。
  - 无法映射到 `GameEvent` 的对话对象（NPC 名称）与对话内容保留在 `NpcDialogueEventArgs` 中，随日志一起输出，并由 `GameEventService` 写入 `npc_dialogue_event_details` 表。

