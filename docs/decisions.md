# 技术决策记录

> 记录会影响后续开发的技术取舍，供开发者和 AI 代理查阅。重大变化时追加新记录并注明取代关系，不删除旧记录。

## 记录格式

### D-XXX 标题

- 日期：YYYY-MM-DD
- 状态：提议 / 已采纳 / 已废弃（被 D-XXX 取代）
- 背景：
- 决策：
- 影响 / 后果：

## 已有基线（项目初始化时已存在，由用户搭建）

下列内容不是本次新增的决策，只是把现有项目配置记录下来，避免代理擅自更改。原因待用户补充。

| 编号 | 已确定的选择 | 依据 |
| --- | --- | --- |
| B-01 | 目标框架为 `net6.0`，使用 C# 与 SMAPI 4+ | `StardewValleyLifeLog/StardewValleyLifeLog.csproj`、`manifest.json` |
| B-02 | 使用 `Pathoschild.Stardew.ModBuildConfig` 4.4.0 管理构建、部署与打包 | `StardewValleyLifeLog.csproj` |
| B-03 | 使用 SQLite：`Microsoft.Data.Sqlite` 6.0.36 + `SQLitePCLRaw.bundle_e_sqlite3` 2.1.14（代码尚未使用） | `StardewValleyLifeLog.csproj` |
| B-04 | `manifest.json` 的名称/作者/UniqueID 当前只是占位，正式身份待用户确定 | `manifest.json` |

## 已采纳

### D-001 以 AGENTS.md 作为 AI 代理规则的唯一来源

- 日期：2026-12-18
- 状态：已采纳
- 背景：不同编码代理工具默认读取不同的说明文件，重复维护多份规则容易产生分歧。
- 决策：开发规则、命令与文档索引统一写在根目录 `AGENTS.md`；`CLAUDE.md`、`.github/copilot-instructions.md` 只做指向入口。
- 影响 / 后果：更新开发约定时只改 `AGENTS.md`，并保持各入口文件仅指向它。

### D-002 游戏事件通过异步队列写入数据库

- 日期：2026-12-18
- 状态：已采纳
- 背景：游戏事件在游戏主线程触发，直接在主线程执行 SQLite 写入可能造成卡顿。
- 决策：新增 `Events/Services/GameEventQueue<T>`，基于 `System.Threading.Channels` 的无界 `Channel<T>`（`SingleReader = true`、`SingleWriter = false`）。主线程调用非阻塞的 `Enqueue` 入队，后台消费者通过 `ReadAllAsync` 异步取出并写入数据库。
- 影响 / 后果：`System.Threading.Channels` 随 `net6.0` 框架提供，无需新增第三方依赖；无界队列不阻塞主线程，但消费者处理速度需跟上事件产生速度，否则内存会持续增长；关闭时调用 `Complete` 并读完剩余事件。其中“无界队列”的容量选择已被 [D-004](#d-004-事件队列改为有界队列写满后丢弃新事件直至队列取空) 取代。

### D-003 SQLite 数据文件放在 SMAPI Mod 数据目录

- 日期：2026-12-18
- 状态：已采纳
- 背景：需要确定 SQLite 数据库文件的存放位置，并保证该文件可以独立拷贝到其他地方使用。
- 决策：数据库路径固定为 `Path.Combine(helper.DataDirectory, "life_log.db")`，即 SMAPI 提供的 Mod 数据目录下的 `life_log.db`；`.gitignore` 忽略 `*.db`、`*.db-shm`、`*.db-wal`。
- 影响 / 后果：数据随 Mod 存放在游戏目录外的 SMAPI `Mods/StardewValleyLifeLog` 数据目录中，便于整体拷贝；数据库文件及其 SQLite 辅助文件不进入版本控制。

### D-004 事件队列改为有界队列，写满后丢弃新事件直至队列取空

- 日期：2026-12-18
- 状态：已采纳
- 背景：D-002 选择的无界队列虽然不阻塞主线程，但消费者处理速度跟不上事件产生速度时内存会持续增长，且数据库积压过大时旧事件的价值有限。
- 决策：`GameEventQueue<T>` 改为有界 `Channel<T>`，默认容量 10000（构造函数可指定）；主线程仍调用非阻塞的 `Enqueue` 入队。队列写满后进入“丢弃”状态，新事件直接丢弃（`Enqueue` 返回 `false`），直到队列被消费者取空后才恢复接收。
- 影响 / 后果：队列内存占用有上界，极端情况下会丢失事件但不会拖垮 Mod；恢复接收由下一次 `Enqueue` 检查队列是否已空来触发，消费者侧无需额外逻辑。取代 D-002 中“无界队列”的选择。

