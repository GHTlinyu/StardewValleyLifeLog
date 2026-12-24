using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Menus;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// Joja 社区发展项目完成事件补丁。SMAPI 未提供 Joja 项目购买事件，因此通过 Harmony 在 <see cref="JojaCDMenu.receiveLeftClick"/> 执行前后对比项目复选框状态，检测本地玩家本次点击成功购买的项目。
/// </summary>
[HarmonyPatch(typeof(JojaCDMenu), nameof(JojaCDMenu.receiveLeftClick))]
internal static class JojaProjectPatches
{
    /// <summary>单人游戏中本地玩家成功支付费用完成 Joja 社区发展项目后触发。</summary>
    public static event EventHandler<MilestoneEventArgs>? JojaProjectPurchased;

    /// <summary>在点击处理前记录已完成的项目索引集合。</summary>
    [HarmonyPrefix]
    private static void Prefix(JojaCDMenu __instance, out ProjectPurchaseState? __state)
    {
        __state = null;
        if (Context.IsMultiplayer || Game1.player is null)
        {
            return;
        }

        HashSet<int> completedBefore = new();
        for (int index = 0; index < __instance.checkboxes.Count; index++)
        {
            if (__instance.checkboxes[index].name == "complete")
            {
                completedBefore.Add(index);
            }
        }

        __state = new ProjectPurchaseState(completedBefore);
    }

    /// <summary>在点击处理后检测本次新完成的项目并触发事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(JojaCDMenu __instance, ProjectPurchaseState? __state)
    {
        if (__state is null || Context.IsMultiplayer || Game1.player is null)
        {
            return;
        }

        for (int index = 0; index < __instance.checkboxes.Count; index++)
        {
            if (
                __instance.checkboxes[index].name != "complete"
                || __state.CompletedBefore.Contains(index)
            )
            {
                continue;
            }

            if (!TryGetProjectInfo(index, out string projectId, out string projectName))
            {
                continue;
            }

            JojaProjectPurchased?.Invoke(
                null,
                new MilestoneEventArgs(
                    MilestoneEventArgs.CategoryJoja,
                    null,
                    null,
                    null,
                    null,
                    projectId,
                    projectName,
                    Array.Empty<MilestoneRewardEventArgs>()
                )
            );
        }
    }

    /// <summary>根据项目按钮索引获取项目标识与本地化显示名称。</summary>
    private static bool TryGetProjectInfo(
        int buttonIndex,
        out string projectId,
        out string projectName
    )
    {
        switch (buttonIndex)
        {
            case 0:
                projectId = "jojaVault";
                projectName = "巴士";
                return true;
            case 1:
                projectId = "jojaBoilerRoom";
                projectName = "矿车";
                return true;
            case 2:
                projectId = "jojaCraftsRoom";
                projectName = "桥梁";
                return true;
            case 3:
                projectId = "jojaPantry";
                projectName = "温室";
                return true;
            case 4:
                projectId = "jojaFishTank";
                projectName = "淘金";
                return true;
            default:
                projectId = string.Empty;
                projectName = string.Empty;
                return false;
        }
    }

    /// <summary>一次点击前已完成的项目索引快照。</summary>
    private sealed class ProjectPurchaseState
    {
        public ProjectPurchaseState(HashSet<int> completedBefore)
        {
            CompletedBefore = completedBefore;
        }

        public HashSet<int> CompletedBefore { get; }
    }
}
