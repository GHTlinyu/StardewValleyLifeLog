using System.Collections.Generic;

namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 锄头挖掘事件数据：保存行为分类、锄头等级、消耗体力、是否蓄力与挖掘物品掉落。
/// </summary>
internal sealed class HoeDiggingEventArgs : EventArgs
{
    /// <summary>创建锄头挖掘事件数据。</summary>
    /// <param name="category">行为分类（tillage、artifact_spot、wild_digging、empty_dig）。</param>
    /// <param name="hoeLevel">锄头升级等级（0~4）。</param>
    /// <param name="staminaCost">本次挖掘实际扣除的体力值。</param>
    /// <param name="isCharged">是否蓄力。</param>
    /// <param name="drops">本次挖掘的物品掉落列表。</param>
    public HoeDiggingEventArgs(
        string category,
        int hoeLevel,
        double staminaCost,
        bool isCharged,
        IReadOnlyList<HoeDiggingDropEventArgs> drops
    )
    {
        Category = category;
        HoeLevel = hoeLevel;
        StaminaCost = staminaCost;
        IsCharged = isCharged;
        Drops = drops;
    }

    /// <summary>行为分类（tillage、artifact_spot、wild_digging、empty_dig）。</summary>
    public string Category { get; }

    /// <summary>锄头升级等级（0~4）。</summary>
    public int HoeLevel { get; }

    /// <summary>本次挖掘实际扣除的体力值。</summary>
    public double StaminaCost { get; }

    /// <summary>是否蓄力。</summary>
    public bool IsCharged { get; }

    /// <summary>本次挖掘的物品掉落列表。</summary>
    public IReadOnlyList<HoeDiggingDropEventArgs> Drops { get; }
}
