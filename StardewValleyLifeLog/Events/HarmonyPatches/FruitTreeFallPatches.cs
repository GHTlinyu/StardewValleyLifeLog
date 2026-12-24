using HarmonyLib;
using Microsoft.Xna.Framework;
using StardewValley;
using StardewValley.TerrainFeatures;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 伐木事件补丁（果树倒下）。SMAPI 未提供果树倒下结束与最终掉落事件，因此通过 Harmony 在 <see cref="FruitTree.tickUpdate"/> 执行前后检测倒下结束并收集最终掉落。
/// </summary>
[HarmonyPatch(typeof(FruitTree), nameof(FruitTree.tickUpdate))]
internal static class FruitTreeFallPatches
{
    /// <summary>本地玩家用斧头砍倒的成熟果树倒下结束时触发。</summary>
    public static event EventHandler<TreeChoppedEventArgs>? TreeChopped;

    /// <summary>在果树倒下更新前记录掉落快照与果树类型名称。</summary>
    [HarmonyPrefix]
    private static void Prefix(FruitTree __instance, out FruitTreeFallState? __state)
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

        __state = new FruitTreeFallState(
            new TreeChopPatches.DebrisSnapshot(location),
            TreeChopPatches.GetFruitTreeTypeName(__instance)
        );
    }

    /// <summary>在果树倒下结束后合并累计掉落与最终掉落并触发事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(FruitTree __instance, FruitTreeFallState? __state)
    {
        if (__state is null || __instance.falling.Value)
        {
            return;
        }

        TreeChopPatches.TreeChopSession? session =
            TreeChopPatches.GetExistingFruitTreeSession(__instance);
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
                    TreeChopPatches.CategoryFruitTree,
                    __state.TreeTypeName,
                    session.Products
                )
            );
        }

        TreeChopPatches.RemoveFruitTreeSession(__instance);
    }

    /// <summary>一次果树倒下更新前的快照数据。</summary>
    private sealed class FruitTreeFallState
    {
        public FruitTreeFallState(
            TreeChopPatches.DebrisSnapshot debrisBefore,
            string treeTypeName
        )
        {
            DebrisBefore = debrisBefore;
            TreeTypeName = treeTypeName;
        }

        public TreeChopPatches.DebrisSnapshot DebrisBefore { get; }

        public string TreeTypeName { get; }
    }
}
