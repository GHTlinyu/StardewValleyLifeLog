using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Locations;
using StardewValley.Menus;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 社区中心贡献包完成事件补丁。SMAPI 未提供贡献包完成事件，因此通过 Harmony 在 <see cref="JunimoNoteMenu.receiveLeftClick"/> 执行前后对比贡献包奖励标记，检测本地玩家本次点击完成的贡献包。
/// </summary>
[HarmonyPatch(typeof(JunimoNoteMenu), nameof(JunimoNoteMenu.receiveLeftClick))]
internal static class BundleCompletedPatches
{
    /// <summary>单人游戏中本地玩家完成社区中心或废弃 Joja 超市贡献包后触发。</summary>
    public static event EventHandler<MilestoneEventArgs>? BundleCompleted;

    /// <summary>在点击处理前记录当前已完成奖励标记的贡献包集合。</summary>
    [HarmonyPrefix]
    private static void Prefix(out BundleCompleteState? __state)
    {
        __state = null;
        if (Context.IsMultiplayer || Game1.player is null)
        {
            return;
        }

        CommunityCenter? communityCenter =
            Game1.getLocationFromName("CommunityCenter") as CommunityCenter;
        if (communityCenter is null)
        {
            return;
        }

        HashSet<int> completedRewardsBefore = new();
        foreach (int bundleIndex in communityCenter.bundleRewards.Keys)
        {
            if (
                communityCenter.bundleRewards.TryGetValue(bundleIndex, out bool completed)
                && completed
            )
            {
                completedRewardsBefore.Add(bundleIndex);
            }
        }

        __state = new BundleCompleteState(completedRewardsBefore);
    }

    /// <summary>在点击处理后检测奖励标记由未完成变为已完成的贡献包并触发事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(BundleCompleteState? __state)
    {
        if (__state is null || Context.IsMultiplayer || Game1.player is null)
        {
            return;
        }

        CommunityCenter? communityCenter =
            Game1.getLocationFromName("CommunityCenter") as CommunityCenter;
        if (communityCenter is null)
        {
            return;
        }

        List<int> newlyCompletedBundles = new();
        foreach (int bundleIndex in communityCenter.bundleRewards.Keys)
        {
            if (
                communityCenter.bundleRewards.TryGetValue(bundleIndex, out bool completed)
                && completed
                && !__state.CompletedRewardsBefore.Contains(bundleIndex)
            )
            {
                newlyCompletedBundles.Add(bundleIndex);
            }
        }

        foreach (int bundleIndex in newlyCompletedBundles)
        {
            if (
                !TryGetBundleInfo(
                    bundleIndex,
                    out int areaId,
                    out string bundleName,
                    out string rewardDescription
                )
            )
            {
                continue;
            }

            string areaName = GetAreaName(areaId);
            IReadOnlyList<MilestoneRewardEventArgs> rewards = CreateRewards(
                areaId,
                rewardDescription
            );
            BundleCompleted?.Invoke(
                null,
                new MilestoneEventArgs(
                    MilestoneEventArgs.CategoryCommunityCenter,
                    bundleIndex,
                    bundleName,
                    areaId,
                    areaName,
                    null,
                    null,
                    rewards
                )
            );
        }
    }

    /// <summary>从游戏贡献包数据中按序号查找区域编号、显示名称与奖励描述。</summary>
    private static bool TryGetBundleInfo(
        int bundleIndex,
        out int areaId,
        out string bundleName,
        out string rewardDescription
    )
    {
        areaId = -1;
        bundleName = string.Empty;
        rewardDescription = string.Empty;
        Dictionary<string, string>? bundleData = Game1.netWorldState?.Value.BundleData;
        if (bundleData is null)
        {
            return false;
        }

        foreach (KeyValuePair<string, string> pair in bundleData)
        {
            string[] keyParts = pair.Key.Split('/');
            if (
                keyParts.Length < 2
                || !int.TryParse(keyParts[1], out int index)
                || index != bundleIndex
            )
            {
                continue;
            }

            areaId = CommunityCenter.getAreaNumberFromName(keyParts[0]);
            string[] fields = pair.Value.Split('/');
            bundleName =
                fields.Length > 6 && !string.IsNullOrWhiteSpace(fields[6])
                    ? fields[6]
                    : fields.Length > 0 && !string.IsNullOrWhiteSpace(fields[0])
                        ? fields[0]
                        : bundleIndex.ToString();
            rewardDescription = fields.Length > 1 ? fields[1] : string.Empty;
            return true;
        }

        return false;
    }

