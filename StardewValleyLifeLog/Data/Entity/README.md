# Data/Entity

数据实体模块：定义与数据库表一一对应的持久化实体模型。

## 文件

- `NpcDialogueEventDetail.cs`：NPC 对话事件详情实体 `NpcDialogueEventDetail`，对应数据库 `npc_dialogue_event_details` 表（建表定义见 `Data/Tables/NpcDialogueEventDetailTable.cs`），属性与字段一一对应：`Id`→`id`、`GameEventId`→`game_event_id`、`NpcName`→`npc_name`、`NpcDisplayName`→`npc_display_name`、`DialogueText`→`dialogue_text`。
