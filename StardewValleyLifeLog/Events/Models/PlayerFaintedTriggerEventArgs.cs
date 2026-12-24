namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 玩家晕倒/击倒触发时的快照数据：供监听器延迟到损失结算后写入最终事件。
/// </summary>
internal sealed class PlayerFaintedTriggerEventArgs : EventArgs
{
    internal const string CategoryExhausted = "exhausted";
    internal const string CategoryLateNight = "late_night";
    internal const string CategoryKnockedOut = "knocked_out";

    /// <summary>创建玩家晕倒/击倒触发快照。</summary>
    /// <param name="category">事件分类：exhausted、late_night、knocked_out。</param>
    /// <param name="floorLevel">洞穴层数；非洞穴地点为 <c>null</c>。</param>
    /// <param name="monsterId">导致击倒的怪物内部名称；非怪物伤害时为 <c>null</c>。</param>
    /// <param name="monsterName">导致击倒的怪物显示名称；非怪物伤害时为 <c>null</c>。</param>
    /// <param name="stamina">晕倒/击倒时的实际体力值。</param>
    /// <param name="health">晕倒/击倒时的实际生命值。</param>
    /// <param name="isRevived">是否被复活效果救回、未进入击倒结算。</param>
    public PlayerFaintedTriggerEventArgs(
        string category,
        int? floorLevel,
        string? monsterId,
        string? monsterName,
        float stamina,
        int health,
        bool isRevived
    )
    {
        Category = category;
        FloorLevel = floorLevel;
        MonsterId = monsterId;
        MonsterName = monsterName;
        Stamina = stamina;
        Health = health;
        IsRevived = isRevived;
    }

    /// <summary>事件分类：exhausted、late_night、knocked_out。</summary>
    public string Category { get; }

    /// <summary>洞穴层数；非洞穴地点为 <c>null</c>。</summary>
    public int? FloorLevel { get; }

    /// <summary>导致击倒的怪物内部名称；非怪物伤害时为 <c>null</c>。</summary>
    public string? MonsterId { get; }

    /// <summary>导致击倒的怪物显示名称；非怪物伤害时为 <c>null</c>。</summary>
    public string? MonsterName { get; }

    /// <summary>晕倒/击倒时的实际体力值。</summary>
    public float Stamina { get; }

    /// <summary>晕倒/击倒时的实际生命值。</summary>
    public int Health { get; }

    /// <summary>是否被复活效果救回、未进入击倒结算。</summary>
    public bool IsRevived { get; }
}
