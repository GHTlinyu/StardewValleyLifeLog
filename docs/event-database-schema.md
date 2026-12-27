# 事件数据库结构与表关系（Flutter 解析用）

本文档说明 `StardewValleyLifeLog` Mod 生成的 SQLite 数据库 `life_log.db` 中事件表的结构、字段含义及表间关系，供 Flutter App 复制数据库文件后解析并转换为其他数据结构使用。字段定义与 `StardewValleyLifeLog/Data/Tables/` 及 `Data/Tables/README.md` 保持一致。

## 0. 基本说明

- 数据库文件：`life_log.db`，由 Mod 在游戏运行期间异步写入；每个事件对应 `game_events` 表中的一条记录，有详情表或子表的事件还会写入对应详情表和子表记录（无详情表的事件如 `calendar_viewed` 仅写入 `game_events`）。
- 数据库**没有建立 SQLite `FOREIGN KEY` 约束**，所有关联均通过 `game_event_id = game_events.id` 逻辑关联，需要在查询时手动关联。
- SQLite 中的布尔值用整数 `0` / `1` 表示；品质使用游戏原始品质整数（常见值 `0` 普通、`1` 银、`2` 金、`4` 铱）。
- `game_events.occurred_at` 为 `DATETIME`，Microsoft.Data.Sqlite 默认按 ISO 8601 文本存储；`game_day`、`game_time` 为游戏内文本。
- 事件详情表通常与 `game_events` 是 1:1 关系（`game_event_id` 上有唯一索引）；例外是 `npc_heart_event_details`：一条多 NPC 的红心事件对应多条详情记录，`game_event_id` 上为非唯一索引（1:N）。子表与 `game_events` 是 1:N 关系（`game_event_id` 上为非唯一索引）。正常情况下一条 `game_events` 对应一条详情，但若写入中途失败可能出现详情缺失；解析时建议使用 `LEFT JOIN` 并兼容空详情。

## 1. 事件总览与表映射

| `event_type` | 事件中文含义 | `category` 取值 | 详情表 | 子表（1:N） |
| --- | --- | --- | --- | --- |
| `npc_dialogue` | NPC 对话 | `social` | `npc_dialogue_event_details` | 无 |
| `hoe_digging` | 锄头挖掘 | `tillage`、`artifact_spot`、`wild_digging`、`empty_dig` | `hoe_digging_event_details` | `hoe_digging_event_drops` |
| `item_purchased` | 物品购买 | `economy` | `item_purchased_event_details` | 无 |
| `item_sold` | 物品出售 | `economy` | `item_sold_event_details` | 无 |
| `trash_can_search` | 翻垃圾桶 | `exploration` | `trash_can_search_event_details` | 无 |
| `crop_planting` | 农作物种植 | `farming` | `crop_planting_event_details` | 无 |
| `crop_watering` | 农作物浇水 | `farming` | `crop_watering_event_details` | 无 |
| `crop_fertilizing` | 农作物施肥 | `farming` | `crop_fertilizing_event_details` | 无 |
| `tree_planting` | 树苗种植 | `farming` | `tree_planting_event_details` | 无 |
| `grass_planting` | 草籽种植 | `farming` | `grass_planting_event_details` | 无 |
| `crop_harvest` | 农作物收获（含巨型作物、果树、茶树、蘑菇） | `crop`、`fruit`、`mushroom` | `crop_harvest_event_details` | 无 |
| `fish_caught` | 钓鱼 | `success`、`escaped`、`failed` | `fish_caught_event_details` | `fish_caught_event_treasures` |
| `forage_collected` | 采集（含地面采集物、野生灌木、干草、纤维） | `foraging` | `forage_collected_event_details` | 无 |
| `tree_chopped` | 伐木 | `tree`、`stump`、`sapling`、`fruit_tree`、`log`、`moss`、`twig` | `tree_chopped_event_details` | `tree_chopped_event_drops` |
| `ore_mined` | 挖矿 | `stone`、`ore`、`coal`、`gem`、`geode`、`mystic`、`boulder` | `ore_mined_event_details` | `ore_mined_event_drops` |
| `museum_donation_event` | 博物馆捐赠 | `donation` | `museum_donation_event_details` | `museum_donation_event_reward` |
| `quest_event` | 任务事件（任务完成/失败、特别订单完成/失败） | `main`、`daily`、`special_order` | `quest_event_details` | `quest_event_rewards` |
| `item_crafted` | 手工制作 | `backpack`、`workbench` | `item_crafted_event_details` | 无 |
| `item_cooked` | 烹饪 | `kitchen`、`cookout_kit` | `item_cooked_event_details` | 无 |
| `monster_defeated` | 怪物击败 | `cave`、`dungeon`、`other` | `monster_defeated_event_details` | `monster_defeated_event_drops` |
| `player_fainted` | 玩家晕倒/击倒 | `exhausted`、`late_night`、`knocked_out` | `player_fainted_event_details` | `player_fainted_event_lost_items` |
| `milestone_event` | 里程碑事件（社区中心/Joja） | `community_center`、`joja` | `milestone_event_details` | `milestone_event_rewards` |
| `artisan_goods_harvest` | 手工制品收获（机器、蟹笼、碎木机、鱼塘等） | `artisan_goods` | `artisan_goods_harvest_event_details` | 无 |
| `animal_petted` | 家畜/宠物摸摸 | `farm_animal` | `animal_petted_event_details` | 无 |
| `animal_produce_collected` | 家畜产物收集（含地面过夜产物、松露） | `farm_animal` | `animal_produce_collected_event_details` | 无 |
| `skill_level_up` | 玩家技能升级 | `farming`、`fishing`、`foraging`、`mining`、`combat` | `skill_level_up_event_details` | 无 |
| `bomb_exploded` | 炸弹爆炸 | `cherry_bomb`、`bomb`、`mega_bomb` | `bomb_explosion_event_details` | `bomb_explosion_event_destroyed_objects`、`bomb_explosion_event_drops` |
| `npc_gift` | NPC 送礼 | `social` | `npc_gift_event_details` | 无 |
| `npc_friendship_changed` | NPC 好感度变化 | `social` | `npc_friendship_changed_event_details` | 无 |
| `npc_heart_event` | NPC 红心事件 | `social` | `npc_heart_event_details` | 无 |
| `player_outfit_changed` | 玩家穿搭 | `hat`、`ring`、`clothes`、`shoes` | `player_outfit_changed_event_details` | 无 |
| `tv_watched` | 看电视 | `entertainment` | `tv_watched_event_details` | 无 |
| `home_decoration` | 装修 | `furniture`、`wallpaper`、`flooring` | `home_decoration_event_details` | 无 |
| `phone_call` | 通电话 | `outgoing`、`incoming` | `phone_call_event_details` | 无 |
| `calendar_viewed` | 看日历 | `billboard`、`furniture` | 无 | 无 |

除 `npc_heart_event_details` 为 1:N（多 NPC 事件写入多条）外，其余详情表均为 1:1（`game_event_id` 唯一索引）。

命名注意：

