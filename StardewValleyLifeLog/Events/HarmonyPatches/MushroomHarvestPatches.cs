using HarmonyLib;
using Microsoft.Xna.Framework;
using StardewValley;
using StardewValleyLifeLog.Events.Models;
using StardewValleyLifeLog.Events.Utils;
using SObject = StardewValley.Object;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 蘑菇收获事件补丁。SMAPI 未提供蘑菇类机器产出收集事件，因此通过 Harmony 在 <see cref="SObject.checkForAction"/> 执行前后对比背包变化，获取蘑菇原木、农场洞穴蘑菇箱与蘑菇树 Tapper 的蘑菇收获结果。
/// </summary>
[HarmonyPatch(typeof(SObject), nameof(SObject.checkForAction))]
internal static class MushroomHarvestPatches
{
    private const string CategoryMushroom = "mushroom";

    /// <summary>本地玩家收获蘑菇类机器产出后触发。</summary>
    public static event EventHandler<CropHarvestEventArgs>? CropHarvested;

    /// <summary>在机器收集前记录待收获物品与背包快照。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        SObject __instance,
        Farmer who,
        bool justCheckingForActivity,
        out MushroomHarvestState? __state
    )
    {
        __state = null;
        if (
            justCheckingForActivity
            || !ReferenceEquals(who, Game1.player)
            || !__instance.readyForHarvest.Value
        )
        {
            return;
        }

        SObject? heldObject = __instance.heldObject.Value;
        if (heldObject is null || !IsMushroom(heldObject))
        {
            return;
        }

        Vector2 tile = __instance.TileLocation;
        __state = new MushroomHarvestState(
            ItemProductCollector.SnapshotInventory(),
            (int)tile.X,
            (int)tile.Y
        );
    }

    /// <summary>在机器蘑菇收集成功后根据实际获得的物品触发 <see cref="CropHarvested"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(bool __result, MushroomHarvestState? __state)
    {
        if (__state is null || !__result)
        {
            return;
        }

        Dictionary<(string ItemId, int Quality), ItemProductCollector.HarvestProduct> products =
            new();
        ItemProductCollector.AddInventoryGains(__state.InventoryBefore, products);
        if (products.Count == 0)
        {
            return;
        }

        List<CropHarvestEventArgs> eventArgsList = new();
        foreach (
            KeyValuePair<
                (string ItemId, int Quality),
                ItemProductCollector.HarvestProduct
            > pair in products
        )
        {
            if (!IsMushroomId(pair.Key.ItemId))
            {
                continue;
            }

            eventArgsList.Add(
                new CropHarvestEventArgs(
                    CategoryMushroom,
                    pair.Value.ItemId,
                    pair.Value.ItemName,
                    pair.Value.Quantity,
                    pair.Value.Quality,
                    __state.TileX,
                    __state.TileY
                )
            );
        }

        foreach (CropHarvestEventArgs eventArgs in eventArgsList)
        {
            CropHarvested?.Invoke(null, eventArgs);
        }
    }

    /// <summary>判断物品是否为蘑菇类物品。</summary>
    private static bool IsMushroom(Item item)
    {
        return IsMushroomId(item.QualifiedItemId);
    }

    /// <summary>判断物品 ID 是否为蘑菇类物品。</summary>
    private static bool IsMushroomId(string itemId)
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

    /// <summary>一次机器蘑菇收集执行前的快照数据。</summary>
    private sealed class MushroomHarvestState
    {
        public MushroomHarvestState(
            Dictionary<
                (string ItemId, int Quality),
                ItemProductCollector.InventoryEntry
            > inventoryBefore,
            int tileX,
            int tileY
        )
        {
            InventoryBefore = inventoryBefore;
            TileX = tileX;
            TileY = tileY;
        }

        public Dictionary<
            (string ItemId, int Quality),
            ItemProductCollector.InventoryEntry
        > InventoryBefore { get; }

        public int TileX { get; }

        public int TileY { get; }
    }
}