    /// <summary>获取区域显示名称；无本地化名称时回退为游戏内部区域名称。</summary>
    internal static string GetAreaName(int areaId)
    {
        if (areaId < 0)
        {
            return string.Empty;
        }

        string displayName = CommunityCenter.getAreaDisplayNameFromNumber(areaId);
        if (!string.IsNullOrWhiteSpace(displayName))
        {
            return displayName;
        }

        string areaName = CommunityCenter.getAreaNameFromNumber(areaId);
        return string.IsNullOrWhiteSpace(areaName) ? areaId.ToString() : areaName;
    }

    /// <summary>创建贡献包完成的奖励列表：普通贡献包解析物品奖励，缺失礼包额外记录电影院解锁。</summary>
    private static IReadOnlyList<MilestoneRewardEventArgs> CreateRewards(
        int areaId,
        string rewardDescription
    )
    {
        List<MilestoneRewardEventArgs> rewards = new();
        if (!string.IsNullOrWhiteSpace(rewardDescription))
        {
            MilestoneRewardEventArgs? itemReward = TryParseBundleReward(rewardDescription);
            if (itemReward is not null)
            {
                rewards.Add(itemReward);
            }
        }

        if (areaId == 6)
        {
            rewards.Add(
                new MilestoneRewardEventArgs(
                    MilestoneRewardEventArgs.RewardTypeUnlock,
                    "ccMovieTheater",
                    "电影院",
                    1,
                    0
                )
            );
        }

        return rewards;
    }

    /// <summary>把 Data/Bundles 的标准物品描述解析为物品奖励。</summary>
    private static MilestoneRewardEventArgs? TryParseBundleReward(string rewardDescription)
    {
        string[] parts = rewardDescription.Split(' ');
        if (parts.Length < 3 || !int.TryParse(parts[2], out int quantity))
        {
            return null;
        }

        string type = parts[0];
        string itemId = parts[1];
        string? qualifiedItemId = null;
        bool isRecipe = false;
        switch (type)
        {
            case "O":
            case "Object":
            case "R":
            case "Ring":
                qualifiedItemId = "(O)" + itemId;
                break;
            case "BO":
            case "BigObject":
                qualifiedItemId = "(BC)" + itemId;
                break;
            case "F":
            case "Furniture":
                qualifiedItemId = "(F)" + itemId;
                break;
            case "W":
            case "Weapon":
                qualifiedItemId = "(W)" + itemId;
                break;
            case "H":
            case "Hat":
                qualifiedItemId = "(H)" + itemId;
                break;
            case "B":
            case "Boot":
                qualifiedItemId = "(B)" + itemId;
                break;
            case "BL":
            case "Blueprint":
                qualifiedItemId = "(O)" + itemId;
                isRecipe = true;
                break;
            case "BBL":
            case "BigBlueprint":
                qualifiedItemId = "(BC)" + itemId;
                isRecipe = true;
                break;
            case "C":
                qualifiedItemId = int.TryParse(itemId, out int index)
                    ? (index >= 1000 ? "(S)" : "(P)") + itemId
                    : itemId;
                break;
            default:
                return null;
        }

        Item reward = ItemRegistry.Create(qualifiedItemId, Math.Max(1, quantity));
        if (isRecipe)
        {
            reward.IsRecipe = true;
        }

        string rewardId = string.IsNullOrEmpty(reward.QualifiedItemId)
            ? qualifiedItemId
            : reward.QualifiedItemId;
        string rewardName = string.IsNullOrEmpty(reward.DisplayName)
            ? rewardId
            : reward.DisplayName;
        return new MilestoneRewardEventArgs(
            MilestoneRewardEventArgs.RewardTypeItem,
            rewardId,
            rewardName,
            Math.Max(1, quantity),
            reward.Quality
        );
    }

    /// <summary>一次点击前已完成奖励标记的贡献包集合快照。</summary>
    private sealed class BundleCompleteState
    {
        public BundleCompleteState(HashSet<int> completedRewardsBefore)
        {
            CompletedRewardsBefore = completedRewardsBefore;
        }

        public HashSet<int> CompletedRewardsBefore { get; }
    }
}
