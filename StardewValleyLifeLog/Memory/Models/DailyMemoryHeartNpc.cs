namespace StardewValleyLifeLog.Memory.Models;

/// <summary>
/// NPC 红心事件详情中的单个 NPC 数据。
/// </summary>
internal sealed class DailyMemoryHeartNpc
{
    public string NpcId { get; init; } = string.Empty;

    public string NpcName { get; init; } = string.Empty;

    public int HeartPoints { get; init; }

    public int HeartLevelEvent { get; init; }
}
