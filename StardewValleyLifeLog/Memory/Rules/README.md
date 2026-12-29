# Memory/Rules

记忆模块规则引擎层：把事件数据转换为不含本地化文本的每日 / 季节回忆报告。

## 文件

- `DailyMemoryActivityRules.cs`：每日活动分类规则与是否计入活跃次数的判断。
- `DailyMemoryMetrics.cs`：单日事件的计数统计（活动细节、时间轴描述共用）。
- `DailyMemoryTimelineBuilder.cs`：生活时间轴排序、分组与相邻 60 分钟聚合。
- `DailyMemoryGainExtractor.cs`：当日收获、出售金币、其他金币收入与购买支出统计。
- `DailyMemoryHighlightDetector.cs`：每日重要时刻识别与优先级截取。
- `DailyMemoryReportBuilder.cs`：每日记忆规则引擎入口，输出结构化的每日记忆报告。
- `SeasonMemoryMetrics.cs`：季节回忆的统计字段汇总（领域指标、金币、鱼获、NPC 关系等）。
- `SeasonMemoryDomainRules.cs`：季节生活领域活跃规则与活跃次数归类。
- `SeasonMemoryReportBuilder.cs`：季节回忆规则引擎入口，输出季节领域统计、NPC 关系回顾与重要时刻报告。