- `event_type` 与详情表名前缀并非总是完全一致：`museum_donation_event` 对应 `museum_donation_event_details`；`bomb_exploded` 对应 `bomb_explosion_event_details` 等 `bomb_explosion_event_*` 表；子表 `museum_donation_event_reward` 为单数。
- `category` 是行为分类，部分事件的更细分类在同事件详情表中（例如 `quest_event` 的 `status`、`ore_mined` 的 `stone_type` 等）。

## 2. 公共事件表 `game_events`

```sql
CREATE TABLE IF NOT EXISTS game_events (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    event_type TEXT NOT NULL,
    category TEXT NOT NULL,
    save_id TEXT NOT NULL,
    game_day TEXT NOT NULL,
    game_time TEXT NOT NULL,
    occurred_at DATETIME NOT NULL,
    which_farm TEXT NOT NULL DEFAULT '',
    location_name TEXT,
    tile_x INTEGER,
    tile_y INTEGER,
    weather TEXT,
    daily_luck REAL
);
```

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 事件唯一 ID，供所有事件详情表、子表的 `game_event_id` 关联 |
| `event_type` | TEXT | NOT NULL | 事件类型，取值见第 1 节 |
| `category` | TEXT | NOT NULL | 行为分类，取值见第 1 节 |
| `save_id` | TEXT | NOT NULL | 所属存档（存档目录名） |
| `game_day` | TEXT | NOT NULL | 所属游戏日期（`Game1.Date.ToString()` 的文本） |
| `game_time` | TEXT | NOT NULL | 游戏内时间文本（如 `06:00`） |
| `occurred_at` | DATETIME | NOT NULL | 现实时间，默认按 ISO 8601 文本存储，便于排查和排序 |
| `which_farm` | TEXT | NOT NULL DEFAULT `''` | 农场类型 |
| `location_name` | TEXT | 可空 | 事件触发时的地图名称 |
| `tile_x` | INTEGER | 可空 | 事件关联的瓦片 X 坐标 |
| `tile_y` | INTEGER | 可空 | 事件关联的瓦片 Y 坐标 |
| `weather` | TEXT | 可空 | 事件发生地点上下文的天气代码（`sunny`、`rainy`、`stormy`、`snowy`、`windy`、`green_rain`）；无法获取时为 `NULL` |
| `daily_luck` | REAL | 可空 | 玩家当天运势原始数值（`Game1.player.DailyLuck`，通常范围 -0.2~0.2，包含特殊魅力加成）；无法获取时为 `NULL` |

天气与运势说明：

- `weather` 取事件发生时 `Game1.currentLocation.GetWeather()` 对应的地点上下文天气，而非固定取农场（Default）天气；例如姜岛与山谷的天气可能不同。判定优先级：绿雨 > 雷雨 > 雨天 > 雪天 > 大风 > 晴天；无上述天气标志的日期（包括普通晴天、节日、婚礼日）记为 `sunny`。
- `daily_luck` 为游戏原始数值，正数偏好运、负数偏霉运，`0` 附近为中性；解析方可自行按区间转换为文字运势。

索引：

- `idx_game_events_save_id_occurred_at`：`(save_id, occurred_at)`
- `idx_game_events_save_id_game_day`：`(save_id, game_day)`
- `idx_game_events_event_type`：`(event_type)`
- `idx_game_events_category`：`(category)`

坐标说明：除以下事件使用事件目标瓦片外，其余事件使用事件触发时玩家所在瓦片坐标。

- `crop_planting`
- `crop_watering`
- `crop_fertilizing`
- `tree_planting`
- `grass_planting`
- `crop_harvest`
- `trash_can_search`

## 3. `game_events` 与其他表的结构关系

### 3.1 关系模型

```text
game_events (1)
   │
   ├── 0..1  <event_type 对应的详情表>   （通常 game_event_id 唯一索引，1:1；npc_heart_event_details 为 0..N，非唯一索引，1:N）
   │
   └── 0..N  <event_type 对应的子表>     （game_event_id 非唯一索引，1:N）
```

- 所有事件详情表和子表都以 `game_event_id` 逻辑关联 `game_events.id`，不建 SQLite `FOREIGN KEY`，也不级联删除。
- **详情表（通常 1:1）**：每个事件的详情表都有一个 `game_event_id` 唯一索引（索引名格式通常为 `idx_<表名>_game_event_id`），保证一条 `game_events` 记录最多对应一条详情记录；例外是 `npc_heart_event_details`：多 NPC 红心事件一条 `game_events` 记录对应多条详情记录，`game_event_id` 上为非唯一索引（1:N）。
- **子表（1:N）**：掉落物、奖励、宝箱物品、损失物品、被摧毁物等子表在 `game_event_id` 上建立非唯一索引（`idx_<表名>_game_event_id`），一条事件可对应 0 到多条子记录。
- 特殊索引：`quest_event_details` 除 `game_event_id` 唯一索引外，还有 `idx_quest_event_details_quest_id`（`quest_id` 非唯一索引），可按任务唯一 ID 跨事件查询。
- 事件的 `game_events` 表字段对每种事件都存在；具体事件额外数据在对应详情/子表中。
- 解析建议：先按 `save_id`、`event_type`、`game_day` 等筛选 `game_events`，再根据 `event_type` 到第 4 节找到对应详情表和子表，分别按 `game_event_id = game_events.id` 关联。

### 3.2 表清单

| 类别 | 表名 | 与 `game_events` 关系 |
| --- | --- | --- |
| 公共事件表 | `game_events` | 主表 |
| 1:1 详情表 | 第 4 节每个事件列出的详情表 | `game_event_id` 唯一索引关联 `game_events.id` |
| 1:N 详情表 | `npc_heart_event_details`（多 NPC 群组红心事件一条事件对应多条详情） | `game_event_id` 非唯一索引关联 `game_events.id` |
| 1:N 子表 | `hoe_digging_event_drops`、`fish_caught_event_treasures`、`tree_chopped_event_drops`、`ore_mined_event_drops`、`museum_donation_event_reward`、`quest_event_rewards`、`monster_defeated_event_drops`、`player_fainted_event_lost_items`、`milestone_event_rewards`、`bomb_explosion_event_destroyed_objects`、`bomb_explosion_event_drops`（共 11 张） | `game_event_id` 非唯一索引关联 `game_events.id` |

## 4. 各事件相关表结构与字段注释

以下按事件分组，同一事件的主表、详情表与子表放在一起。

### 4.1 `npc_dialogue` — NPC 对话

- 关系：`game_events` 1:1 `npc_dialogue_event_details`（`game_event_id` 唯一索引）；无子表。

#### `npc_dialogue_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `npc_name` | TEXT | NOT NULL | NPC 内部名称 |
| `npc_display_name` | TEXT | NOT NULL | NPC 显示名称 |
| `dialogue_text` | TEXT | NOT NULL | 当前这条对话内容 |

### 4.2 `hoe_digging` — 锄头挖掘

- 关系：`game_events` 1:1 `hoe_digging_event_details`；1:N `hoe_digging_event_drops`。

#### `hoe_digging_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `hoe_level` | INTEGER | NOT NULL | 锄头升级等级（0~4） |
| `stamina_cost` | REAL | NOT NULL | 本次挖掘实际扣除的体力值 |
| `is_charged` | INTEGER | NOT NULL | 是否蓄力（0/1） |

