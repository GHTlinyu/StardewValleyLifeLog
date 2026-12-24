using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Quests;
using StardewValley.SpecialOrders;
using StardewValley.SpecialOrders.Rewards;
using StardewValleyLifeLog.Events.Models;
using SObject = StardewValley.Object;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 任务完成事件补丁（普通任务与每日任务）。SMAPI 未提供任务状态变化事件，因此通过 Harmony 在 <see cref="Quest.questComplete"/> 执行前后检测任务由未完成变为完成并触发事件。
/// </summary>
[HarmonyPatch(typeof(Quest), nameof(Quest.questComplete))]
internal static class QuestCompletedPatches
{
    internal const string CategoryMain = "main";
    internal const string CategoryDaily = "daily";
    internal const string CategorySpecialOrder = "special_order";
    internal const string StatusCompleted = "completed";
    internal const string StatusFailed = "failed";
    internal const string RewardTypeMoney = "money";
    internal const string RewardTypeItem = "item";
    internal const string RewardTypeFriendship = "friendship";
    internal const string RewardTypeGems = "gems";
    internal const string RewardTypeMail = "mail";
    internal const string RewardTypeResetEvent = "reset_event";

    /// <summary>单人游戏中玩家任务完成时触发。</summary>
    public static event EventHandler<QuestEventArgs>? QuestCompleted;

    /// <summary>在任务完成方法执行前记录任务是否已完成。</summary>
    [HarmonyPrefix]
    private static void Prefix(Quest __instance, out bool __state)
    {
        __state = Context.IsMultiplayer || __instance.completed.Value;
    }

    /// <summary>在任务由未完成变为完成后触发 <see cref="QuestCompleted"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(Quest __instance, bool __state)
    {
        if (__state || Context.IsMultiplayer || !__instance.completed.Value)
        {
            return;
        }

        string category = GetQuestCategory(__instance);
        QuestCompleted?.Invoke(
            null,
            CreateQuestEventArgs(
                __instance,
                category,
                StatusCompleted,
                CreateQuestRewards(__instance)
            )
        );
    }

    /// <summary>获取普通任务所属分类。</summary>
    internal static string GetQuestCategory(Quest quest)
    {
        return quest.dailyQuest.Value ? CategoryDaily : CategoryMain;
    }

    /// <summary>创建普通任务或每日任务的事件数据。</summary>
    internal static QuestEventArgs CreateQuestEventArgs(
        Quest quest,
        string category,
        string status,
        IReadOnlyList<QuestRewardEventArgs>? rewards = null
    )
    {
        (string? npcId, string? npcName) = GetQuestNpc(quest);
        return new QuestEventArgs(
            category,
            status,
            GetQuestId(quest),
            quest.GetName() ?? string.Empty,
            quest.GetDescription() ?? string.Empty,
            string.Join("\n", quest.GetObjectiveDescriptions()),
            npcId,
            npcName,
            rewards ?? Array.Empty<QuestRewardEventArgs>()
        );
    }

    /// <summary>创建特别订单的事件数据。</summary>
    internal static QuestEventArgs CreateSpecialOrderEventArgs(SpecialOrder order, string status)
    {
        (string? npcId, string? npcName) = ResolveNpc(order.requester.Value);
        IReadOnlyList<QuestRewardEventArgs> rewards =
            status == StatusCompleted
                ? CreateSpecialOrderRewards(order)
                : Array.Empty<QuestRewardEventArgs>();
        return new QuestEventArgs(
            CategorySpecialOrder,
            status,
            $"special_order_{order.questKey.Value}_{order.generationSeed.Value}",
            order.GetName() ?? string.Empty,
            order.GetDescription() ?? string.Empty,
            string.Join("\n", order.GetObjectiveDescriptions()),
            npcId,
            npcName,
            rewards
        );
    }

    /// <summary>获取普通任务或每日任务的唯一 ID。</summary>
    private static string GetQuestId(Quest quest)
    {
        if (quest.dailyQuest.Value)
        {
            return $"daily_{quest.dayQuestAccepted.Value}";
        }

        return quest.id.Value;
    }

