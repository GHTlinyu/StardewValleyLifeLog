# Events/HarmonyPatches

Harmony 补丁模块：当 SMAPI 没有提供所需 API/事件、无法从 SMAPI 获取数据时，通过 Harmony 对游戏方法打补丁以获取数据或事件。

## 约定

- 优先使用 SMAPI 提供的事件/API 获取数据；只有 SMAPI 无法提供时，才在此新增补丁。
- 补丁文件以 `Patches` 结尾（如 `XxxPatches.cs`）。
- `[HarmonyPatch]` 目标特性必须标注在补丁类上（不能只标在补丁方法上），否则 SMAPI 自带的 Harmony `PatchAll` 不会处理该类，补丁不会生效。
- 每个 `Patches` 类只对外暴露一个事件方法，该事件方法在 `Events/Listeners/` 模块中的监听器里使用。

## 文件

- `NpcDialoguePatches.cs`：NPC 对话事件补丁。SMAPI 未提供 NPC 对话事件，因此用 Harmony 在 `Game1.drawDialogue(NPC)` 执行后检查当前 `DialogueBox`，把对话对象（NPC 内部名称与显示名称）和对话内容通过唯一对外事件 `NpcDialogueShown`（参数类型 `NpcDialogueEventArgs`）暴露给 `NpcDialogueEventListener`。对话内容取当前正在显示的条目（`Dialogue.getCurrentDialogue()`），多轮对话时每次只输出当前这一条。
- `HoeDiggingPatches.cs`：锄头挖掘事件补丁。SMAPI 未提供锄头挖掘结果与掉落物品的事件，因此在 `Hoe.DoFunction(GameLocation, int, int, int, Farmer)` 前后通过 Harmony 获取数据，并用唯一对外事件 `HoeDiggingCompleted`（参数类型 `HoeDiggingEventArgs`）暴露给 `HoeDiggingEventListener`。仅处理本地玩家 `Game1.player` 的挖掘：Prefix 记录体力、蓄力状态（`Farmer.toolPower`）、工具位置周围可能受影响地块（±6 格，覆盖蓄力最大范围）的对象与地形特征快照，以及当前地图掉落列表数量；Postfix 对比快照并按优先级判定行为分类：远古斑点（`(O)590` 或 `(O)SeedSpot` 对象被移除）> 开垦（新增 `HoeDirt` 且该地点按游戏规则可播种，即 `Location.GetData()?.CanPlantHere ?? Location.IsFarm` 为 `true`）> 野外挖掘（该地点不可播种且出现新增 `HoeDirt` 或对象/地形特征被移除或变化，如罗宾家后方土地锄出 `HoeDirt` 但不能种植也归为野外挖掘）> 空挖（其他未改变地形的情况）；消耗体力取 Prefix 与 Postfix 的 `Stamina` 实际差值（保留两位小数）；收集本次新增的物品掉落 `Debris`（以 `QualifiedItemId` 转字符串为 `ItemId`，名称取 `DisplayName`，`Debris` 无 `Item` 对象时通过 `ItemRegistry.Create` 获取显示名称），按物品 ID 与品质合并数量。