#### `hoe_digging_event_drops`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 掉落记录唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id`；一条事件可对应多条掉落记录 |
| `item_id` | TEXT | NOT NULL | 物品的 `QualifiedItemId` |
| `item_name` | TEXT | NOT NULL | 物品显示名称 |
| `quantity` | INTEGER | NOT NULL | 物品数量（同一物品与品质合并数量） |
| `quality` | INTEGER | NOT NULL | 物品品质（游戏原始品质整数，如 0/1/2/4） |

### 4.3 `item_purchased` — 物品购买

- 关系：`game_events` 1:1 `item_purchased_event_details`；无子表。

#### `item_purchased_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `item_id` | TEXT | NOT NULL | 物品 ID：普通物品为 `QualifiedItemId`，建筑为建筑类型 ID，动物为动物类型 ID |
| `item_name` | TEXT | NOT NULL | 物品显示名称 |
| `quantity` | INTEGER | NOT NULL | 购买数量 |
| `quality` | INTEGER | NOT NULL | 物品品质（游戏原始品质整数） |
| `unit_price` | INTEGER | NOT NULL | 实际单价 |
| `total_price` | INTEGER | NOT NULL | 实际总价（实际金币支出） |
| `shop_id` | TEXT | NOT NULL | 商店 ID |
| `shop_name` | TEXT | NOT NULL | 商店显示名称 |

### 4.4 `item_sold` — 物品出售

- 关系：`game_events` 1:1 `item_sold_event_details`；无子表。

#### `item_sold_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `item_id` | TEXT | NOT NULL | 物品的 `QualifiedItemId` |
| `item_name` | TEXT | NOT NULL | 物品显示名称 |
| `quantity` | INTEGER | NOT NULL | 出售数量 |
| `quality` | INTEGER | NOT NULL | 物品品质（游戏原始品质整数） |
| `unit_price` | INTEGER | NOT NULL | 实际单价 |
| `total_price` | INTEGER | NOT NULL | 实际总价（实际金币收入） |
| `channel` | TEXT | NOT NULL | 交易渠道（`shop` 或 `shipping_bin`） |
| `shop_id` | TEXT | 可空 | 商店 ID；出货箱出售时为 `NULL` |
| `shop_name` | TEXT | 可空 | 商店显示名称；出货箱出售时为 `NULL` |

### 4.5 `trash_can_search` — 翻垃圾桶

- 关系：`game_events` 1:1 `trash_can_search_event_details`；无子表。
- `game_events.tile_x` / `tile_y` 为垃圾桶所在瓦片。

#### `trash_can_search_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `trash_can_id` | TEXT | NOT NULL | 垃圾桶 ID（旧数字 ID 0~7 已归一化为命名 ID） |
| `item_id` | TEXT | 可空 | 找到物品的 `QualifiedItemId`；未找到物品时为 `NULL` |
| `item_name` | TEXT | 可空 | 物品显示名称；未找到物品时为 `NULL` |
| `quantity` | INTEGER | NOT NULL | 物品数量；未找到物品时为 0 |
| `quality` | INTEGER | NOT NULL | 物品品质；未找到物品时为 0 |
| `is_mega_success` | INTEGER | NOT NULL | 是否超级成功（0/1） |
| `is_double_mega_success` | INTEGER | NOT NULL | 是否双重超级成功（0/1） |
| `witness_npc_id` | TEXT | 可空 | 目击 NPC 内部名；未发现目击者时为 `NULL` |
| `witness_npc_name` | TEXT | 可空 | 目击 NPC 显示名称；未发现目击者时为 `NULL` |
| `friendship_change` | INTEGER | 可空 | 本次实际好感度变化值；未发现目击者时为 `NULL` |

### 4.6 `crop_planting` — 农作物种植

- 关系：`game_events` 1:1 `crop_planting_event_details`；无子表。
- `game_events.tile_x` / `tile_y` 为种植目标瓦片。

#### `crop_planting_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `seed_id` | TEXT | NOT NULL | 实际使用的种子 `QualifiedItemId`（混合种子保留原种子 ID） |
| `seed_name` | TEXT | NOT NULL | 种子显示名称 |
| `is_garden_pot` | INTEGER | NOT NULL | 是否种在花盆中（0/1） |

### 4.7 `tree_planting` — 树苗种植

- 关系：`game_events` 1:1 `tree_planting_event_details`；无子表。
- `game_events.tile_x` / `tile_y` 为种植目标瓦片。

#### `tree_planting_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `item_id` | TEXT | NOT NULL | 实际使用的树苗 `QualifiedItemId` |
| `item_name` | TEXT | NOT NULL | 树苗显示名称 |
| `is_garden_pot` | INTEGER | NOT NULL | 是否种在花盆中（0/1） |

### 4.8 `grass_planting` — 草籽种植

- 关系：`game_events` 1:1 `grass_planting_event_details`；无子表。
- `game_events.tile_x` / `tile_y` 为放置目标瓦片。

#### `grass_planting_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `item_id` | TEXT | NOT NULL | 实际使用的草籽 `QualifiedItemId` |
| `item_name` | TEXT | NOT NULL | 草籽显示名称 |

### 4.9 `crop_harvest` — 农作物收获

- 关系：`game_events` 1:1 `crop_harvest_event_details`；无子表。
- `game_events.tile_x` / `tile_y` 为收获目标瓦片。
- `game_events.category` 记录收获类型：`crop`、`fruit`、`mushroom`。

#### `crop_harvest_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `item_id` | TEXT | NOT NULL | 实际获得物品的 `QualifiedItemId` |
| `item_name` | TEXT | NOT NULL | 物品显示名称 |
| `quantity` | INTEGER | NOT NULL | 本次成功操作实际获得数量 |
| `quality` | INTEGER | NOT NULL | 游戏原始品质整数；没有品质时为 0 |

### 4.10 `fish_caught` — 钓鱼

- 关系：`game_events` 1:1 `fish_caught_event_details`；1:N `fish_caught_event_treasures`。
- `game_events.category` 为 `success`、`escaped`、`failed`。

#### `fish_caught_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `item_id` | TEXT | 可空 | 钓起物品的 `QualifiedItemId`；失败或逃脱时为 `NULL` |
| `item_name` | TEXT | 可空 | 物品显示名称；失败或逃脱时为 `NULL` |
| `quantity` | INTEGER | NOT NULL | 实际获得数量（一次可钓起多条鱼）；失败或逃脱时为 0 |
| `quality` | INTEGER | NOT NULL | 实际品质；失败或逃脱时为 0 |
| `fish_size` | INTEGER | 可空 | 鱼的尺寸（厘米，按游戏公制显示换算并四舍五入）；非鱼类、失败或逃脱时为 `NULL` |
| `is_perfect` | INTEGER | NOT NULL | 是否完美钓鱼（0/1） |
| `has_treasure` | INTEGER | NOT NULL | 是否获得宝箱（0/1）；仅出现未获得时为 0 |
| `duration_seconds` | REAL | 可空 | 从抛竿到成功钓起的耗时（秒）；失败或逃脱时为 `NULL` |

