namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 挖矿事件数据：保存节点分类、节点 ID、节点中文名称、镐子等级与本次击碎获得的全部掉落。
/// </summary>
internal sealed class OreMinedEventArgs : EventArgs
{
    /// <summary>创建挖矿事件数据。</summary>
    /// <param name="category">节点分类：stone、ore、coal、gem、geode、mystic、boulder。</param>
    /// <param name="stoneId">矿石节点的游戏原始 ID。</param>
    /// <param name="stoneType">矿石节点中文名称。</param>
    /// <param name="pickaxeLevel">击碎节点时使用的镐子升级等级（0~4）。</param>
    /// <param name="drops">本次击碎实际获得的物品掉落列表。</param>
    public OreMinedEventArgs(
        string category,
        string stoneId,
        string stoneType,
        int pickaxeLevel,
        IReadOnlyList<OreMinedDropEventArgs> drops
    )
    {
        Category = category;
        StoneId = stoneId;
        StoneType = stoneType;
        PickaxeLevel = pickaxeLevel;
        Drops = drops;
    }

    /// <summary>节点分类：stone、ore、coal、gem、geode、mystic、boulder。</summary>
    public string Category { get; }

    /// <summary>矿石节点的游戏原始 ID。</summary>
    public string StoneId { get; }

    /// <summary>矿石节点中文名称。</summary>
    public string StoneType { get; }

    /// <summary>击碎节点时使用的镐子升级等级（0~4）。</summary>
    public int PickaxeLevel { get; }

    /// <summary>本次击碎实际获得的物品掉落列表。</summary>
    public IReadOnlyList<OreMinedDropEventArgs> Drops { get; }
}
