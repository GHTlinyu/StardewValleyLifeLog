using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Locations;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 社区中心区域完成事件补丁。SMAPI 未提供区域完成事件，因此通过 Harmony 在 <see cref="CommunityCenter.markAreaAsComplete"/> 执行前后检测区域由未完成变为完成，并判断是否所有区域均已达成。
/// </summary>
[HarmonyPatch(typeof(CommunityCenter), nameof(CommunityCenter.markAreaAsComplete))]
internal static class AreaCompletedPatches
{
    /// <summary>单人游戏中本地玩家完成社区中心区域后触发。</summary>
    public static event EventHandler<AreaCompletedEventArgs>? AreaCompleted;

    /// <summary>在标记区域完成前记录该区域原完成状态。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        CommunityCenter __instance,
        int area,
        out AreaCompleteState? __state
    )
    {
        __state = null;
        if (Context.IsMultiplayer || Game1.player is null)
        {
            return;
        }

        bool wasComplete =
            area >= 0
            && area < __instance.areasComplete.Count
            && __instance.areasComplete[area];
        __state = new AreaCompleteState(area, wasComplete);
    }

    /// <summary>在区域由未完成变为完成后收集区域解锁奖励并触发事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(CommunityCenter __instance, AreaCompleteState? __state)
    {
        if (__state is null || __state.WasComplete || Context.IsMultiplayer)
        {
            return;
        }

        int area = __state.Area;
        if (area < 0 || area >= __instance.areasComplete.Count || !__instance.areasComplete[area])
        {
            return;
        }

        string areaName = BundleCompletedPatches.GetAreaName(area);
        IReadOnlyList<MilestoneRewardEventArgs> rewards = CreateAreaRewards(area);
        AreaCompleted?.Invoke(
            null,
            new AreaCompletedEventArgs(
                area,
                areaName,
                __instance.areAllAreasComplete(),
                rewards
            )
        );
    }

    /// <summary>获取区域完成对应的解锁奖励列表。</summary>
    internal static IReadOnlyList<MilestoneRewardEventArgs> CreateAreaRewards(int areaId)
    {
        return areaId switch
        {
            0 => new[]
            {
                CreateUnlockReward("ccPantry", "温室"),
            },
            1 => new[]
            {
                CreateUnlockReward("ccCraftsRoom", "桥梁"),
            },
            2 => new[]
            {
                CreateUnlockReward("ccFishTank", "淘金"),
            },
            3 => new[]
            {
                CreateUnlockReward("ccBoilerRoom", "矿车"),
            },
            4 => new[]
            {
                CreateUnlockReward("ccVault", "巴士"),
            },
            5 => new[]
            {
                CreateUnlockReward("ccBulletinThankYou", "公告栏感谢信"),
            },
            _ => Array.Empty<MilestoneRewardEventArgs>(),
        };
    }

    /// <summary>创建一条区域解锁奖励数据。</summary>
    private static MilestoneRewardEventArgs CreateUnlockReward(
        string rewardId,
        string rewardName
    )
    {
        return new MilestoneRewardEventArgs(
            MilestoneRewardEventArgs.RewardTypeUnlock,
            rewardId,
            rewardName,
            1,
            0
        );
    }

    /// <summary>一次区域完成调用前的原完成状态快照。</summary>
    private sealed class AreaCompleteState
    {
        public AreaCompleteState(int area, bool wasComplete)
        {
            Area = area;
            WasComplete = wasComplete;
        }

        public int Area { get; }

        public bool WasComplete { get; }
    }
}
