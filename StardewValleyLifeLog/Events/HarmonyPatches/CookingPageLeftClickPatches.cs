using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Menus;
using StardewValleyLifeLog.Events.Models;
using StardewValleyLifeLog.Events.Utils;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 烹饪事件补丁（左键点击）。SMAPI 未提供烹饪事件，因此通过 Harmony 在 <see cref="CraftingPage.receiveLeftClick"/> 执行前后对比烹饪次数、手持物品与背包变化，检测本地玩家一次点击中实际烹饪成功的物品。
/// </summary>
[HarmonyPatch(typeof(CraftingPage), nameof(CraftingPage.receiveLeftClick))]
internal static class CookingPageLeftClickPatches
{
    internal const string CategoryKitchen = "kitchen";
    internal const string CategoryCookoutKit = "cookout_kit";

    /// <summary>单人游戏中本地玩家通过厨房或便携炊具成功烹饪后触发。</summary>
    public static event EventHandler<ItemCookedEventArgs>? ItemCooked;

    /// <summary>在左键点击处理前记录烹饪次数、手持物品与背包快照。</summary>
    [HarmonyPrefix]
    private static void Prefix(CraftingPage __instance, out CookingState? __state)
    {
        __state = CreateState(__instance);
    }

    /// <summary>在左键点击处理后收集本次点击实际烹饪的物品并触发 <see cref="ItemCooked"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(CraftingPage __instance, CookingState? __state)
    {
        foreach (ItemCookedEventArgs eventArgs in CollectCookedProducts(__instance, __state))
        {
            ItemCooked?.Invoke(null, eventArgs);
        }
    }

    /// <summary>记录本次点击前的烹饪页面状态；非烹饪页面或多人游戏返回 <c>null</c>。</summary>
    internal static CookingState? CreateState(CraftingPage page)
    {
        if (
            Context.IsMultiplayer
            || Game1.player is null
            || !page.cooking
        )
        {
            return null;
        }

        string category = page._materialContainers is not null
            ? CategoryKitchen
            : CategoryCookoutKit;
        string? heldItemId = null;
        string? heldItemName = null;
        int heldStack = 0;
        Item? heldItem = page.heldItem;
        if (heldItem is not null)
        {
            string qualifiedItemId = heldItem.QualifiedItemId;
            if (!string.IsNullOrEmpty(qualifiedItemId))
            {
                heldItemId = qualifiedItemId;
                heldItemName = string.IsNullOrEmpty(heldItem.DisplayName)
                    ? qualifiedItemId
                    : heldItem.DisplayName;
                heldStack = heldItem.Stack;
            }
        }

        Dictionary<string, int> cookedCountsBefore = new(StringComparer.Ordinal);
        foreach (string itemId in Game1.player.recipesCooked.Keys)
        {
            cookedCountsBefore[itemId] = Game1.player.recipesCooked[itemId];
        }

        return new CookingState(
            category,
            heldItemId,
            heldItemName,
            heldStack,
            cookedCountsBefore,
            ItemProductCollector.SnapshotInventory()
        );
    }