#### `fish_caught_event_treasures`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 宝箱物品记录唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id`；一条钓鱼事件可对应多条宝箱物品记录 |
| `item_id` | TEXT | NOT NULL | 物品的 `QualifiedItemId` |
| `item_name` | TEXT | NOT NULL | 物品显示名称 |
| `quantity` | INTEGER | NOT NULL | 物品数量（同物品同品质合并数量） |
| `quality` | INTEGER | NOT NULL | 物品品质（游戏实际品质，没有品质时为 0） |

### 4.11 `forage_collected` — 采集

- 关系：`game_events` 1:1 `forage_collected_event_details`；无子表。
- 采集来源包含地面生成采集物、野生灌木野果、干草与纤维；`game_events.tile_x` / `tile_y` 取玩家所在瓦片。
- 家畜过夜产物与松露归入 `animal_produce_collected`，不写入本事件。
- 干草的 `item_id` 为 `(O)178`，纤维为 `(O)771`。

#### `forage_collected_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `item_id` | TEXT | NOT NULL | 实际获得物品的 `QualifiedItemId` |
| `item_name` | TEXT | NOT NULL | 物品显示名称 |
| `quantity` | INTEGER | NOT NULL | 本次实际获得数量 |
| `quality` | INTEGER | NOT NULL | 游戏原始品质整数；没有品质时为 0 |

### 4.12 `tree_chopped` — 伐木

- 关系：`game_events` 1:1 `tree_chopped_event_details`；1:N `tree_chopped_event_drops`。

#### `tree_chopped_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `tree_type` | TEXT | NOT NULL | 树木类型中文名称（野生树、果树按游戏数据映射，大树桩/大型原木/树枝等为固定中文名称） |

#### `tree_chopped_event_drops`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 掉落记录唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id`；一条伐木事件可对应多条掉落记录 |
| `item_id` | TEXT | NOT NULL | 实际获得物品的 `QualifiedItemId` |
| `item_name` | TEXT | NOT NULL | 物品显示名称 |
| `quantity` | INTEGER | NOT NULL | 本次实际获得数量（同物品同品质合并数量） |
| `quality` | INTEGER | NOT NULL | 游戏原始品质整数；没有品质时为 0 |

### 4.13 `ore_mined` — 挖矿

- 关系：`game_events` 1:1 `ore_mined_event_details`；1:N `ore_mined_event_drops`。

#### `ore_mined_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `stone_id` | TEXT | NOT NULL | 矿石节点游戏原始 ID（矿石节点取对象 `ItemId`，资源块取 `parentSheetIndex`） |
| `stone_type` | TEXT | NOT NULL | 矿石节点中文名称 |
| `pickaxe_level` | INTEGER | NOT NULL | 击碎节点时的镐子升级等级（0~4） |

#### `ore_mined_event_drops`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 掉落记录唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id`；一条挖矿事件可对应多条掉落记录 |
| `item_id` | TEXT | NOT NULL | 实际获得物品的 `QualifiedItemId` |
| `item_name` | TEXT | NOT NULL | 物品显示名称 |
| `quantity` | INTEGER | NOT NULL | 本次实际获得数量（同物品同品质合并数量） |
| `quality` | INTEGER | NOT NULL | 游戏原始品质整数；没有品质时为 0 |

### 4.14 `museum_donation_event` — 博物馆捐赠

- 关系：`game_events` 1:1 `museum_donation_event_details`；1:N `museum_donation_event_reward`。

#### `museum_donation_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `item_id` | TEXT | NOT NULL | 捐赠物品的 `QualifiedItemId` |
| `item_name` | TEXT | NOT NULL | 捐赠物品显示名称 |

#### `museum_donation_event_reward`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 奖励记录唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id`；一条捐赠事件可对应多条奖励记录 |
| `reward_id` | TEXT | NOT NULL | 游戏 `Data/MuseumRewards` 奖励 ID |
| `reward_item_id` | TEXT | 可空 | 奖励物品的 `QualifiedItemId`；非物品奖励为 `NULL` |
| `reward_item_name` | TEXT | 可空 | 奖励物品显示名称；非物品奖励为 `NULL` |
| `quantity` | INTEGER | NOT NULL | 奖励物品数量；非物品奖励为 0 |

### 4.15 `quest_event` — 任务事件

- 关系：`game_events` 1:1 `quest_event_details`；1:N `quest_event_rewards`。
- `quest_event_details.status` 取值：`completed`、`failed`。
- `quest_event_details.quest_id` 格式：普通任务为 `Quest.id`；每日任务为 `daily_<dayQuestAccepted>`；特别订单为 `special_order_<questKey>_<generationSeed>`。
- `quest_event_details` 额外有 `quest_id` 非唯一索引，用于跨事件按任务唯一 ID 查询。

#### `quest_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `quest_id` | TEXT | NOT NULL | 任务唯一 ID（普通任务 `Quest.id`，每日任务 `daily_<dayQuestAccepted>`，特别订单 `special_order_<questKey>_<generationSeed>`） |
| `quest_name` | TEXT | NOT NULL | 任务名称 |
| `quest_description` | TEXT | NOT NULL | 任务描述 |
| `current_objective` | TEXT | NOT NULL | 当前目标文本；多个目标用换行拼接 |
| `npc_id` | TEXT | 可空 | 发布者或目标 NPC 内部名；无关联 NPC 时为 `NULL` |
| `npc_name` | TEXT | 可空 | 发布者或目标 NPC 显示名称；无关联 NPC 时为 `NULL` |
| `status` | TEXT | NOT NULL | 任务状态（`completed`、`failed`） |

#### `quest_event_rewards`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 奖励记录唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id`；一条任务完成事件可对应多条奖励记录 |
| `reward_type` | TEXT | NOT NULL | 奖励类型（`money`、`item`、`friendship`、`gems`、`mail`、`reset_event`） |
| `reward_id` | TEXT | 可空 | 奖励标识（如物品 `QualifiedItemId`、NPC 内部名、邮件 ID、事件 ID） |
| `reward_name` | TEXT | 可空 | 奖励显示名称（如物品显示名称、NPC 显示名称） |
| `quantity` | INTEGER | NOT NULL | 奖励数量（金币金额、物品数量、好感度点数、宝石数量；邮件与事件为 1） |

### 4.16 `item_crafted` — 手工制作

- 关系：`game_events` 1:1 `item_crafted_event_details`；无子表。

#### `item_crafted_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `item_id` | TEXT | NOT NULL | 实际产出物品的 `QualifiedItemId`（大件家具为 `(BC)` 开头） |
| `item_name` | TEXT | NOT NULL | 实际产出物品显示名称 |
| `quantity` | INTEGER | NOT NULL | 一次点击中本次实际产出数量（相同物品累加数量，不同物品拆分事件） |

### 4.17 `item_cooked` — 烹饪

- 关系：`game_events` 1:1 `item_cooked_event_details`；无子表。

