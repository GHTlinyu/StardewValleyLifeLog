namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// NPC 对话事件数据：保存无法映射到 <see cref="GameEvent"/> 字段的对话对象与对话内容。
/// </summary>
internal sealed class NpcDialogueEventArgs : EventArgs
{
    /// <summary>创建 NPC 对话事件数据。</summary>
    /// <param name="npcName">对话对象的内部名称。</param>
    /// <param name="npcDisplayName">对话对象的显示名称。</param>
    /// <param name="dialogueText">对话内容。</param>
    public NpcDialogueEventArgs(string npcName, string npcDisplayName, string dialogueText)
    {
        NpcName = npcName;
        NpcDisplayName = npcDisplayName;
        DialogueText = dialogueText;
    }

    /// <summary>对话对象的内部名称（如 Abigail）。</summary>
    public string NpcName { get; }

    /// <summary>对话对象的显示名称（本地化名称）。</summary>
    public string NpcDisplayName { get; }

    /// <summary>对话内容。</summary>
    public string DialogueText { get; }
}
