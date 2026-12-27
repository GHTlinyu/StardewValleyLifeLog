namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 通电话事件数据：保存通话方向、电话对象与通话事项。
/// </summary>
internal sealed class PhoneCallEventArgs : EventArgs
{
    /// <summary>创建通电话事件数据。</summary>
    /// <param name="category">通话方向：outgoing 或 incoming。</param>
    /// <param name="npcId">电话对象 NPC 内部名；无法识别时为 <c>null</c>。</param>
    /// <param name="npcName">电话对象 NPC 显示名；无法识别时为 <c>null</c>。</param>
    /// <param name="actionId">通话事项原始标识。</param>
    /// <param name="actionName">通话事项显示名称。</param>
    public PhoneCallEventArgs(
        string category,
        string? npcId,
        string? npcName,
        string actionId,
        string actionName
    )
    {
        Category = category;
        NpcId = npcId;
        NpcName = npcName;
        ActionId = actionId;
        ActionName = actionName;
    }

    /// <summary>通话方向：outgoing（外拨）或 incoming（来电）。</summary>
    public string Category { get; }

    /// <summary>电话对象 NPC 内部名；无法识别时为 <c>null</c>。</summary>
    public string? NpcId { get; }

    /// <summary>电话对象 NPC 显示名；无法识别时为 <c>null</c>。</summary>
    public string? NpcName { get; }

    /// <summary>通话事项原始标识。</summary>
    public string ActionId { get; }

    /// <summary>通话事项显示名称。</summary>
    public string ActionName { get; }
}
