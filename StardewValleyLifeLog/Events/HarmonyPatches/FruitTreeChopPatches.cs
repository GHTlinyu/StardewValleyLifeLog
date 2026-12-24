using HarmonyLib;
using StardewValley;
using StardewValley.TerrainFeatures;
using StardewValley.Tools;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 伐木事件补丁（果树）。SMAPI 未提供果树砍伐结果与掉落事件，因此通过 Harmony 在 <see cref="FruitTree.performToolAction"/> 执行前后收集斧头砍伐产生的果实、树苗与其他掉落。
/// </summary>
[HarmonyPatch(typeof(FruitTree), nameof(FruitTree.performToolAction))]
internal static class FruitTreeChopPatches
{
    /// <summary>本地玩家用斧头砍伐果树后触发。</summary>
    public static event EventHandler<TreeChoppedEventArgs>? TreeChopped;

    /// <summary>在斧头砍伐前记录掉落快照与果树状态。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        FruitTree __instance,
        Tool? t,
        int explosion,
        out FruitTreeChopState? __state
    )
    {
        __state = null;
        if (
            explosion > 0
            || t is not Axe
            || __instance.falling.Value
            || __instance.health.Value <= -99f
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

        __state = new FruitTreeChopState(
            new TreeChopPatches.DebrisSnapshot(location),
            TreeChopPatches.GetFruitTreeTypeName(__instance),
            __instance.growthStage.Value,
            __instance.stump.Value
        );
    }

    /// <summary>在斧头砍伐后累计掉落并触发树苗或树桩事件；成熟果树砍倒由 <see cref="FruitTreeFallPatches"/> 在倒下结束时触发。</summary>
    [HarmonyPostfix]
    private static void Postfix(
        FruitTree __instance,
        bool __result,
        FruitTreeChopState? __state
    )
    {
        if (__state is null)
        {
            return;
        }

        TreeChopPatches.TreeChopSession session =
            TreeChopPatches.GetFruitTreeSession(__instance);
        __state.DebrisBefore.CollectInto(session.Products);
        List<TreeChoppedEventArgs> eventArgsList = new();

        if (__state.GrowthStageBefore < TreeChopPatches.FruitTreeMatureGrowthStage)
        {
            if (__result)
            {
                eventArgsList.Add(
                    TreeChopPatches.CreateEventArgs(
                        TreeChopPatches.CategorySapling,
                        __state.TreeTypeName,
                        session.Products
                    )
                );
                TreeChopPatches.RemoveFruitTreeSession(__instance);
            }
        }
        else if (__state.StumpBefore && __instance.health.Value <= -99f)
        {
            eventArgsList.Add(
                TreeChopPatches.CreateEventArgs(
                    TreeChopPatches.CategoryStump,
                    __state.TreeTypeName,
                    session.Products
                )
            );
            TreeChopPatches.RemoveFruitTreeSession(__instance);
        }
        else if (
            !__state.StumpBefore
            && __instance.stump.Value
            && __instance.falling.Value
        )
        {
            session.IsFellingStarted = true;
        }

        foreach (TreeChoppedEventArgs eventArgs in eventArgsList)
        {
            TreeChopped?.Invoke(null, eventArgs);
        }
    }

    /// <summary>一次果树斧头砍伐执行前的快照数据。</summary>
    private sealed class FruitTreeChopState
    {
        public FruitTreeChopState(
            TreeChopPatches.DebrisSnapshot debrisBefore,
            string treeTypeName,
            int growthStageBefore,
            bool stumpBefore
        )
        {
            DebrisBefore = debrisBefore;
            TreeTypeName = treeTypeName;
            GrowthStageBefore = growthStageBefore;
            StumpBefore = stumpBefore;
        }

        public TreeChopPatches.DebrisSnapshot DebrisBefore { get; }

        public string TreeTypeName { get; }

        public int GrowthStageBefore { get; }

        public bool StumpBefore { get; }
    }
}
