using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Menus;
using StardewValleyLifeLog.Events.Models;
using StardewValleyLifeLog.Events.Utils;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 手工制作事件补丁（左键点击）。SMAPI 未提供手工制作事件，因此通过 Harmony 在 <see cref="CraftingPage.receiveLeftClick"/> 执行前后对比制作次数、手持物品与背包变化，检测本地玩家一次点击中实际制作成功的物品。
/// </summary>
[HarmonyPatch(typeof(CraftingPage), nameof(CraftingPage.receiveLeftClick))]
internal static class CraftingPageLeftClickPatches
{
    internal const string CategoryBackpack = "backpack";
    internal const string CategoryWorkbench = "workbench";

    /// <summary>单人游戏中本地玩家通过背包或工作台成功制作物品后触发。</summary>
    public static event EventHandler<ItemCraftedEventArgs>? ItemCrafted;

    /// <summary>在左键点击处理前记录制作次数、手持物品与背包快照。</summary>
    [HarmonyPrefix]
    private static void Prefix(CraftingPage __instance, out CraftingState? __state)
    {
        __state = CreateState(__instance);
    }

    /// <summary>在左键点击处理后收集本次点击实际制作的物品并触发 <see cref="ItemCrafted"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(CraftingPage __instance, CraftingState? __state)
    {
        foreach (ItemCraftedEventArgs eventArgs in CollectCraftedProducts(__instance, __state))
        {
            ItemCrafted?.Invoke(null, eventArgs);
        }
    }

    /// <summary>记录本次点击前的制作页面状态；非目标制作页面或多人游戏返回 <c>null</c>。</summary>
    internal static CraftingState? CreateState(CraftingPage page)
    {
        if (
            Context.IsMultiplayer
            || Game1.player is null
            || page.cooking
        )
        {
            return null;
        }

        bool isWorkbench = Traverse
            .Create(page)
            .Field("_standaloneMenu")
            .GetValue<bool>();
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

        Dictionary<string, int> recipeCountsBefore = new(StringComparer.Ordinal);
        foreach (string recipeName in Game1.player.craftingRecipes.Keys)
        {
            recipeCountsBefore[recipeName] = Game1.player.craftingRecipes[recipeName];
        }

        return new CraftingState(
            isWorkbench,
            heldItemId,
            heldItemName,
            heldStack,
            recipeCountsBefore,
            ItemProductCollector.SnapshotInventory()
        );
    }

    /// <summary>根据点击前后的状态收集本次点击实际制作的物品，并按物品 ID 合并数量。</summary>
    internal static List<ItemCraftedEventArgs> CollectCraftedProducts(
        CraftingPage page,
        CraftingState? state
    )
    {
        List<ItemCraftedEventArgs> results = new();
        if (
            state is null
            || Context.IsMultiplayer
            || Game1.player is null
            || page.cooking
        )
        {
            return results;
        }

        int totalProduced = 0;
        foreach (string recipeName in Game1.player.craftingRecipes.Keys)
        {
            int countAfter = Game1.player.craftingRecipes[recipeName];
            state.RecipeCountsBefore.TryGetValue(recipeName, out int countBefore);
            int produced = countAfter - countBefore;
            if (produced > 0)
            {
                totalProduced += produced;
            }
        }

        if (totalProduced <= 0)
        {
            return results;
        }

        string category = state.IsWorkbench ? CategoryWorkbench : CategoryBackpack;
        Dictionary<string, CraftingProduct> products = new(StringComparer.Ordinal);
        Item? heldItemAfter = page.heldItem;
        if (heldItemAfter is not null)
        {
            AddProduct(
                products,
                heldItemAfter.QualifiedItemId,
                heldItemAfter.DisplayName,
                totalProduced
            );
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

        foreach (CraftingProduct product in products.Values)
        {
            if (product.Quantity <= 0)
            {
                continue;
            }

            results.Add(
                new ItemCraftedEventArgs(
                    category,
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
        Dictionary<string, CraftingProduct> products,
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

        if (products.TryGetValue(itemId, out CraftingProduct? existing))
        {
            existing.Quantity += quantity;
        }
        else
        {
            products[itemId] = new CraftingProduct(itemId, itemName, quantity);
        }
    }

    /// <summary>从制作产物中扣除点击前已手持并随后自动收入背包的物品数量。</summary>
    private static void SubtractProduct(
        Dictionary<string, CraftingProduct> products,
        string itemId,
        int quantity
    )
    {
        if (!products.TryGetValue(itemId, out CraftingProduct? existing))
        {
            return;
        }

        existing.Quantity -= quantity;
        if (existing.Quantity <= 0)
        {
            products.Remove(itemId);
        }
    }

    /// <summary>一次制作点击执行前的页面状态快照。</summary>
    internal sealed class CraftingState
    {
        public CraftingState(
            bool isWorkbench,
            string? heldItemId,
            string? heldItemName,
            int heldStackBefore,
            Dictionary<string, int> recipeCountsBefore,
            Dictionary<
                (string ItemId, int Quality),
                ItemProductCollector.InventoryEntry
            > inventoryBefore
        )
        {
            IsWorkbench = isWorkbench;
            HeldItemId = heldItemId;
            HeldItemName = heldItemName;
            HeldStackBefore = heldStackBefore;
            RecipeCountsBefore = recipeCountsBefore;
            InventoryBefore = inventoryBefore;
        }

        public bool IsWorkbench { get; }

        public string? HeldItemId { get; }

        public string? HeldItemName { get; }

        public int HeldStackBefore { get; }

        public Dictionary<string, int> RecipeCountsBefore { get; }

        public Dictionary<
            (string ItemId, int Quality),
            ItemProductCollector.InventoryEntry
        > InventoryBefore { get; }
    }

    /// <summary>一次点击中合并后的制作产物。</summary>
    private sealed class CraftingProduct
    {
        public CraftingProduct(string itemId, string itemName, int quantity)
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
