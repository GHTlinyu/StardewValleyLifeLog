using StardewValley;

namespace StardewValleyLifeLog.Events.Utils;

/// <summary>
/// 物品产物收集工具：提供背包快照、背包增量、地面掉落与产物合并方法。
/// </summary>
internal static class ItemProductCollector
{
    /// <summary>收集本次新增掉落中的物品，并按物品与品质合并数量。</summary>
    public static void AddDebrisProducts(
        GameLocation location,
        int debrisCountBefore,
        Dictionary<(string ItemId, int Quality), HarvestProduct> products
    )
    {
        foreach (Debris debris in location.debris.Skip(debrisCountBefore))
        {
            Item? item = debris.item;
            string rawItemId = item?.QualifiedItemId ?? debris.itemId.Value;
            if (string.IsNullOrEmpty(rawItemId))
            {
                continue;
            }

            int quality = item?.Quality ?? debris.itemQuality;
            Item resolvedItem = item ?? ItemRegistry.Create(rawItemId, 1, quality);
            string itemId = resolvedItem.QualifiedItemId;
            if (string.IsNullOrEmpty(itemId))
            {
                continue;
            }

            int quantity = item?.Stack ?? 1;
            string itemName = item?.DisplayName ?? resolvedItem.DisplayName;
            if (string.IsNullOrEmpty(itemName))
            {
                itemName = itemId;
            }

            AddProduct(products, itemId, itemName, quantity, quality);
        }
    }

    /// <summary>根据交互前后的背包物品快照收集实际增加的物品。</summary>
    public static void AddInventoryGains(
        Dictionary<(string ItemId, int Quality), InventoryEntry> inventoryBefore,
        Dictionary<(string ItemId, int Quality), HarvestProduct> products
    )
    {
        Dictionary<(string ItemId, int Quality), InventoryEntry> inventoryAfter =
            SnapshotInventory();
        foreach (
            KeyValuePair<
                (string ItemId, int Quality),
                InventoryEntry
            > pair in inventoryAfter
        )
        {
            int countBefore = inventoryBefore.TryGetValue(pair.Key, out InventoryEntry? entry)
                ? entry.Count
                : 0;
            int gained = pair.Value.Count - countBefore;
            if (gained > 0)
            {
                AddProduct(
                    products,
                    pair.Key.ItemId,
                    pair.Value.ItemName,
                    gained,
                    pair.Key.Quality
                );
            }
        }
    }

    /// <summary>记录当前背包中每个物品与品质组合的数量。</summary>
    public static Dictionary<(string ItemId, int Quality), InventoryEntry> SnapshotInventory()
    {
        Dictionary<(string ItemId, int Quality), InventoryEntry> snapshot = new();
        for (int index = 0; index < Game1.player.Items.Count; index++)
        {
            Item? item = Game1.player.Items[index];
            if (item is null || item.Stack <= 0)
            {
                continue;
            }

            string itemId = item.QualifiedItemId;
            if (string.IsNullOrEmpty(itemId))
            {
                continue;
            }

            string itemName = string.IsNullOrEmpty(item.DisplayName)
                ? itemId
                : item.DisplayName;
            (string ItemId, int Quality) key = (itemId, item.Quality);
            if (snapshot.TryGetValue(key, out InventoryEntry? entry))
            {
                snapshot[key] = new InventoryEntry(
                    entry.ItemName,
                    entry.Count + item.Stack
                );
            }
            else
            {
                snapshot[key] = new InventoryEntry(itemName, item.Stack);
            }
        }

        return snapshot;
    }

    /// <summary>把同一物品与品质的产物合并数量，不同物品或品质分别保存。</summary>
    public static void AddProduct(
        Dictionary<(string ItemId, int Quality), HarvestProduct> products,
        string itemId,
        string itemName,
        int quantity,
        int quality
    )
    {
        if (quantity <= 0 || string.IsNullOrEmpty(itemId))
        {
            return;
        }

        if (string.IsNullOrEmpty(itemName))
        {
            itemName = itemId;
        }

        (string ItemId, int Quality) key = (itemId, quality);
        if (products.TryGetValue(key, out HarvestProduct? existing))
        {
            existing.Quantity += quantity;
        }
        else
        {
            products[key] = new HarvestProduct(itemId, itemName, quantity, quality);
        }
    }

    /// <summary>一次操作中实际获得的产物。</summary>
    public sealed class HarvestProduct
    {
        public HarvestProduct(string itemId, string itemName, int quantity, int quality)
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

    /// <summary>背包中某物品与品质组合的快照信息。</summary>
    public sealed class InventoryEntry
    {
        public InventoryEntry(string itemName, int count)
        {
            ItemName = itemName;
            Count = count;
        }

        public string ItemName { get; }

        public int Count { get; }
    }
}
