namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// NPC 红心事件单个 NPC 数据：保存 NPC 与事件要求的好感度点数、心级。
/// </summary>
internal sealed class NpcHeartEventNpcEventArgs : EventArgs
{
    /// <summary>创建 NPC 红心事件单个 NPC 数据。</summary>
    /// <param name="npcId">NPC 内部名称。</param>
    /// <param name="npcName">NPC 显示名称。</param>
    /// <param name="heartPoints">事件条件要求的好感度点数。</param>
    /// <param name="heartLevelEvent">几心事件，按 <paramref name="heartPoints"/> / 250 向下取整。</param>
    public NpcHeartEventNpcEventArgs(
        string npcId,
        string npcName,
        int heartPoints,
        int heartLevelEvent
    )
    {
        NpcId = npcId;
        NpcName = npcName;
        HeartPoints = heartPoints;
        HeartLevelEvent = heartLevelEvent;
    }

    /// <summary>NPC 内部名称。</summary>
    public string NpcId { get; }

    /// <summary>NPC 显示名称。</summary>
    public string NpcName { get; }

    /// <summary>事件条件要求的好感度点数。</summary>
    public int HeartPoints { get; }

    /// <summary>几心事件，按好感度点数 / 250 向下取整。</summary>
    public int HeartLevelEvent { get; }
}
