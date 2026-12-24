namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 任务事件数据：保存任务分类、状态、任务信息、关联 NPC 与完成奖励。
/// </summary>
internal sealed class QuestEventArgs : EventArgs
{
    /// <summary>创建任务事件数据。</summary>
    /// <param name="category">任务分类：main、daily、special_order。</param>
    /// <param name="status">任务状态：completed、failed。</param>
    /// <param name="questId">任务唯一 ID。</param>
    /// <param name="questName">任务名称。</param>
    /// <param name="questDescription">任务描述。</param>
    /// <param name="currentObjective">当前目标文本；多个目标用换行拼接。</param>
    /// <param name="npcId">发布者或目标 NPC 内部名；没有关联 NPC 时为 <c>null</c>。</param>
    /// <param name="npcName">发布者或目标 NPC 显示名称；没有关联 NPC 时为 <c>null</c>。</param>
    /// <param name="rewards">任务完成奖励列表；非完成状态为空列表。</param>
    public QuestEventArgs(
        string category,
        string status,
        string questId,
        string questName,
        string questDescription,
        string currentObjective,
        string? npcId,
        string? npcName,
        IReadOnlyList<QuestRewardEventArgs> rewards
    )
    {
        Category = category;
        Status = status;
        QuestId = questId;
        QuestName = questName;
        QuestDescription = questDescription;
        CurrentObjective = currentObjective;
        NpcId = npcId;
        NpcName = npcName;
        Rewards = rewards;
    }

    /// <summary>任务分类：main、daily、special_order。</summary>
    public string Category { get; }

    /// <summary>任务状态：completed、failed。</summary>
    public string Status { get; }

    /// <summary>任务唯一 ID。</summary>
    public string QuestId { get; }

    /// <summary>任务名称。</summary>
    public string QuestName { get; }

    /// <summary>任务描述。</summary>
    public string QuestDescription { get; }

    /// <summary>当前目标文本；多个目标用换行拼接。</summary>
    public string CurrentObjective { get; }

    /// <summary>发布者或目标 NPC 内部名；没有关联 NPC 时为 <c>null</c>。</summary>
    public string? NpcId { get; }

    /// <summary>发布者或目标 NPC 显示名称；没有关联 NPC 时为 <c>null</c>。</summary>
    public string? NpcName { get; }

    /// <summary>任务完成奖励列表；非完成状态为空列表。</summary>
    public IReadOnlyList<QuestRewardEventArgs> Rewards { get; }
}