    /// <summary>获取普通任务关联的发布者或目标 NPC。</summary>
    private static (string? NpcId, string? NpcName) GetQuestNpc(Quest quest)
    {
        string? npcId = quest switch
        {
            ItemDeliveryQuest itemDeliveryQuest => itemDeliveryQuest.target.Value,
            SlayMonsterQuest slayMonsterQuest => slayMonsterQuest.target.Value,
            FishingQuest fishingQuest => fishingQuest.target.Value,
            ResourceCollectionQuest resourceCollectionQuest =>
                resourceCollectionQuest.target.Value,
            LostItemQuest lostItemQuest => lostItemQuest.npcName.Value,
            SecretLostItemQuest secretLostItemQuest => secretLostItemQuest.npcName.Value,
            _ => null,
        };
        return ResolveNpc(npcId);
    }

    /// <summary>把 NPC 内部名解析为内部名与显示名称；无效名称返回空值。</summary>
    private static (string? NpcId, string? NpcName) ResolveNpc(string? npcId)
    {
        if (
            string.IsNullOrWhiteSpace(npcId)
            || string.Equals(npcId, "null", StringComparison.OrdinalIgnoreCase)
        )
        {
            return (null, null);
        }

        string npcName = NPC.GetDisplayName(npcId);
        if (string.IsNullOrWhiteSpace(npcName))
        {
            npcName = npcId;
        }

        return (npcId, npcName);
    }

    /// <summary>收集普通任务或每日任务完成时的金币奖励。</summary>
    internal static IReadOnlyList<QuestRewardEventArgs> CreateQuestRewards(Quest quest)
    {
        List<QuestRewardEventArgs> rewards = new();
        if (quest.moneyReward.Value > 0)
        {
            rewards.Add(
                new QuestRewardEventArgs(
                    RewardTypeMoney,
                    null,
                    null,
                    quest.moneyReward.Value
                )
            );
        }

        return rewards;
    }

    /// <summary>收集特别订单完成时的各项奖励。</summary>
    private static IReadOnlyList<QuestRewardEventArgs> CreateSpecialOrderRewards(
        SpecialOrder order
    )
    {
        List<QuestRewardEventArgs> rewards = new();
        foreach (OrderReward reward in order.rewards)
        {
            switch (reward)
            {
                case MoneyReward moneyReward:
                    rewards.Add(
                        new QuestRewardEventArgs(
                            RewardTypeMoney,
                            null,
                            null,
                            moneyReward.GetRewardMoneyAmount()
                        )
                    );
                    break;
                case ObjectReward objectReward:
                {
                    SObject? rewardItem = objectReward.objectInstance;
                    string? rewardId = string.IsNullOrEmpty(rewardItem?.QualifiedItemId)
                        ? objectReward.itemKey.Value
                        : rewardItem.QualifiedItemId;
                    string? rewardName = string.IsNullOrEmpty(rewardItem?.DisplayName)
                        ? rewardId
                        : rewardItem.DisplayName;
                    if (string.IsNullOrWhiteSpace(rewardId))
                    {
                        rewardId = null;
                    }

                    if (string.IsNullOrWhiteSpace(rewardName))
                    {
                        rewardName = null;
                    }

                    int quantity =
                        objectReward.amount.Value > 0
                            ? objectReward.amount.Value
                            : rewardItem?.Stack ?? 0;
                    rewards.Add(
                        new QuestRewardEventArgs(
                            RewardTypeItem,
                            rewardId,
                            rewardName,
                            quantity
                        )
                    );
                    break;
                }
                case FriendshipReward friendshipReward:
                {
                    (string? npcId, string? npcName) = ResolveNpc(
                        friendshipReward.targetName.Value
                    );
                    rewards.Add(
                        new QuestRewardEventArgs(
                            RewardTypeFriendship,
                            npcId,
                            npcName,
                            friendshipReward.amount.Value
                        )
                    );
                    break;
                }
                case GemsReward gemsReward:
                    rewards.Add(
                        new QuestRewardEventArgs(
                            RewardTypeGems,
                            null,
                            null,
                            gemsReward.amount.Value
                        )
                    );
                    break;
                case MailReward mailReward:
                    foreach (string mailId in mailReward.grantedMails)
                    {
                        if (string.IsNullOrWhiteSpace(mailId))
                        {
                            continue;
                        }

                        rewards.Add(
                            new QuestRewardEventArgs(RewardTypeMail, mailId, null, 1)
                        );
                    }

                    break;
                case ResetEventReward resetEventReward:
                    foreach (string eventId in resetEventReward.resetEvents)
                    {
                        if (string.IsNullOrWhiteSpace(eventId))
                        {
                            continue;
                        }

                        rewards.Add(
                            new QuestRewardEventArgs(
                                RewardTypeResetEvent,
                                eventId,
                                null,
                                1
                            )
                        );
                    }

                    break;
            }
        }

        return rewards;
    }
}
