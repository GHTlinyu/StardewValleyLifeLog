namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 击倒损失结算数据：保存游戏结算后的丢失物品列表与当前金币数量。
/// </summary>
internal sealed class DeathLossSettledEventArgs : EventArgs
{
    /// <summary>创建击倒损失结算数据。</summary>
    /// <param name="lostItems">游戏结算后丢失的物品列表。</param>
    /// <param name="currentMoney">损失结算后的当前金币数量。</param>
    public DeathLossSettledEventArgs(
        IReadOnlyList<PlayerFaintedLostItemEventArgs> lostItems,
        int currentMoney
    )
    {
        LostItems = lostItems;
        CurrentMoney = currentMoney;
    }

    /// <summary>游戏结算后丢失的物品列表。</summary>
    public IReadOnlyList<PlayerFaintedLostItemEventArgs> LostItems { get; }

    /// <summary>损失结算后的当前金币数量。</summary>
    public int CurrentMoney { get; }
}
