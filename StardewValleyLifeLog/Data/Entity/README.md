# Data/Entity

数据实体模块：定义与数据库表一一对应的持久化实体模型。

## 文件

- `NpcDialogueEventDetail.cs`：NPC 对话事件详情实体 `NpcDialogueEventDetail`，对应数据库 `npc_dialogue_event_details` 表（建表定义见 `Data/Tables/NpcDialogueEventDetailTable.cs`），属性与字段一一对应：`Id`→`id`、`GameEventId`→`game_event_id`、`NpcName`→`npc_name`、`NpcDisplayName`→`npc_display_name`、`DialogueText`→`dialogue_text`。
- `HoeDiggingEventDetail.cs`：锄头挖掘事件详情实体 `HoeDiggingEventDetail`，对应数据库 `hoe_digging_event_details` 表（建表定义见 `Data/Tables/HoeDiggingEventDetailTable.cs`），属性与字段一一对应：`Id`→`id`、`GameEventId`→`game_event_id`、`HoeLevel`→`hoe_level`、`StaminaCost`→`stamina_cost`、`IsCharged`→`is_charged`。
- `HoeDiggingEventDrop.cs`：锄头挖掘物品掉落实体 `HoeDiggingEventDrop`，对应数据库 `hoe_digging_event_drops` 表（建表定义见 `Data/Tables/HoeDiggingEventDropTable.cs`），属性与字段一一对应：`Id`→`id`、`HoeDiggingEventDetailId`→`hoe_digging_event_detail_id`、`ItemId`→`item_id`、`ItemName`→`item_name`、`Quantity`→`quantity`、`Quality`→`quality`。
- `ItemPurchasedEventDetail.cs`：物品购买事件详情实体 `ItemPurchasedEventDetail`，对应数据库 `item_purchased_event_details` 表（建表定义见 `Data/Tables/ItemPurchasedEventDetailTable.cs`），属性与字段一一对应：`Id`→`id`、`GameEventId`→`game_event_id`、`ItemId`→`item_id`、`ItemName`→`item_name`、`Quantity`→`quantity`、`Quality`→`quality`、`UnitPrice`→`unit_price`、`TotalPrice`→`total_price`、`ShopId`→`shop_id`、`ShopName`→`shop_name`。
- `ItemSoldEventDetail.cs`：物品出售事件详情实体 `ItemSoldEventDetail`，对应数据库 `item_sold_event_details` 表（建表定义见 `Data/Tables/ItemSoldEventDetailTable.cs`），属性与字段一一对应：`Id`→`id`、`GameEventId`→`game_event_id`、`ItemId`→`item_id`、`ItemName`→`item_name`、`Quantity`→`quantity`、`Quality`→`quality`、`UnitPrice`→`unit_price`、`TotalPrice`→`total_price`、`Channel`→`channel`、`ShopId`→`shop_id`、`ShopName`→`shop_name`；其中 `ShopId`、`ShopName` 可为 `null`。
- `TrashCanSearchEventDetail.cs`：翻垃圾桶事件详情实体 `TrashCanSearchEventDetail`，对应数据库 `trash_can_search_event_details` 表（建表定义见 `Data/Tables/TrashCanSearchEventDetailTable.cs`），属性与字段一一对应：`Id`→`id`、`GameEventId`→`game_event_id`、`TrashCanId`→`trash_can_id`、`ItemId`→`item_id`、`ItemName`→`item_name`、`Quantity`→`quantity`、`Quality`→`quality`、`IsMegaSuccess`→`is_mega_success`、`IsDoubleMegaSuccess`→`is_double_mega_success`、`WitnessNpcId`→`witness_npc_id`、`WitnessNpcName`→`witness_npc_name`、`FriendshipChange`→`friendship_change`；其中 `ItemId`、`ItemName`、`WitnessNpcId`、`WitnessNpcName`、`FriendshipChange` 可为 `null`。
