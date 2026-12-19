# Events/HarmonyPatches

Harmony 补丁模块：当 SMAPI 没有提供所需 API/事件、无法从 SMAPI 获取数据时，通过 Harmony 对游戏方法打补丁以获取数据或事件。

## 约定

- 优先使用 SMAPI 提供的事件/API 获取数据；只有 SMAPI 无法提供时，才在此新增补丁。
- 补丁文件以 `Patches` 结尾（如 `XxxPatches.cs`）。
- 每个 `Patches` 类只对外暴露一个事件方法，该事件方法在 `Events/Listeners/` 模块中的监听器里使用。

## 文件

- 暂无。
