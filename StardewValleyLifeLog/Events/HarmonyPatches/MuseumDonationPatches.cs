using HarmonyLib;
using Microsoft.Xna.Framework;
using StardewValley;
using StardewValley.GameData.Museum;
using StardewValley.Locations;
using StardewValley.Menus;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 博物馆捐赠事件补丁。SMAPI 未提供博物馆捐赠及奖励解锁事件，因此通过 Harmony 在 <see cref="MuseumMenu.receiveLeftClick"/> 执行前后检测成功新增的捐赠物，并对比捐赠前后的奖励条件获取本次捐赠触发/解锁的奖励。
/// </summary>
[HarmonyPatch(typeof(MuseumMenu), nameof(MuseumMenu.receiveLeftClick))]
internal static class MuseumDonationPatches
{
    /// <summary>本地玩家成功新增博物馆捐赠后触发。</summary>
    public static event EventHandler<MuseumDonationEventArgs>? MuseumDonated;

    /// <summary>在博物馆界面点击前记录当前展品、奖励条件满足状态与是否正在重新摆放藏品。</summary>
    [HarmonyPrefix]
    private static void Prefix(MuseumMenu __instance, out MuseumDonationState? __state)
    {
        __state = null;
        LibraryMuseum? museum = __instance.Museum;
        if (museum is null)
        {
            return;
        }

        bool holdingMuseumPiece = Traverse
            .Create(__instance)
            .Field("holdingMuseumPiece")
            .GetValue<bool>();
        Dictionary<string, MuseumRewards> rewardData = DataLoader.MuseumRewards(Game1.content);
        Dictionary<string, int> countsBefore = museum.GetDonatedByContextTag(rewardData);
        HashSet<string> beforeConditionMetRewardIds = GetConditionMetRewardIds(
            rewardData,
            countsBefore
        );
        HashSet<Vector2> beforeKeys = new();
        foreach (KeyValuePair<Vector2, string> pair in museum.museumPieces.Pairs)
        {
            beforeKeys.Add(pair.Key);
        }

        __state = new MuseumDonationState(
            museum,
            museum.museumPieces.Length,
            beforeKeys,
            beforeConditionMetRewardIds,
            holdingMuseumPiece
        );
    }

    /// <summary>在成功新增捐赠后收集实际捐赠物与本次触发/解锁的奖励并触发事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(MuseumMenu __instance, MuseumDonationState? __state)
    {
        if (__state is null || __state.HoldingMuseumPieceBefore)
        {
            return;
        }

        LibraryMuseum? museum = __instance.Museum ?? __state.Museum;
        if (museum is null || museum.museumPieces.Length <= __state.PieceCountBefore)
        {
            return;
        }

        KeyValuePair<Vector2, string>? newPiece = null;
        foreach (KeyValuePair<Vector2, string> pair in museum.museumPieces.Pairs)
        {
            if (!__state.BeforeKeys.Contains(pair.Key))
            {
                newPiece = pair;
                break;
            }
        }

        if (newPiece is null || string.IsNullOrEmpty(newPiece.Value.Value))
        {
            return;
        }

        string rawItemId = newPiece.Value.Value;
        string qualifiedItemId =
            ItemRegistry.QualifyItemId(rawItemId) ?? ("(O)" + rawItemId);
        Item donatedItem = ItemRegistry.Create(qualifiedItemId, 1);
        string itemId = string.IsNullOrEmpty(donatedItem.QualifiedItemId)
            ? qualifiedItemId
            : donatedItem.QualifiedItemId;
        string itemName = string.IsNullOrEmpty(donatedItem.DisplayName)
            ? itemId
            : donatedItem.DisplayName;

        Dictionary<string, MuseumRewards> rewardData = DataLoader.MuseumRewards(Game1.content);
        Dictionary<string, int> countsAfter = museum.GetDonatedByContextTag(rewardData);
        HashSet<string> afterConditionMetRewardIds = GetConditionMetRewardIds(
            rewardData,
            countsAfter
        );
        List<MuseumDonationRewardEventArgs> rewards = new();
        foreach (KeyValuePair<string, MuseumRewards> pair in rewardData)
        {
            if (
                !afterConditionMetRewardIds.Contains(pair.Key)
                || __state.BeforeConditionMetRewardIds.Contains(pair.Key)
            )
            {
                continue;
            }

            MuseumRewards reward = pair.Value;
            if (!string.IsNullOrEmpty(reward.RewardItemId))
            {
                if (!museum.CanCollectReward(reward, pair.Key, Game1.player, countsAfter))
                {
                    continue;
                }

                Item rewardItem = ItemRegistry.Create(
                    reward.RewardItemId,
                    reward.RewardItemCount
                );
                rewardItem.IsRecipe = reward.RewardItemIsRecipe;
                rewardItem.specialItem = reward.RewardItemIsSpecial;
                string rewardItemId = string.IsNullOrEmpty(rewardItem.QualifiedItemId)
                    ? reward.RewardItemId
                    : rewardItem.QualifiedItemId;
                string rewardItemName = string.IsNullOrEmpty(rewardItem.DisplayName)
                    ? rewardItemId
                    : rewardItem.DisplayName;
                int quantity = rewardItem.Stack > 0
                    ? rewardItem.Stack
                    : Math.Max(1, reward.RewardItemCount);
                rewards.Add(
                    new MuseumDonationRewardEventArgs(
                        pair.Key,
                        rewardItemId,
                        rewardItemName,
                        quantity
                    )
                );
            }
            else
            {
                rewards.Add(new MuseumDonationRewardEventArgs(pair.Key, null, null, 0));
            }
        }

        MuseumDonated?.Invoke(null, new MuseumDonationEventArgs(itemId, itemName, rewards));
    }