    /// <summary>根据点击前后的状态收集本次点击实际烹饪的物品，并按物品 ID 合并数量。</summary>
    internal static List<ItemCookedEventArgs> CollectCookedProducts(
        CraftingPage page,
        CookingState? state
    )
    {
        List<ItemCookedEventArgs> results = new();
        if (
            state is null
            || Context.IsMultiplayer
            || Game1.player is null
            || !page.cooking
        )
        {
            return results;
        }

        bool cookedAny = false;
        foreach (string itemId in Game1.player.recipesCooked.Keys)
        {
            int countAfter = Game1.player.recipesCooked[itemId];
            state.CookedCountsBefore.TryGetValue(itemId, out int countBefore);
            if (countAfter > countBefore)
            {
                cookedAny = true;
                break;
            }
        }

        if (!cookedAny)
        {
            return results;
        }

        Dictionary<string, CookingProduct> products = new(StringComparer.Ordinal);
        Item? heldItemAfter = page.heldItem;
        if (heldItemAfter is not null)
        {
            int quantity =
                state.HeldStackBefore > 0
                && string.Equals(
                    state.HeldItemId,
                    heldItemAfter.QualifiedItemId,
                    StringComparison.Ordinal
                )
                    ? heldItemAfter.Stack - state.HeldStackBefore
                    : heldItemAfter.Stack;
            if (quantity > 0)
            {
                AddProduct(
                    products,
                    heldItemAfter.QualifiedItemId,
                    heldItemAfter.DisplayName,
                    quantity
                );
            }
        }
        else
        {
            Dictionary<
                (string ItemId, int Quality),
                ItemProductCollector.HarvestProduct
            > gains = new();
            ItemProductCollector.AddInventoryGains(state.InventoryBefore, gains);
            foreach (ItemProductCollector.HarvestProduct gain in gains.Values)
            {
                AddProduct(products, gain.ItemId, gain.ItemName, gain.Quantity);
            }

            if (state.HeldItemId is not null && state.HeldStackBefore > 0)
            {
                SubtractProduct(products, state.HeldItemId, state.HeldStackBefore);
            }
        }

        foreach (CookingProduct product in products.Values)
        {
            if (product.Quantity <= 0)
            {
                continue;
            }

            results.Add(
                new ItemCookedEventArgs(
                    state.Category,
                    product.ItemId,
                    product.ItemName,
                    product.Quantity
                )
            );
        }

        return results;
    }

    /// <summary>按物品 ID 合并实际产出的物品数量。</summary>
    private static void AddProduct(
        Dictionary<string, CookingProduct> products,
        string? itemId,
        string? itemName,
        int quantity
    )
    {
        if (string.IsNullOrEmpty(itemId) || quantity <= 0)
        {
            return;
        }

        if (string.IsNullOrEmpty(itemName))
        {
            itemName = itemId;
        }

        if (products.TryGetValue(itemId, out CookingProduct? existing))
        {
            existing.Quantity += quantity;
        }
        else
        {
            products[itemId] = new CookingProduct(itemId, itemName, quantity);
        }
    }

    /// <summary>从烹饪产物中扣除点击前已手持并随后自动收入背包的物品数量。</summary>
    private static void SubtractProduct(
        Dictionary<string, CookingProduct> products,
        string itemId,
        int quantity
    )
    {
        if (!products.TryGetValue(itemId, out CookingProduct? existing))
        {
            return;
        }

        existing.Quantity -= quantity;
        if (existing.Quantity <= 0)
        {
            products.Remove(itemId);
        }
    }

    /// <summary>一次烹饪点击执行前的页面状态快照。</summary>
    internal sealed class CookingState
    {
        public CookingState(
            string category,
            string? heldItemId,
            string? heldItemName,
            int heldStackBefore,
            Dictionary<string, int> cookedCountsBefore,
            Dictionary<
                (string ItemId, int Quality),
                ItemProductCollector.InventoryEntry
            > inventoryBefore
        )
        {
            Category = category;
            HeldItemId = heldItemId;
            HeldItemName = heldItemName;
            HeldStackBefore = heldStackBefore;
            CookedCountsBefore = cookedCountsBefore;
            InventoryBefore = inventoryBefore;
        }

        public string Category { get; }

        public string? HeldItemId { get; }

        public string? HeldItemName { get; }

        public int HeldStackBefore { get; }

        public Dictionary<string, int> CookedCountsBefore { get; }

        public Dictionary<
            (string ItemId, int Quality),
            ItemProductCollector.InventoryEntry
        > InventoryBefore { get; }
    }

    /// <summary>一次点击中合并后的烹饪产物。</summary>
    private sealed class CookingProduct
    {
        public CookingProduct(string itemId, string itemName, int quantity)
        {
            ItemId = itemId;
            ItemName = itemName;
            Quantity = quantity;
        }

        public string ItemId { get; }

        public string ItemName { get; }

        public int Quantity { get; set; }
    }
}
