namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// NPC 送礼事件数据：保存 NPC、礼物信息、喜好反应与回应文本。
/// </summary>
internal sealed class NpcGiftEventArgs : EventArgs
{
    /// <summary>创建 NPC 送礼事件数据。</summary>
    /// <param name="npcId">NPC 内部名称。</param>
    /// <param name="npcName">NPC 显示名称。</param>
    /// <param name="itemId">礼物 QualifiedItemId。</param>
    /// <param name="itemName">礼物显示名称。</param>
    /// <param name="quality">礼物品质。</param>
    /// <param name="reaction">NPC 喜好反应：love、like、neutral、dislike、hate、special。</param>
    /// <param name="responseText">NPC 回应文本；不记录回应文本时为 <c>null</c>。</param>
    public NpcGiftEventArgs(
        string npcId,
        string npcName,
        string itemId,
        string itemName,
        int quality,
        string reaction,
        string? responseText
    )
    {
        NpcId = npcId;
        NpcName = npcName;
        ItemId = itemId;
        ItemName = itemName;
        Quality = quality;
        Reaction = reaction;
        ResponseText = responseText;
    }

    /// <summary>NPC 内部名称。</summary>
    public string NpcId { get; }

    /// <summary>NPC 显示名称。</summary>
    public string NpcName { get; }

    /// <summary>礼物 QualifiedItemId。</summary>
    public string ItemId { get; }

    /// <summary>礼物显示名称。</summary>
    public string ItemName { get; }

    /// <summary>礼物品质。</summary>
    public int Quality { get; }

    /// <summary>NPC 喜好反应：love、like、neutral、dislike、hate、special。</summary>
    public string Reaction { get; }

    /// <summary>NPC 回应文本；不记录回应文本时为 <c>null</c>。</summary>
    public string? ResponseText { get; }
}
