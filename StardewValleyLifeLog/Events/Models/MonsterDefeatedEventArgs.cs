namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 怪物击败事件数据：保存地点分类、怪物信息、洞穴层数、武器信息与实际掉落。
/// </summary>
internal sealed class MonsterDefeatedEventArgs : EventArgs
{
    /// <summary>创建怪物击败事件数据。</summary>
    /// <param name="category">地点分类：cave（洞穴）、dungeon（地牢）、other（其他）。</param>
    /// <param name="monsterId">怪物内部名称。</param>
    /// <param name="monsterName">怪物显示名称。</param>
    /// <param name="floorLevel">洞穴层数；非洞穴地点为 <c>null</c>。</param>
    /// <param name="weapon">武器显示名称；未使用近战武器或弹弓时为 <c>null</c>。</param>
    /// <param name="weaponId">武器 QualifiedItemId；未使用近战武器或弹弓时为 <c>null</c>。</param>
    /// <param name="weaponLevel">武器内部物品等级；无等级时为 0。</param>
    /// <param name="drops">本次击败怪物实际生成的掉落列表。</param>
    public MonsterDefeatedEventArgs(
        string category,
        string monsterId,
        string monsterName,
        int? floorLevel,
        string? weapon,
        string? weaponId,
        int weaponLevel,
        IReadOnlyList<MonsterDefeatedDropEventArgs> drops
    )
    {
        Category = category;
        MonsterId = monsterId;
        MonsterName = monsterName;
        FloorLevel = floorLevel;
        Weapon = weapon;
        WeaponId = weaponId;
        WeaponLevel = weaponLevel;
        Drops = drops;
    }

    /// <summary>地点分类：cave（洞穴）、dungeon（地牢）、other（其他）。</summary>
    public string Category { get; }

    /// <summary>怪物内部名称。</summary>
    public string MonsterId { get; }

    /// <summary>怪物显示名称。</summary>
    public string MonsterName { get; }

    /// <summary>洞穴层数；非洞穴地点为 <c>null</c>。</summary>
    public int? FloorLevel { get; }

    /// <summary>武器显示名称；未使用近战武器或弹弓时为 <c>null</c>。</summary>
    public string? Weapon { get; }

    /// <summary>武器 QualifiedItemId；未使用近战武器或弹弓时为 <c>null</c>。</summary>
    public string? WeaponId { get; }

    /// <summary>武器内部物品等级；无等级时为 0。</summary>
    public int WeaponLevel { get; }

    /// <summary>本次击败怪物实际生成的掉落列表。</summary>
    public IReadOnlyList<MonsterDefeatedDropEventArgs> Drops { get; }
}
