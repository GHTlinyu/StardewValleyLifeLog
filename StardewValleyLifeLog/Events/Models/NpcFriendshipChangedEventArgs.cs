namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// NPC 好感度变化事件数据：保存 NPC、变化前后好感度、实际变化值与变化来源。
/// </summary>
internal sealed class NpcFriendshipChangedEventArgs : EventArgs
{
    /// <summary>创建 NPC 好感度变化事件数据。</summary>
    /// <param name="npcId">NPC 内部名称。</param>
    /// <param name="npcName">NPC 显示名称。</param>
    /// <param name="friendshipBefore">变化前好感度点数。</param>
    /// <param name="friendshipAfter">变化后好感度点数。</param>
    /// <param name="changeReason">变化来源，如 talk、gift、quest 等。</param>
    public NpcFriendshipChangedEventArgs(
        string npcId,
        string npcName,
        int friendshipBefore,
        int friendshipAfter,
        string changeReason
    )
    {
        NpcId = npcId;
        NpcName = npcName;
        FriendshipBefore = friendshipBefore;
        FriendshipAfter = friendshipAfter;
        FriendshipChange = friendshipAfter - friendshipBefore;
        ChangeReason = changeReason;
    }

    /// <summary>NPC 内部名称。</summary>
    public string NpcId { get; }

    /// <summary>NPC 显示名称。</summary>
    public string NpcName { get; }

    /// <summary>变化前好感度点数。</summary>
    public int FriendshipBefore { get; }

    /// <summary>变化后好感度点数。</summary>
    public int FriendshipAfter { get; }

    /// <summary>实际好感度变化值（变化后减变化前，可为负）。</summary>
    public int FriendshipChange { get; }

    /// <summary>变化来源（英文原因标识）。</summary>
    public string ChangeReason { get; }
}
