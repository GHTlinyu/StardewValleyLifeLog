namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 玩家金币变化数据：保存变化前后的金币数量。
/// </summary>
internal sealed class PlayerMoneyChangedEventArgs : EventArgs
{
    /// <summary>创建玩家金币变化数据。</summary>
    /// <param name="oldMoney">变化前金币数量。</param>
    /// <param name="newMoney">变化后金币数量。</param>
    public PlayerMoneyChangedEventArgs(int oldMoney, int newMoney)
    {
        OldMoney = oldMoney;
        NewMoney = newMoney;
    }

    /// <summary>变化前金币数量。</summary>
    public int OldMoney { get; }

    /// <summary>变化后金币数量。</summary>
    public int NewMoney { get; }
}
