namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 玩家晕倒/击倒事件数据：保存分类、层数、怪物来源、体力、生命值与损失物品。
/// </summary>
internal sealed class PlayerFaintedEventArgs : EventArgs
{
    /// <summary>创建玩家晕倒/击倒事件数据。</summary>
    /// <param name="category">事件分类：exhausted、late_night、knocked_out。</param>
    /// <param name="floorLevel">洞穴层数；非洞穴地点为 <c>null</c>。</param>
    /// <param name="monsterId">导致击倒的怪物内部名称；非怪物伤害时为 <c>null</c>。</param>
    /// <param name="monsterName">导致击倒的怪物显示名称；非怪物伤害时为 <c>null</c>。</param>
    /// <param name="stamina">晕倒/击倒时的实际体力值。</param>
    /// <param name="health">晕倒/击倒时的实际生命值。</param>
    /// <param name="lostItems">实际损失的物品与金币记录列表。</param>
    public PlayerFaintedEventArgs(
        string category,
        int? floorLevel,
        string? monsterId,
        string? monsterName,
        float stamina,
        int health,
        IReadOnlyList<PlayerFaintedLostItemEventArgs> lostItems
    )
    {
        Category = category;
        FloorLevel = floorLevel;
        MonsterId = monsterId;
        MonsterName = monsterName;
        Stamina = stamina;
        Health = health;
        LostItems = lostItems;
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

    /// <summary>实际损失的物品与金币记录列表。</summary>
    public IReadOnlyList<PlayerFaintedLostItemEventArgs> LostItems { get; }
}
