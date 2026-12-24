using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 击倒损失结算补丁。SMAPI 未提供击倒后金币与物品损失结算事件，因此通过 Harmony 在 <see cref="Event.DefaultCommands.ShowItemsLost"/> 执行后读取已结算的丢失物品与当前金币。
/// </summary>
[HarmonyPatch(typeof(Event.DefaultCommands), nameof(Event.DefaultCommands.ShowItemsLost))]
internal static class DeathLossSettledPatches
{
    /// <summary>单人游戏中击倒损失结算后触发。</summary>
    public static event EventHandler<DeathLossSettledEventArgs>? DeathLossSettled;

    /// <summary>在显示丢失物品时收集实际丢失物品与当前金币并触发 <see cref="DeathLossSettled"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix()
    {
        if (Context.IsMultiplayer || Game1.player is null)
        {
            return;
        }

        Dictionary<(string ItemId, int Quality), LostItemProduct> products = new();
        for (int index = 0; index < Game1.player.itemsLostLastDeath.Count; index++)
        {
            Item? item = Game1.player.itemsLostLastDeath[index];
            if (item is null)
            {
                continue;
            }

            string itemId = item.QualifiedItemId;
            if (string.IsNullOrEmpty(itemId) || item.Stack <= 0)
            {
                continue;
            }

            string itemName = item.DisplayName;
            if (string.IsNullOrEmpty(itemName))
            {
                itemName = itemId;
            }

            (string ItemId, int Quality) key = (itemId, item.Quality);
            if (products.TryGetValue(key, out LostItemProduct? existing))
            {
                existing.Quantity += item.Stack;
            }
            else
            {
                products[key] = new LostItemProduct(
                    itemId,
                    itemName,
                    item.Stack,
                    item.Quality
                );
            }
        }

        List<PlayerFaintedLostItemEventArgs> lostItems = new();
        foreach (LostItemProduct product in products.Values)
        {
            lostItems.Add(
                new PlayerFaintedLostItemEventArgs(
                    product.ItemId,
                    product.ItemName,
                    product.Quantity,
                    product.Quality
                )
            );
        }

        DeathLossSettled?.Invoke(
            null,
            new DeathLossSettledEventArgs(lostItems, Game1.player.Money)
        );
    }

    /// <summary>结算时合并后的丢失物品。</summary>
    private sealed class LostItemProduct
    {
        public LostItemProduct(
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

        public string ItemId { get; }

        public string ItemName { get; }

        public int Quantity { get; set; }

        public int Quality { get; }
    }
}
