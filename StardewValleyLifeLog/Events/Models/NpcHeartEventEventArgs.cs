namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// NPC 红心事件数据：保存游戏事件 ID 与参与 NPC 列表。
/// </summary>
internal sealed class NpcHeartEventEventArgs : EventArgs
{
    /// <summary>创建 NPC 红心事件数据。</summary>
    /// <param name="eventId">游戏事件 ID（Data/Events 事件键第一段）。</param>
    /// <param name="npcs">参与 NPC 列表，每个 NPC 对应一条详情。</param>
    public NpcHeartEventEventArgs(
        string eventId,
        IReadOnlyList<NpcHeartEventNpcEventArgs> npcs
    )
    {
        EventId = eventId;
        Npcs = npcs;
    }

    /// <summary>游戏事件 ID（Data/Events 事件键第一段）。</summary>
    public string EventId { get; }

    /// <summary>参与 NPC 列表，每个 NPC 对应一条详情。</summary>
    public IReadOnlyList<NpcHeartEventNpcEventArgs> Npcs { get; }
}
