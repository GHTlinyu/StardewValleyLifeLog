# Events/HarmonyPatches

Harmony 补丁模块：当 SMAPI 没有提供所需 API/事件、无法从 SMAPI 获取数据时，通过 Harmony 对游戏方法打补丁以获取数据或事件。

## 约定

- 优先使用 SMAPI 提供的事件/API 获取数据；只有 SMAPI 无法提供时，才在此新增补丁。
- 补丁文件以 `Patches` 结尾（如 `XxxPatches.cs`）。
- `[HarmonyPatch]` 目标特性必须标注在补丁类上（不能只标在补丁方法上），否则 SMAPI 自带的 Harmony `PatchAll` 不会处理该类，补丁不会生效。
- 每个 `Patches` 类只对外暴露一个事件方法，该事件方法在 `Events/Listeners/` 模块中的监听器里使用。

## 文件

- `NpcDialoguePatches.cs`：NPC 对话事件补丁。SMAPI 未提供 NPC 对话事件，因此用 Harmony 在 `Game1.drawDialogue(NPC)` 执行后检查当前 `DialogueBox`，把对话对象（NPC 内部名称与显示名称）和对话内容通过唯一对外事件 `NpcDialogueShown`（参数类型 `NpcDialogueEventArgs`）暴露给 `NpcDialogueEventListener`。对话内容取当前正在显示的条目（`Dialogue.getCurrentDialogue()`），多轮对话时每次只输出当前这一条。