    /// <summary>获取当前已满足解锁条件的奖励 ID 集合。</summary>
    private static HashSet<string> GetConditionMetRewardIds(
        Dictionary<string, MuseumRewards> rewardData,
        Dictionary<string, int> countsByTag
    )
    {
        HashSet<string> ids = new(StringComparer.Ordinal);
        foreach (KeyValuePair<string, MuseumRewards> pair in rewardData)
        {
            if (AreRewardConditionsMet(pair.Value, countsByTag))
            {
                ids.Add(pair.Key);
            }
        }

        return ids;
    }

    /// <summary>判断单个奖励的捐赠条件是否已满足。</summary>
    private static bool AreRewardConditionsMet(
        MuseumRewards reward,
        Dictionary<string, int> countsByTag
    )
    {
        if (reward.TargetContextTags is null)
        {
            return true;
        }

        foreach (MuseumDonationRequirement requirement in reward.TargetContextTags)
        {
            string tag = requirement.Tag ?? string.Empty;
            if (tag.Length == 0 && requirement.Count == -1)
            {
                if (
                    !countsByTag.TryGetValue(tag, out int total)
                    || total < LibraryMuseum.totalArtifacts
                )
                {
                    return false;
                }
            }
            else if (
                !countsByTag.TryGetValue(tag, out int count)
                || count < requirement.Count
            )
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>一次博物馆界面点击前的快照数据。</summary>
    private sealed class MuseumDonationState
    {
        public MuseumDonationState(
            LibraryMuseum museum,
            int pieceCountBefore,
            HashSet<Vector2> beforeKeys,
            HashSet<string> beforeConditionMetRewardIds,
            bool holdingMuseumPieceBefore
        )
        {
            Museum = museum;
            PieceCountBefore = pieceCountBefore;
            BeforeKeys = beforeKeys;
            BeforeConditionMetRewardIds = beforeConditionMetRewardIds;
            HoldingMuseumPieceBefore = holdingMuseumPieceBefore;
        }

        public LibraryMuseum Museum { get; }

        public int PieceCountBefore { get; }

        public HashSet<Vector2> BeforeKeys { get; }

        public HashSet<string> BeforeConditionMetRewardIds { get; }

        public bool HoldingMuseumPieceBefore { get; }
    }
}
