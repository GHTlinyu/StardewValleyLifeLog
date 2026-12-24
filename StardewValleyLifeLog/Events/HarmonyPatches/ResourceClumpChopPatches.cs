using HarmonyLib;
using StardewValley;
using StardewValley.TerrainFeatures;
using StardewValley.Tools;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 伐木事件补丁（大树桩与大型原木）。SMAPI 未提供资源块清除结果与掉落事件，因此通过 Harmony 在 <see cref="ResourceClump.performToolAction"/> 执行前后收集大树桩（600）与大型原木（602）被斧头清除时的全部掉落。
/// </summary>
[HarmonyPatch(typeof(ResourceClump), nameof(ResourceClump.performToolAction))]
internal static class ResourceClumpChopPatches
{
    /// <summary>本地玩家用斧头清除大树桩或大型原木后触发。</summary>
    public static event EventHandler<TreeChoppedEventArgs>? TreeChopped;

    /// <summary>在斧头清除前记录掉落快照与资源块类型。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        ResourceClump __instance,
        Tool? t,
        out ResourceClumpChopState? __state
    )
    {
        __state = null;
        if (t is not Axe)
        {
            return;
        }

        int parentSheetIndex = __instance.parentSheetIndex.Value;
        if (
            parentSheetIndex != TreeChopPatches.LargeStumpIndex
            && parentSheetIndex != TreeChopPatches.LargeLogIndex
        )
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

        __state = new ResourceClumpChopState(
            new TreeChopPatches.DebrisSnapshot(location),
            parentSheetIndex
        );
    }

    /// <summary>在资源块清除后累计掉落，并在资源块被清除时触发树桩或原木事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(
        ResourceClump __instance,
        bool __result,
        ResourceClumpChopState? __state
    )
    {
        if (__state is null)
        {
            return;
        }

        TreeChopPatches.TreeChopSession session =
            TreeChopPatches.GetResourceClumpSession(__instance);
        __state.DebrisBefore.CollectInto(session.Products);
        if (__result)
        {
            bool isLargeStump =
                __state.ParentSheetIndex == TreeChopPatches.LargeStumpIndex;
            string category = isLargeStump
                ? TreeChopPatches.CategoryStump
                : TreeChopPatches.CategoryLog;
            string treeType = isLargeStump
                ? TreeChopPatches.LargeStumpTreeType
                : TreeChopPatches.LargeLogTreeType;
            TreeChopped?.Invoke(
                null,
                TreeChopPatches.CreateEventArgs(category, treeType, session.Products)
            );
            TreeChopPatches.RemoveResourceClumpSession(__instance);
        }
    }

    /// <summary>一次资源块斧头清除执行前的快照数据。</summary>
    private sealed class ResourceClumpChopState
    {
        public ResourceClumpChopState(
            TreeChopPatches.DebrisSnapshot debrisBefore,
            int parentSheetIndex
        )
        {
            DebrisBefore = debrisBefore;
            ParentSheetIndex = parentSheetIndex;
        }

        public TreeChopPatches.DebrisSnapshot DebrisBefore { get; }

        public int ParentSheetIndex { get; }
    }
}