#### `item_cooked_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `item_id` | TEXT | NOT NULL | 实际产出物品的 `QualifiedItemId` |
| `item_name` | TEXT | NOT NULL | 实际产出物品显示名称 |
| `quantity` | INTEGER | NOT NULL | 一次点击中本次实际产出数量（相同物品累加数量，不同物品拆分事件） |

### 4.18 `monster_defeated` — 怪物击败

- 关系：`game_events` 1:1 `monster_defeated_event_details`；1:N `monster_defeated_event_drops`。

#### `monster_defeated_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `monster_id` | TEXT | NOT NULL | 怪物内部名称（如 `Green Slime`、`Frost Jelly`） |
| `monster_name` | TEXT | NOT NULL | 怪物显示名称 |
| `floor_level` | INTEGER | 可空 | 洞穴层数（矿洞 1~120、骷髅洞穴从 1 开始、采石场矿洞 1、火山地牢 1~10）；非洞穴地点为 `NULL` |
| `weapon` | TEXT | 可空 | 武器显示名称；未使用近战武器或弹弓时为 `NULL` |
| `weapon_id` | TEXT | 可空 | 武器 `QualifiedItemId`；未使用近战武器或弹弓时为 `NULL` |
| `weapon_level` | INTEGER | NOT NULL | 武器内部物品等级（`MeleeWeapon.getItemLevel()`）；无等级时为 0 |

#### `monster_defeated_event_drops`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 掉落记录唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id`；一条怪物击败事件可对应多条掉落记录 |
| `item_id` | TEXT | NOT NULL | 实际掉落物品的 `QualifiedItemId` |
| `item_name` | TEXT | NOT NULL | 物品显示名称 |
| `quantity` | INTEGER | NOT NULL | 同物品同品质合并后的掉落数量 |
| `quality` | INTEGER | NOT NULL | 游戏原始品质整数；没有品质时为 0 |

### 4.19 `player_fainted` — 玩家晕倒/击倒

- 关系：`game_events` 1:1 `player_fainted_event_details`；1:N `player_fainted_event_lost_items`。
- `game_events.category` 取值：`exhausted`、`late_night`、`knocked_out`。

#### `player_fainted_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `floor_level` | INTEGER | 可空 | 洞穴层数（沿用怪物事件规则）；非洞穴地点为 `NULL` |
| `monster_id` | TEXT | 可空 | 导致击倒的怪物内部名称；非怪物伤害为 `NULL` |
| `monster_name` | TEXT | 可空 | 导致击倒的怪物显示名称；非怪物伤害为 `NULL` |
| `stamina` | REAL | NOT NULL | 晕倒/击倒时的实际体力值（可为负数） |
| `health` | INTEGER | NOT NULL | 晕倒/击倒时的实际生命值（被击倒为 0） |

#### `player_fainted_event_lost_items`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 记录唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id`；一条晕倒/击倒事件可对应多条损失记录 |
| `item_id` | TEXT | NOT NULL | 丢失物品的 `QualifiedItemId`；金币损失为 `(O)GoldCoin` |
| `item_name` | TEXT | NOT NULL | 物品显示名称；金币损失为 `金币` |
| `quantity` | INTEGER | NOT NULL | 丢失数量；金币损失为损失金币金额 |
| `quality` | INTEGER | NOT NULL | 游戏原始品质整数；金币损失为 0 |

### 4.20 `milestone_event` — 里程碑事件

- 关系：`game_events` 1:1 `milestone_event_details`；1:N `milestone_event_rewards`。
- `game_events.category` 取值：`community_center`、`joja`。
- 详情表节点区分：
  - 贡献包完成：`bundle_id` / `bundle_name` 有值，同时记录所在区域 `area_id` / `area_name`；`project_id` / `project_name` 为 `NULL`。
  - 区域完成：`bundle_id` / `bundle_name` 为 `NULL`，`area_id` / `area_name` 有值。
  - 社区中心整体完成：上述 `bundle_*`、`area_*` 全部为 `NULL`。
  - Joja 里程碑：`project_id` / `project_name` 有值，`bundle_*`、`area_*` 为 `NULL`。

#### `milestone_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `bundle_id` | INTEGER | 可空 | 贡献包序号（`Bundle.bundleIndex`）；非贡献包完成时为 `NULL` |
| `bundle_name` | TEXT | 可空 | 贡献包显示名称；非贡献包完成时为 `NULL` |
| `area_id` | INTEGER | 可空 | 区域编号（社区中心 0~5，废弃 Joja 超市为 6）；非区域完成或贡献包完成时为 `NULL` |
| `area_name` | TEXT | 可空 | 区域显示名称；非区域完成或贡献包完成时为 `NULL` |
| `project_id` | TEXT | 可空 | Joja 里程碑标识（`jojaMember`、`jojaVault`、`jojaBoilerRoom`、`jojaCraftsRoom`、`jojaPantry`、`jojaFishTank`、`jojaMovieTheater`）；非 Joja 事件时为 `NULL` |
| `project_name` | TEXT | 可空 | Joja 里程碑显示名称；非 Joja 事件时为 `NULL` |

#### `milestone_event_rewards`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 奖励记录唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id`；一条里程碑事件可对应多条奖励记录 |
| `reward_type` | TEXT | NOT NULL | 奖励类型（`item` 物品奖励、`unlock` 解锁类奖励） |
| `reward_id` | TEXT | NOT NULL | 物品 `QualifiedItemId` 或解锁标识（如 `ccPantry`、`ccMovieTheater`） |
| `reward_name` | TEXT | NOT NULL | 物品显示名称或解锁显示名称（如 `温室`、`桥梁`、`电影院`） |
| `quantity` | INTEGER | NOT NULL | 物品数量；解锁类固定为 1 |
| `quality` | INTEGER | NOT NULL | 物品品质；解锁类固定为 0 |

### 4.21 `artisan_goods_harvest` — 手工制品收获

- 关系：`game_events` 1:1 `artisan_goods_harvest_event_details`；无子表。

#### `artisan_goods_harvest_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `item_id` | TEXT | NOT NULL | 实际收入背包物品的 `QualifiedItemId` |
| `item_name` | TEXT | NOT NULL | 物品显示名称 |
| `quantity` | INTEGER | NOT NULL | 实际收入背包数量 |
| `quality` | INTEGER | NOT NULL | 实际收入背包品质（游戏原始品质整数，如陈酿后的品质） |
| `machine_id` | TEXT | NOT NULL | 来源机器 `QualifiedItemId` 或建筑类型标识（鱼塘为 `Fish Pond`） |
| `machine_name` | TEXT | NOT NULL | 来源机器显示名称 |

### 4.22 `animal_petted` — 家畜/宠物摸摸

- 关系：`game_events` 1:1 `animal_petted_event_details`；无子表。

#### `animal_petted_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `animal_type_id` | TEXT | NOT NULL | 动物类型内部名（FarmAnimal 为 `type.Value`，宠物为 `petType.Value`） |
| `animal_type_name` | TEXT | NOT NULL | 动物类型显示名称 |
| `animal_name` | TEXT | NOT NULL | 动物个体名字 |
| `animal_unique_id` | TEXT | NOT NULL | 动物个体唯一 ID（FarmAnimal 为 `myID` 文本，宠物为 `petId` GUID 文本） |
| `friendship_before` | INTEGER | NOT NULL | 摸摸前的好感度 |
| `friendship_after` | INTEGER | NOT NULL | 摸摸后的好感度 |

