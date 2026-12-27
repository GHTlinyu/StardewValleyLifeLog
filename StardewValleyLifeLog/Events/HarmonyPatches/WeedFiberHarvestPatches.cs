using HarmonyLib;
using StardewValley;
using StardewValley.Tools;
using StardewValleyLifeLog.Events.Models;
using StardewValleyLifeLog.Events.Utils;
using SObject = StardewValley.Object;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 采集事件补丁（纤维）。SMAPI 未提供镰刀割杂草获得纤维的结果事件，因此通过 Harmony 在 <see cref="SObject.performToolAction"/> 执行前后收集本地玩家用镰刀割杂草时实际掉落的纤维。
/// </summary>
[HarmonyPatch(typeof(SObject), nameof(SObject.performToolAction))]
internal static class WeedFiberHarvestPatches
{
    private const string FiberItemId = "(O)771";

    /// <summary>本地玩家用镰刀割杂草实际获得纤维后触发。</summary>
    public static event EventHandler<ForageCollectedEventArgs>? ForageCollected;

    /// <summary>在镰刀割杂草前记录现有掉落数量。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        SObject __instance,
        Tool? t,
        out WeedFiberHarvestState? __state
    )
    {
        __state = null;
        if (!__instance.IsWeeds() || t is null || !t.isScythe())
        {
            return;
        }

        Farmer? farmer = t.getLastFarmerToUse();
        if (!ReferenceEquals(farmer, Game1.player))
        {
            return;
        }

        GameLocation? location = __instance.Location ?? Game1.currentLocation;
        if (location is null)
        {
            return;
        }

        __state = new WeedFiberHarvestState(location, location.debris.Count);
    }

    /// <summary>在杂草被割除后根据实际掉落的纤维触发 <see cref="ForageCollected"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(bool __result, WeedFiberHarvestState? __state)
    {
        if (__state is null || !__result)
        {
            return;
        }

        Dictionary<(string ItemId, int Quality), ItemProductCollector.HarvestProduct> products =
            new();
        ItemProductCollector.AddDebrisProducts(
            __state.Location,
            __state.DebrisCountBefore,
            products
        );
        foreach (
            KeyValuePair<
                (string ItemId, int Quality),
                ItemProductCollector.HarvestProduct
            > pair in products
        )
        {
            if (!string.Equals(pair.Key.ItemId, FiberItemId, StringComparison.Ordinal))
            {
                continue;
            }

            ForageCollected?.Invoke(
                null,
                new ForageCollectedEventArgs(
                    pair.Value.ItemId,
                    pair.Value.ItemName,
                    pair.Value.Quantity,
                    pair.Value.Quality
                )
            );
        }
    }

    /// <summary>一次镰刀割杂草执行前的快照数据。</summary>
    private sealed class WeedFiberHarvestState
    {
        public WeedFiberHarvestState(GameLocation location, int debrisCountBefore)
        {
            Location = location;
            DebrisCountBefore = debrisCountBefore;
        }

        public GameLocation Location { get; }

        public int DebrisCountBefore { get; }
    }
}
