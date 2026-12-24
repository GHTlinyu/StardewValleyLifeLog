using HarmonyLib;
using Microsoft.Xna.Framework;
using StardewValley;
using StardewValley.TerrainFeatures;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 伐木事件补丁（野生树倒下）。SMAPI 未提供野生树倒下结束与最终掉落事件，因此通过 Harmony 在 <see cref="Tree.tickUpdate"/> 执行前后检测倒下结束并收集最终掉落。
/// </summary>
[HarmonyPatch(typeof(Tree), nameof(Tree.tickUpdate))]
internal static class TreeFallPatches
{
    /// <summary>本地玩家用斧头砍倒的成熟野生树倒下结束时触发。</summary>
    public static event EventHandler<TreeChoppedEventArgs>? TreeChopped;

    /// <summary>在野生树倒下更新前记录掉落快照与树木类型。</summary>
    [HarmonyPrefix]
    private static void Prefix(Tree __instance, out TreeFallState? __state)
    {
        __state = null;
        if (!__instance.falling.Value)
        {
            return;
        }

        GameLocation? location = __instance.Location ?? Game1.currentLocation;
        if (location is null)
        {
            return;
        }

        __state = new TreeFallState(
            new TreeChopPatches.DebrisSnapshot(location),
            __instance.treeType.Value
        );
    }

    /// <summary>在野生树倒下结束后合并累计掉落与最终掉落并触发事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(Tree __instance, TreeFallState? __state)
    {
        if (__state is null || __instance.falling.Value)
        {
            return;
        }

        TreeChopPatches.TreeChopSession? session =
            TreeChopPatches.GetExistingTreeSession(__instance);
        if (session is null)
        {
            return;
        }

        __state.DebrisBefore.CollectInto(session.Products);
        if (session.IsFellingStarted)
        {
            TreeChopped?.Invoke(
                null,
                TreeChopPatches.CreateEventArgs(
                    TreeChopPatches.CategoryTree,
                    TreeChopPatches.GetWildTreeTypeName(__state.TreeTypeId),
                    session.Products
                )
            );
        }

        TreeChopPatches.RemoveTreeSession(__instance);
    }

    /// <summary>一次野生树倒下更新前的快照数据。</summary>
    private sealed class TreeFallState
    {
        public TreeFallState(
            TreeChopPatches.DebrisSnapshot debrisBefore,
            string treeTypeId
        )
        {
            DebrisBefore = debrisBefore;
            TreeTypeId = treeTypeId;
        }

        public TreeChopPatches.DebrisSnapshot DebrisBefore { get; }

        public string TreeTypeId { get; }
    }
}
