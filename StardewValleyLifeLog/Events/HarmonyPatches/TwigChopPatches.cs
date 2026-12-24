using HarmonyLib;
using StardewValley;
using StardewValley.Tools;
using StardewValleyLifeLog.Events.Models;
using SObject = StardewValley.Object;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 伐木事件补丁（地上的树枝）。SMAPI 未提供地面树枝清除结果与掉落事件，因此通过 Harmony 在 <see cref="SObject.performToolAction(Tool)"/> 执行前后收集玩家用斧头清除树枝产生的掉落。
/// </summary>
[HarmonyPatch(typeof(SObject), nameof(SObject.performToolAction))]
internal static class TwigChopPatches
{
    /// <summary>本地玩家用斧头清除地上树枝后触发。</summary>
    public static event EventHandler<TreeChoppedEventArgs>? TreeChopped;

    /// <summary>在斧头清除前记录掉落快照。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        SObject __instance,
        Tool? t,
        out TwigChopState? __state
    )
    {
        __state = null;
        if (!__instance.IsTwig() || t is not Axe)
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

        __state = new TwigChopState(new TreeChopPatches.DebrisSnapshot(location));
    }

    /// <summary>在树枝清除成功后收集实际掉落并触发事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(bool __result, TwigChopState? __state)
    {
        if (__state is null || !__result)
        {
            return;
        }

        Dictionary<(string ItemId, int Quality), TreeChopPatches.TreeChopProduct> products =
            new();
        __state.DebrisBefore.CollectInto(products);
        TreeChopped?.Invoke(
            null,
            TreeChopPatches.CreateEventArgs(
                TreeChopPatches.CategoryTwig,
                TreeChopPatches.TwigTreeType,
                products
            )
        );
    }

    /// <summary>一次地面树枝清除执行前的快照数据。</summary>
    private sealed class TwigChopState
    {
        public TwigChopState(TreeChopPatches.DebrisSnapshot debrisBefore)
        {
            DebrisBefore = debrisBefore;
        }

        public TreeChopPatches.DebrisSnapshot DebrisBefore { get; }
    }
}