### 4.23 `animal_produce_collected` — 家畜产物收集

- 关系：`game_events` 1:1 `animal_produce_collected_event_details`；无子表。
- 仅单人游戏记录；来源包含挤奶桶/剪刀收取、地面过夜产物与松露 `(O)430` 拾取、自动采集器箱子取物；`game_events.tile_x` / `tile_y` 取玩家所在瓦片。

#### `animal_produce_collected_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `item_id` | TEXT | NOT NULL | 实际获得物品的 `QualifiedItemId` |
| `item_name` | TEXT | NOT NULL | 物品显示名称 |
| `quantity` | INTEGER | NOT NULL | 实际获得数量（含黄金动物饼干双倍） |
| `quality` | INTEGER | NOT NULL | 实际品质（游戏原始品质整数） |
| `animal_type_id` | TEXT | 可空 | 来源动物类型内部名；地面/自动采集器无法获取时为 `NULL` |
| `animal_type_name` | TEXT | 可空 | 来源动物类型显示名称；无法获取时为 `NULL` |
| `animal_name` | TEXT | 可空 | 来源动物个体名字；无法获取时为 `NULL` |
| `animal_unique_id` | TEXT | 可空 | 来源动物个体唯一 ID；无法获取时为 `NULL` |

### 4.24 `skill_level_up` — 玩家技能升级

- 关系：`game_events` 1:1 `skill_level_up_event_details`；无子表。

#### `skill_level_up_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `skill_id` | TEXT | NOT NULL | 技能内部标识（`0~4` 字符串） |
| `skill_name` | TEXT | NOT NULL | 技能显示名称（如 `耕种`） |
| `level_before` | INTEGER | NOT NULL | 升级前等级 |
| `level_after` | INTEGER | NOT NULL | 升级后等级 |
| `profession_id` | INTEGER | 可空 | 选择的职业 ID；非职业等级或未选择职业时为 `NULL` |
| `profession_name` | TEXT | 可空 | 选择的职业名称；非职业等级或未选择职业时为 `NULL` |

### 4.25 `bomb_exploded` — 炸弹爆炸

- 关系：`game_events` 1:1 `bomb_explosion_event_details`；1:N `bomb_explosion_event_destroyed_objects`、`bomb_explosion_event_drops`。

#### `bomb_explosion_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `bomb_id` | TEXT | NOT NULL | 炸弹物品 `QualifiedItemId`（如 `(O)287`） |
| `bomb_name` | TEXT | NOT NULL | 炸弹显示名称 |
| `radius` | INTEGER | NOT NULL | 爆炸半径（3 / 5 / 7） |

#### `bomb_explosion_event_destroyed_objects`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 记录唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id`；一条爆炸事件可对应多条被摧毁物记录 |
| `target_type` | TEXT | NOT NULL | 被摧毁物类型（`object`、`crop`、`tree`、`fruit_tree`、`grass`、`monster`） |
| `target_id` | TEXT | NOT NULL | 物品 `QualifiedItemId` 或地形/怪物标识 |
| `target_name` | TEXT | NOT NULL | 物品、地形或怪物显示名称 |
| `quantity` | INTEGER | NOT NULL | 同类型同标识合并数量 |

#### `bomb_explosion_event_drops`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 掉落记录唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id`；一条爆炸事件可对应多条掉落记录 |
| `item_id` | TEXT | NOT NULL | 实际掉落物品 `QualifiedItemId` |
| `item_name` | TEXT | NOT NULL | 物品显示名称 |
| `quantity` | INTEGER | NOT NULL | 同物品合并后的掉落数量 |

### 4.26 `npc_gift` — NPC 送礼

- 关系：`game_events` 1:1 `npc_gift_event_details`；无子表。

#### `npc_gift_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `npc_id` | TEXT | NOT NULL | NPC 内部名称 |
| `npc_name` | TEXT | NOT NULL | NPC 显示名称 |
| `item_id` | TEXT | NOT NULL | 礼物 `QualifiedItemId` |
| `item_name` | TEXT | NOT NULL | 礼物显示名称 |
| `quality` | INTEGER | NOT NULL | 礼物品质 |
| `reaction` | TEXT | NOT NULL | NPC 喜好反应（`love`、`like`、`neutral`、`dislike`、`hate`、`special`） |
| `response_text` | TEXT | 可空 | NPC 回应文本；花束/美人鱼吊坠与事件脚本送礼等不记录回应文本时为 `NULL` |

### 4.27 `npc_friendship_changed` — NPC 好感度变化

- 关系：`game_events` 1:1 `npc_friendship_changed_event_details`；无子表。

#### `npc_friendship_changed_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `npc_id` | TEXT | NOT NULL | NPC 内部名称 |
| `npc_name` | TEXT | NOT NULL | NPC 显示名称 |
| `friendship_before` | INTEGER | NOT NULL | 变化前好感度点数 |
| `friendship_after` | INTEGER | NOT NULL | 变化后好感度点数 |
| `friendship_change` | INTEGER | NOT NULL | 实际好感度变化值（变化后减变化前，可为负） |
| `change_reason` | TEXT | NOT NULL | 变化来源（英文），取值及中文含义见第 5 节 |

### 4.28 `crop_watering` — 农作物浇水

- 关系：`game_events` 1:1 `crop_watering_event_details`；无子表。
- `game_events.tile_x` / `tile_y` 为浇水瓦片。
- 一次蓄力浇水覆盖多个格子时，每个由干变湿的格子各产生一条事件。

#### `crop_watering_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `crop_item_id` | TEXT | 可空 | 浇水瓦片上作物的收获物 `QualifiedItemId`；空格子为 `NULL` |
| `crop_item_name` | TEXT | 可空 | 作物的收获物显示名称；空格子为 `NULL` |
| `can_level` | INTEGER | NOT NULL | 浇水壶升级等级（0~4） |
| `is_charged` | INTEGER | NOT NULL | 是否蓄力浇水（0/1） |
| `stamina_cost` | REAL | NOT NULL | 本次使用水壶实际扣除的体力值 |
| `is_garden_pot` | INTEGER | NOT NULL | 是否在花盆中浇水（0/1） |

### 4.29 `crop_fertilizing` — 农作物施肥

- 关系：`game_events` 1:1 `crop_fertilizing_event_details`；无子表。
- `game_events.tile_x` / `tile_y` 为施肥瓦片。

#### `crop_fertilizing_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `fertilizer_id` | TEXT | NOT NULL | 实际使用的肥料 `QualifiedItemId` |
| `fertilizer_name` | TEXT | NOT NULL | 肥料显示名称 |
| `crop_item_id` | TEXT | 可空 | 施肥瓦片上作物的收获物 `QualifiedItemId`；空格子为 `NULL` |
| `crop_item_name` | TEXT | 可空 | 作物的收获物显示名称；空格子为 `NULL` |
| `is_garden_pot` | INTEGER | NOT NULL | 是否在花盆中施肥（0/1） |

