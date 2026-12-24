namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 玩家晕倒/击倒损失物品数据：保存丢失物品或金币损失。
/// </summary>
internal sealed class PlayerFaintedLostItemEventArgs : EventArgs
{
    /// <summary>创建玩家晕倒/击倒损失物品数据。</summary>
    /// <param name="itemId">丢失物品的 QualifiedItemId；金币损失为 <c>(O)GoldCoin</c>。</param>
    /// <param name="itemName">物品显示名称；金币损失为 <c>金币</c>。</param>
    /// <param name="quantity">丢失数量；金币损失为损失金币金额。</param>
    /// <param name="quality">游戏原始品质整数；金币损失为 0。</param>
    public PlayerFaintedLostItemEventArgs(
        string itemId,
        string itemName,
        int quantity,
        int quality
    )
    {
        ItemId = itemId;
        ItemName = itemName;
        Quantity = quantity;
        Quality = quality;
    }

    /// <summary>丢失物品的 QualifiedItemId；金币损失为 <c>(O)GoldCoin</c>。</summary>
    public string ItemId { get; }

    /// <summary>物品显示名称；金币损失为 <c>金币</c>。</summary>
    public string ItemName { get; }

    /// <summary>丢失数量；金币损失为损失金币金额。</summary>
    public int Quantity { get; }

    /// <summary>游戏原始品质整数；金币损失为 0。</summary>
    public int Quality { get; }
}
