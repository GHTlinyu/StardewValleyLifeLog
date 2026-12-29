# Memory

记忆模块：每日记忆与季节回忆的数据查询、规则引擎、文案渲染与页面，按职责分层组织。

## 目录

| 目录 | 职责 | 文档 |
| --- | --- | --- |
| `Repositories/` | 数据查询层：按存档只读查询 `life_log.db` 的事件与详情数据 | [Repositories/README.md](Repositories/README.md) |
| `Rules/` | 规则引擎层：活动 / 领域统计、亮点识别与结构化报告构建 | [Rules/README.md](Rules/README.md) |
| `Copy/` | 文案模板层：把结构化报告转换为当前语言界面文本 | [Copy/README.md](Copy/README.md) |
| `Pages/` | 页面层：每日记忆与季节回忆页签的绘制与交互 | [Pages/README.md](Pages/README.md) |
| `Models/` | 数据模型：每日 / 季节回忆报告、事件与公共条目模型 | [Models/README.md](Models/README.md) |
| `Utils/` | 公共工具与异常：日历日期解析、读取异常 | [Utils/README.md](Utils/README.md) |