### 4.30 `npc_heart_event` — NPC 红心事件

- 关系：`game_events` 1:N `npc_heart_event_details`（`game_event_id` 非唯一索引）；无子表。
- 一条事件记录对应从事件数据 `Data/Events/<地点>` 的 `f <NPC> <好感度点数>` 条件解析出的每个 NPC 各一条详情记录；多 NPC 群组事件写入多条。
- `heart_level_event` 为几心事件，按 `heart_points / 250` 向下取整（如 `heart_points = 1000` 记录 4 心事件）；不是 250 的整倍数时同样向下取整（如 Linus 50 记为 0、Shane 1700 记为 6）。

#### `npc_heart_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id`；一条 NPC 红心事件可对应多条详情记录 |
| `npc_id` | TEXT | NOT NULL | NPC 内部名称 |
| `npc_name` | TEXT | NOT NULL | NPC 显示名称 |
| `heart_points` | INTEGER | NOT NULL | 事件条件要求的好感度点数（`f <NPC> <点数>`） |
| `heart_level_event` | INTEGER | NOT NULL | 几心事件（`heart_points / 250` 向下取整，1 心 = 250 好感度点数） |

### 4.31 `player_outfit_changed` — 玩家穿搭

- 关系：`game_events` 1:1 `player_outfit_changed_event_details`；无子表。
- `game_events.category` 取值：`hat`（头饰）、`ring`（戒指）、`clothes`（衣服）、`shoes`（鞋子）；左右戒指都归 `ring`，上衣和裤子都归 `clothes`，不记录具体槽位，可通过 `item_id` / `previous_item_id` 的 `QualifiedItemId` 前缀区分（`(H)` 头饰、`(R)` 戒指、`(S)` 上衣、`(P)` 裤子、`(B)` 鞋子）。
- 一次操作同时改变多个部位时，为每个变化的槽位各记录一条事件。
- 穿戴、替换、脱下均记录：脱下时 `item_id` / `item_name` 为 `NULL`；原槽位为空时 `previous_item_id` / `previous_item_name` 为 `NULL`。

#### `player_outfit_changed_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `item_id` | TEXT | 可空 | 新装备物品 `QualifiedItemId`；脱下装备、槽位变空时为 `NULL` |
| `item_name` | TEXT | 可空 | 新装备物品显示名称；脱下装备时为 `NULL` |
| `previous_item_id` | TEXT | 可空 | 被替换或脱下的旧物品 `QualifiedItemId`；原槽位为空时为 `NULL` |
| `previous_item_name` | TEXT | 可空 | 旧物品显示名称；原槽位为空时为 `NULL` |

### 4.32 `tv_watched` — 看电视

- 关系：`game_events` 1:1 `tv_watched_event_details`；无子表。
- 观看时间使用公共表 `game_events.game_time`（如 `14:20`），详情表不重复存时间。
- `program_id` 为节目英文标识，`program_name` 为固定中文显示名称，对应关系见第 5 节。
- 同一天重复观看同一频道每次记录一条；选择 `(Leave)` 离开电视不记录；绿雨天选择非 `(Leave)` 频道选项时实际播放绿雨雪花屏，记录 `green_rain`。

#### `tv_watched_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `program_id` | TEXT | NOT NULL | 节目英文标识（`weather`、`fortune`、`livin_off_the_land`、`queen_of_sauce`、`fishing`、`cursed_doll`、`green_rain`） |
| `program_name` | TEXT | NOT NULL | 节目固定中文显示名称（`天气预报`、`运势占卜`、`离地生活`、`酱料女皇`、`钓鱼频道`、`???`、`绿雨雪花屏`） |

### 4.33 `home_decoration` — 装修

- 关系：`game_events` 1:1 `home_decoration_event_details`；无子表。
- `game_events.category` 取值：`furniture`（家具）、`wallpaper`（壁纸）、`flooring`（地板）；可通过 `item_id` 的 `QualifiedItemId` 前缀进一步区分具体类型（`(F)` 家具、`(WP)` 壁纸、`(FL)` 地板）。
- 仅记录单人游戏中本地玩家在所有室内地点（`Location.IsOutdoors == false`）成功放置家具、壁纸或地板；户外放置、放置失败、拿起或移除不记录；房屋升级时的家具移动与新增不记录。
- 每次成功放置记录一条事件；挪动已有家具后重新放下也按放置记录；替换已有壁纸或地板同样记录新放置的装饰品，不记录旧值。
- `game_events.location_name` 为所在室内地点；`game_events.tile_x` / `tile_y` 取玩家所在瓦片坐标（与其他默认事件一致，不记录装饰品目标瓦片）。

#### `home_decoration_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `item_id` | TEXT | NOT NULL | 放置的装饰品 `QualifiedItemId`（家具 `(F)`、壁纸 `(WP)`、地板 `(FL)`） |
| `item_name` | TEXT | NOT NULL | 装饰品显示名称 |

### 4.34 `phone_call` — 通电话

- 关系：`game_events` 1:1 `phone_call_event_details`；无子表。
- `game_events.category` 取通话方向：`outgoing`（玩家外拨）、`incoming`（NPC 来电）。
- 仅记录单人游戏中本地玩家完成的外拨与接听的来电；拨号或事项菜单中选择挂断、按 ESC/关闭菜单退出不记录；来电铃响未接听不记录。
- 外拨：
  - Robin（`Carpenter`）、Clint（`Blacksmith`）、Pierre（`SeedShop`）、Marnie（`AnimalShop`）：在第二级事项菜单选择具体事项时记录，`action_id` 为游戏原始选项键，`action_name` 为固定中文名称；`npc_id` / `npc_name` 为被叫 NPC 内部名与显示名。
  - Gus（`Saloon`）、Marlon（`AdventureGuild`）：没有第二级事项菜单，拨通后立即记录，`action_id` 为电话菜单原始号码键 `Saloon` / `AdventureGuild`。
- 来电：玩家成功接听响铃电话后记录；`action_id` 为 `Data/IncomingPhoneCalls` 原始键（原版为 `0`~`7`），`action_name` 为固定中文主题。
  - 来电人取 `Data/IncomingPhoneCalls` 的 `FromNpc` / `FromDisplayName`：有 `FromNpc`（如 Vincent、Lewis、Pierre）时记录 `npc_id` 与 `npc_name`；只有显示名（如 Bear）时 `npc_id` 为 `NULL`、`npc_name` 为显示名；无法识别来电人（外语留言、HatMouse、诅咒娃娃、机器人等）时 `npc_id` 与 `npc_name` 均为 `NULL`。
- `game_events.location_name` 与 `tile_x` / `tile_y` 取事件触发时玩家所在位置。

#### `phone_call_event_details`

