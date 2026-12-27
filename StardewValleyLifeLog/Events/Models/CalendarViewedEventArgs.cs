namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 看日历事件数据：保存打开日历的来源分类。
/// </summary>
internal sealed class CalendarViewedEventArgs : EventArgs
{
    /// <summary>创建看日历事件数据。</summary>
    /// <param name="category">打开日历的来源分类：billboard 或 furniture。</param>
    public CalendarViewedEventArgs(string category)
    {
        Category = category;
    }

    /// <summary>打开日历的来源分类：billboard（镇上公告栏日历）或 furniture（日历家具）。</summary>
    public string Category { get; }
}
