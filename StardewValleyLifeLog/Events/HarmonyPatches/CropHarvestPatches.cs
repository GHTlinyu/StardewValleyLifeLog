using HarmonyLib;
using StardewValley;
using StardewValley.Characters;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 农作物收获事件补丁。SMAPI 未提供农作物收获结果与收获物事件，因此通过 Harmony 在 <see cref="Crop.harvest"/> 执行前后对比收获物。
/// </summary>
[HarmonyPatch(typeof(Crop), nameof(Crop.harvest))]
internal static class CropHarvestPatches
{
    internal const string HarvestTypeCrop = "crop";
    internal const string HarvestTypeFruit = "fruit";
    internal const string HarvestTypeMushroom = "mushroom";
    internal const string HarvestTypeHay = "hay";
    internal const string HarvestTypeFiber = "fiber";

    /// <summary>本地玩家收获农作物后触发。</summary>
    public static event EventHandler<CropHarvestEventArgs>? CropHarvested;

    /// <summary>在农作物收获前记录目标瓦片、现有掉落与背包物品快照。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        int xTile,
        int yTile,
        JunimoHarvester? junimoHarvester,
        out CropHarvestState? __state
    )
    {
        __state = null;
        if (junimoHarvester != null)
        {
            return;
        }

        GameLocation? location = Game1.currentLocation;
        if (location is null)
        {
            return;
        }

        __state = new CropHarvestState(
            location,
            location.debris.Count,
            SnapshotInventory(),
            xTile,
            yTile
        );
    }

    /// <summary>在农作物收获后收集实际获得的物品并触发 <see cref="CropHarvested"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(CropHarvestState? __state)
    {
        if (__state is null)
        {
            return;
        }

        Dictionary<(string ItemId, int Quality), HarvestProduct> products = new();
        AddDebrisProducts(__state.Location, __state.DebrisCountBefore, products);
        AddInventoryGains(__state.InventoryBefore, products);
        foreach (CropHarvestEventArgs eventArgs in CreateEventArgs(
            products,
            HarvestTypeCrop,
            __state.TileX,
            __state.TileY
        ))
        {
            CropHarvested?.Invoke(null, eventArgs);
        }
    }

    /// <summary>收集本次新增掉落中的物品，并按物品与品质合并数量。</summary>
    internal static void AddDebrisProducts(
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

    /// <summary>根据收获前后的背包物品快照收集实际增加的物品。</summary>
    internal static void AddInventoryGains(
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
    internal static Dictionary<(string ItemId, int Quality), InventoryEntry> SnapshotInventory()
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
    internal static void AddProduct(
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

    /// <summary>把产物集合转换为一条或多条收获事件数据。</summary>
    internal static IEnumerable<CropHarvestEventArgs> CreateEventArgs(
        Dictionary<(string ItemId, int Quality), HarvestProduct> products,
        string harvestType,
        int tileX,
        int tileY
    )
    {
        foreach (HarvestProduct product in products.Values)
        {
            yield return new CropHarvestEventArgs(
                harvestType,
                product.ItemId,
                product.ItemName,
                product.Quantity,
                product.Quality,
                tileX,
                tileY
            );
        }
    }

    /// <summary>判断物品是否为蘑菇类物品。</summary>
    internal static bool IsMushroom(Item item)
    {
        return IsMushroomId(item.QualifiedItemId);
    }

    /// <summary>判断物品 ID 是否为蘑菇类物品。</summary>
    internal static bool IsMushroomId(string itemId)
    {
        if (string.IsNullOrEmpty(itemId))
        {
            return false;
        }

        if (ItemContextTagManager.HasBaseTag(itemId, "mushroom_item"))
        {
            return true;
        }

        return itemId
            is "(O)257"
                or "(O)281"
                or "(O)404"
                or "(O)420"
                or "(O)422"
                or "(O)851";
    }

    /// <summary>一次农作物收获操作中实际获得的产物。</summary>
    internal sealed class HarvestProduct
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
    internal sealed class InventoryEntry
    {
        public InventoryEntry(string itemName, int count)
        {
            ItemName = itemName;
            Count = count;
        }

        public string ItemName { get; }

        public int Count { get; }
    }

    /// <summary>一次农作物收获执行前的快照数据。</summary>
    private sealed class CropHarvestState
    {
        public CropHarvestState(
            GameLocation location,
            int debrisCountBefore,
            Dictionary<(string ItemId, int Quality), InventoryEntry> inventoryBefore,
            int tileX,
            int tileY
        )
        {
            Location = location;
            DebrisCountBefore = debrisCountBefore;
            InventoryBefore = inventoryBefore;
            TileX = tileX;
            TileY = tileY;
        }

        public GameLocation Location { get; }

        public int DebrisCountBefore { get; }

        public Dictionary<(string ItemId, int Quality), InventoryEntry> InventoryBefore { get; }

        public int TileX { get; }

        public int TileY { get; }
    }
}