| 字段 | 类型 | 约束/可空 | 说明 |
| --- | --- | --- | --- |
| `id` | INTEGER | PRIMARY KEY AUTOINCREMENT | 详情唯一 ID |
| `game_event_id` | INTEGER | NOT NULL | 逻辑关联 `game_events.id` |
| `npc_id` | TEXT | 可空 | 电话对象 NPC 内部名（外拨被叫 NPC / 来电来电人）；来电无法识别身份时为 `NULL` |
| `npc_name` | TEXT | 可空 | 电话对象 NPC 显示名；来电无法识别身份时为 `NULL` |
| `action_id` | TEXT | NOT NULL | 通话事项原始标识：外拨为游戏选项键（如 `Carpenter_HouseCost`）或 `Saloon` / `AdventureGuild`；来电为 `Data/IncomingPhoneCalls` 原始键（原版 `0`~`7`） |
| `action_name` | TEXT | NOT NULL | 通话事项固定中文名称 |

### 4.35 `calendar_viewed` — 看日历

- 关系：仅记录 `game_events`，无详情表、无子表。
- `game_events.category` 取值：`billboard`（镇上公告栏日历）、`furniture`（日历家具 `(F)1402`）。
- 仅记录单人游戏中本地玩家打开日历菜单：覆盖镇上公告栏日历与点击日历家具两种入口；每次打开记录一条，点击具体日期、关闭日历不额外记录；公告栏的每日任务板（`Billboard 3`）与窗口大小调整重建日历菜单不记录。
- `game_events.location_name` 与 `tile_x` / `tile_y` 取事件触发时玩家所在位置。

## 5. 枚举与取值汇总

### 5.1 `npc_friendship_changed_event_details.change_reason`

| 取值 | 中文含义 |
| --- | --- |
| `talk` | 每日首次对话、子女对话 |
| `gift` | 送礼（含事件脚本 `receiveGift`） |
| `bouquet` | 接受花束 |
| `engagement` | 接受求婚 |
| `proposal_rejected` | 求婚被拒 |
| `kiss` | 亲吻配偶 |
| `quest` | 任务奖励（含交付、丢失物品、秘密任务、社交任务与 Lewis 短裤任务） |
| `special_order` | 特别订单好感奖励 |
| `event` | 事件脚本与对话选项 |
| `festival` | 节日活动（花舞节、Luau 汤、沙漠节 Jas 冰淇淋等） |
| `trash_can` | 翻垃圾桶被 NPC 看到 |
| `slingshot` | 弹弓击中 NPC |
| `spouse_jealousy` | 配偶嫉妒 |
| `spouse_monster` | 配偶击杀农舍怪物 |
| `mail` | 社区中心公告板感谢信 |
| `trigger_action` | 触发器行动 `AddFriendshipPoints` |
| `daily_decay` | 每日未对话自动衰减 |
| `weekly_gift_bonus` | 每周送礼次数奖励 |
| `breakup` | 枯萎花束分手 |
| `divorce` | 离婚清零 |
| `house_upgrade` | 潘姆房屋升级奖励 |
| `other` | 其他未归类来源（如调试命令） |

### 5.2 其他常用枚举

| 所在表.字段 | 取值 | 含义 |
| --- | --- | --- |
| `npc_gift_event_details.reaction` | `love`、`like`、`neutral`、`dislike`、`hate`、`special` | NPC 喜好反应；星之果实茶、接受花束/吊坠为 `special` |
| `item_sold_event_details.channel` | `shop`、`shipping_bin` | 商店出售 / 出货箱出售 |
| `game_events.category`（`crop_harvest`） | `crop`、`fruit`、`mushroom` | 农作物收获事件的收获类型：农作物（含巨型作物）/ 果树与茶树 / 蘑菇 |
| `game_events.category`（`player_outfit_changed`） | `hat`、`ring`、`clothes`、`shoes` | 头饰 / 戒指 / 衣服 / 鞋子 |
| `game_events.category`（`home_decoration`） | `furniture`、`wallpaper`、`flooring` | 家具 / 壁纸 / 地板 |
| `game_events.category`（`phone_call`） | `outgoing`、`incoming` | 玩家外拨 / NPC 来电 |
| `phone_call_event_details.action_id`（外拨） | `Carpenter_ShopStock`、`Carpenter_HouseCost`、`Carpenter_BuildingCost`、`Blacksmith_UpgradeCost`、`SeedShop_CheckSeedStock`、`AnimalShop_CheckAnimalPrices`、`Saloon`、`AdventureGuild` | 查看商店库存 / 查看房屋升级费用 / 查看建筑升级费用 / 查看工具升级费用 / 查看商店库存 / 查看家畜价格 / 询问营业与今日菜品 / 找回矿洞丢失物品（`action_name` 对应） |
| `phone_call_event_details.action_id`（来电） | `0`、`1`、`2`、`3`、`4`、`5`、`6`、`7` | 询问农场有没有猪（Vincent）/ 关心农场近况（Lewis）/ 感谢光顾并宣传商店（Pierre）/ 听不懂的预录留言（外语留言）/ 感谢酱料（Bear）/ 推销帽子（HatMouse）/ 诡异低语（诅咒娃娃）/ Joja 退款骗局（机器人） |
| `game_events.category`（`calendar_viewed`） | `billboard`、`furniture` | 镇上公告栏日历 / 日历家具 |
| `tv_watched_event_details.program_id` | `weather`、`fortune`、`livin_off_the_land`、`queen_of_sauce`、`fishing`、`cursed_doll`、`green_rain` | 天气预报 / 运势占卜 / 离地生活 / 酱料女皇 / 钓鱼频道 / `???` 诅咒娃娃频道 / 绿雨雪花屏；`program_name` 对应 `天气预报`、`运势占卜`、`离地生活`、`酱料女皇`、`钓鱼频道`、`???`、`绿雨雪花屏` |
| `quest_event_details.status` | `completed`、`failed` | 任务完成 / 任务失败 |
| `quest_event_rewards.reward_type` | `money`、`item`、`friendship`、`gems`、`mail`、`reset_event` | 金币 / 物品 / 好感度 / 宝石 / 邮件 / 重置事件 |
| `milestone_event_rewards.reward_type` | `item`、`unlock` | 物品奖励 / 解锁类奖励 |
| `bomb_explosion_event_destroyed_objects.target_type` | `object`、`crop`、`tree`、`fruit_tree`、`grass`、`monster` | 放置物 / 作物 / 树 / 果树 / 草 / 怪物 |
| `bomb_explosion_event_details.radius` | `3`、`5`、`7` | 樱桃炸弹 / 炸弹 / 大炸弹 |
| `skill_level_up_event_details.skill_id` | `0`、`1`、`2`、`3`、`4` | 耕种 / 钓鱼 / 采集 / 采矿 / 战斗 |
| `game_events.which_farm` | 游戏农场类型标识 | 默认空字符串；由 `Game1.GetFarmTypeKey()` 生成 |
| `game_events.weather` | `sunny`、`rainy`、`stormy`、`snowy`、`windy`、`green_rain` | 晴天、雨天、雷雨、雪天、大风、绿雨（无法获取时为 `NULL`） |
| `game_events.daily_luck` | REAL，通常 `-0.2` ~ `0.2` | 玩家当天运势原始数值，正数偏好运、负数偏霉运（无法获取时为 `NULL`） |
| 各类品质字段 `quality` | `0`、`1`、`2`、`4` | 普通、银、金、铱（无品质时为 0） |
| 各类布尔字段 | `0`、`1` | 否 / 是 |
