using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Locations;
using StardewValley.Menus;
using StardewValley.Quests;
using StardewValley.SpecialOrders.Rewards;
using StardewValley.Triggers;
using StardewValleyLifeLog.Events.Models;
using SObject = StardewValley.Object;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// NPC 好感度变化事件补丁。SMAPI 未提供 NPC 好感度变化事件，因此通过 Harmony 在 <see cref="Farmer.changeFriendship"/> 执行前后记录实际好感度变化与来源，并补充记录绕过该方法的直接好感度修改。
/// </summary>
[HarmonyPatch(typeof(Farmer), nameof(Farmer.changeFriendship))]
internal static class NpcFriendshipChangePatches
{
    private const string ReasonTalk = "talk";
    private const string ReasonGift = "gift";
    private const string ReasonBouquet = "bouquet";
    private const string ReasonEngagement = "engagement";
    private const string ReasonProposalRejected = "proposal_rejected";
    private const string ReasonKiss = "kiss";
    private const string ReasonQuest = "quest";
    private const string ReasonSpecialOrder = "special_order";
    private const string ReasonEvent = "event";
    private const string ReasonFestival = "festival";
    private const string ReasonTrashCan = "trash_can";
    private const string ReasonSlingshot = "slingshot";
    private const string ReasonSpouseJealousy = "spouse_jealousy";
    private const string ReasonSpouseMonster = "spouse_monster";
    private const string ReasonMail = "mail";
    private const string ReasonTriggerAction = "trigger_action";
    private const string ReasonDailyDecay = "daily_decay";
    private const string ReasonWeeklyGiftBonus = "weekly_gift_bonus";
    private const string ReasonBreakup = "breakup";
    private const string ReasonDivorce = "divorce";
    private const string ReasonHouseUpgrade = "house_upgrade";
    private const string ReasonOther = "other";

    private const string BouquetItemId = "(O)458";
    private const string MermaidPendantItemId = "(O)460";
    private const string WiltedBouquetItemId = "(O)277";
    private const string IceCreamItemId = "(O)233";
    private const string LuckyPantsItemId = "(O)71";

    private static string? _currentReason;

    /// <summary>单人游戏中本地玩家的 NPC 好感度实际发生变化后触发。</summary>
    public static event EventHandler<NpcFriendshipChangedEventArgs>? NpcFriendshipChanged;

    /// <summary>在好感度变化方法执行前记录 NPC 与变化前点数。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        Farmer __instance,
        NPC? n,
        out FriendshipChangeState? __state
    )
    {
        __state = null;
        if (
            Context.IsMultiplayer
            || Game1.player is null
            || !ReferenceEquals(__instance, Game1.player)
            || n is null
        )
        {
            return;
        }

        if (!__instance.friendshipData.TryGetValue(n.Name, out Friendship? friendship))
        {
            return;
        }

        __state = new FriendshipChangeState(
            n.Name,
            ResolveNpcName(n),
            friendship.Points,
            _currentReason ?? ReasonOther
        );
    }

    /// <summary>在好感度变化方法执行后对比实际点数变化并触发事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(Farmer __instance, FriendshipChangeState? __state)
    {
        if (__state is null || Context.IsMultiplayer)
        {
            return;
        }

        if (!__instance.friendshipData.TryGetValue(__state.NpcId, out Friendship? friendship))
        {
            return;
        }

        int after = friendship.Points;
        if (after == __state.FriendshipBefore)
        {
            return;
        }

        RaiseNpcFriendshipChanged(
            __state.NpcId,
            __state.NpcName,
            __state.FriendshipBefore,
            after,
            __state.ChangeReason
        );
    }

    /// <summary>进入一个变化来源上下文。</summary>
    private static ReasonScope EnterReason(string reason)
    {
        ReasonScope scope = new(_currentReason);
        _currentReason = reason;
        return scope;
    }

    /// <summary>退出变化来源上下文并恢复上一层来源。</summary>
    private static void ExitReason(ReasonScope? scope)
    {
        if (scope is not null)
        {
            _currentReason = scope.PreviousReason;
        }
    }

    /// <summary>触发 NPC 好感度变化事件；点数没有实际变化时不触发。</summary>
    private static void RaiseNpcFriendshipChanged(
        string npcId,
        string npcName,
        int friendshipBefore,
        int friendshipAfter,
        string changeReason
    )
    {
        if (friendshipAfter == friendshipBefore)
        {
            return;
        }

        NpcFriendshipChanged?.Invoke(
            null,
            new NpcFriendshipChangedEventArgs(
                npcId,
                npcName,
                friendshipBefore,
                friendshipAfter,
                changeReason
            )
        );
    }

    /// <summary>获取 NPC 显示名称；缺失时回退为内部名称。</summary>
    private static string ResolveNpcName(NPC npc)
    {
        if (!string.IsNullOrEmpty(npc.displayName))
        {
            return npc.displayName;
        }

        string displayName = NPC.GetDisplayName(npc.Name);
        if (!string.IsNullOrEmpty(displayName))
        {
            return displayName;
        }

        return npc.Name;
    }

    /// <summary>按 NPC 内部名称获取显示名称。</summary>
    private static string ResolveNpcNameById(string npcId)
    {
        NPC? npc = Game1.getCharacterFromName(npcId);
        if (npc is not null)
        {
            return ResolveNpcName(npc);
        }

        string displayName = NPC.GetDisplayName(npcId);
        if (!string.IsNullOrEmpty(displayName))
        {
            return displayName;
        }

        return npcId;
    }

    /// <summary>每日首次对话的好感度来源补丁。</summary>
    [HarmonyPatch(typeof(NPC), nameof(NPC.grantConversationFriendship))]
    private static class ConversationFriendshipContextPatch
    {
        [HarmonyPrefix]
        private static void Prefix(out ReasonScope? __state)
        {
            __state = EnterReason(ReasonTalk);
        }

        [HarmonyPostfix]
        private static void Postfix(ReasonScope? __state)
        {
            ExitReason(__state);
        }
    }

    /// <summary>子女对话的好感度来源补丁。</summary>
    [HarmonyPatch(typeof(Farmer), nameof(Farmer.talkToFriend))]
    private static class TalkToFriendContextPatch
    {
        [HarmonyPrefix]
        private static void Prefix(out ReasonScope? __state)
        {
            __state = EnterReason(ReasonTalk);
        }

        [HarmonyPostfix]
        private static void Postfix(ReasonScope? __state)
        {
            ExitReason(__state);
        }
    }

    /// <summary>送礼的好感度来源补丁。</summary>
    [HarmonyPatch(typeof(NPC), nameof(NPC.receiveGift))]
    private static class ReceiveGiftContextPatch
    {
        [HarmonyPrefix]
        private static void Prefix(out ReasonScope? __state)
        {
            __state = EnterReason(ReasonGift);
        }

        [HarmonyPostfix]
        private static void Postfix(ReasonScope? __state)
        {
            ExitReason(__state);
        }
    }

    /// <summary>配偶亲吻的好感度来源补丁。</summary>
    [HarmonyPatch(typeof(NPC), nameof(NPC.checkAction))]
    private static class CheckActionContextPatch
    {
        [HarmonyPrefix]
        private static void Prefix(
            NPC __instance,
            Farmer? who,
            out ReasonScope? __state
        )
        {
            __state = null;
            if (
                who is null
                || Game1.player is null
                || !ReferenceEquals(who, Game1.player)
                || __instance.Name != who.spouse
            )
            {
                return;
            }

            __state = EnterReason(ReasonKiss);
        }

        [HarmonyPostfix]
        private static void Postfix(ReasonScope? __state)
        {
            ExitReason(__state);
        }
    }

    /// <summary>花束、美人鱼吊坠、求婚被拒、配偶嫉妒与特殊交互的好感度来源补丁。</summary>
    [HarmonyPatch(typeof(NPC), nameof(NPC.tryToReceiveActiveObject))]
    private static class TryToReceiveActiveObjectPatch
    {
        [HarmonyPrefix]
        private static void Prefix(
            NPC __instance,
            Farmer? who,
            bool probe,
            out TryToReceiveState? __state
        )
        {
            __state = null;
            if (
                Context.IsMultiplayer
                || probe
                || Game1.player is null
                || who is null
                || !ReferenceEquals(who, Game1.player)
            )
            {
                return;
            }

            SObject? activeObject = who.ActiveObject;
            ReasonScope? scope = null;
            BreakupSnapshot? breakup = null;
            if (activeObject is not null)
            {
                string reason;
                string itemId = activeObject.QualifiedItemId;
                if (itemId == BouquetItemId)
                {
                    reason = ReasonBouquet;
                }
                else if (itemId == MermaidPendantItemId)
                {
                    reason = ReasonProposalRejected;
                }
                else if (itemId == IceCreamItemId && __instance.Name == "Jas")
                {
                    reason = ReasonFestival;
                }
                else if (itemId == LuckyPantsItemId && __instance.Name == "Lewis")
                {
                    reason = ReasonQuest;
                }
                else
                {
                    reason = ReasonSpouseJealousy;
                }

                scope = EnterReason(reason);

                if (
                    itemId == WiltedBouquetItemId
                    && who.friendshipData.TryGetValue(
                        __instance.Name,
                        out Friendship? friendship
                    )
                )
                {
                    breakup = new BreakupSnapshot(
                        __instance.Name,
                        ResolveNpcName(__instance),
                        friendship.Points
                    );
                }
            }

            if (scope is not null || breakup is not null)
            {
                __state = new TryToReceiveState(scope, breakup);
            }
        }

        [HarmonyPostfix]
        private static void Postfix(
            NPC __instance,
            Farmer? who,
            TryToReceiveState? __state
        )
        {
            if (__state is null)
            {
                return;
            }

            ExitReason(__state.ReasonScope);
            BreakupSnapshot? breakup = __state.Breakup;
            if (
                breakup is null
                || Context.IsMultiplayer
                || who is null
                || Game1.player is null
                || !ReferenceEquals(who, Game1.player)
            )
            {
                return;
            }

            if (!who.friendshipData.TryGetValue(breakup.NpcId, out Friendship? friendship))
            {
                return;
            }

            int after = friendship.Points;
            if (after >= breakup.FriendshipBefore)
            {
                return;
            }

            RaiseNpcFriendshipChanged(
                breakup.NpcId,
                breakup.NpcName,
                breakup.FriendshipBefore,
                after,
                ReasonBreakup
            );
        }
    }

    /// <summary>接受求婚的好感度来源补丁。</summary>
    [HarmonyPatch(typeof(NPC), "engagementResponse")]
    private static class EngagementContextPatch
    {
        [HarmonyPrefix]
        private static void Prefix(out ReasonScope? __state)
        {
            __state = EnterReason(ReasonEngagement);
        }

        [HarmonyPostfix]
        private static void Postfix(ReasonScope? __state)
        {
            ExitReason(__state);
        }
    }

    /// <summary>弹弓击中 NPC 的好感度来源补丁。</summary>
    [HarmonyPatch(typeof(NPC), nameof(NPC.getHitByPlayer))]
    private static class HitByPlayerContextPatch
    {
        [HarmonyPrefix]
        private static void Prefix(out ReasonScope? __state)
        {
            __state = EnterReason(ReasonSlingshot);
        }

        [HarmonyPostfix]
        private static void Postfix(ReasonScope? __state)
        {
            ExitReason(__state);
        }
    }

    /// <summary>翻垃圾桶被看到的好感度来源补丁。</summary>
    [HarmonyPatch(typeof(GameLocation), nameof(GameLocation.CheckGarbage))]
    private static class CheckGarbageContextPatch
    {
        [HarmonyPrefix]
        private static void Prefix(out ReasonScope? __state)
        {
            __state = EnterReason(ReasonTrashCan);
        }

        [HarmonyPostfix]
        private static void Postfix(ReasonScope? __state)
        {
            ExitReason(__state);
        }
    }

    /// <summary>配偶在农舍击杀怪物的好感度来源补丁。</summary>
    [HarmonyPatch(typeof(FarmHouse), nameof(FarmHouse.UpdateWhenCurrentLocation))]
    private static class FarmHouseUpdateContextPatch
    {
        [HarmonyPrefix]
        private static void Prefix(
            FarmHouse __instance,
            out ReasonScope? __state
        )
        {
            __state = null;
            if (
                Context.IsMultiplayer
                || __instance.wasUpdated
                || Game1.player is null
                || !Game1.player.isMarriedOrRoommates()
            )
            {
                return;
            }

            __state = EnterReason(ReasonSpouseMonster);
        }

        [HarmonyPostfix]
        private static void Postfix(ReasonScope? __state)
        {
            ExitReason(__state);
        }
    }

    /// <summary>每日未对话衰减的好感度来源补丁。</summary>
    [HarmonyPatch(typeof(Farmer), nameof(Farmer.resetFriendshipsForNewDay))]
    private static class DailyResetContextPatch
    {
        [HarmonyPrefix]
        private static void Prefix(Farmer __instance, out ReasonScope? __state)
        {
            __state = null;
            if (
                Context.IsMultiplayer
                || Game1.player is null
                || !ReferenceEquals(__instance, Game1.player)
            )
            {
                return;
            }

            __state = EnterReason(ReasonDailyDecay);
        }

        [HarmonyPostfix]
        private static void Postfix(ReasonScope? __state)
        {
            ExitReason(__state);
        }
    }

    /// <summary>每周送礼次数奖励的好感度来源补丁。</summary>
    [HarmonyPatch(typeof(Farmer), nameof(Farmer.updateFriendshipGifts))]
    private static class UpdateFriendshipGiftsContextPatch
    {
        [HarmonyPrefix]
        private static void Prefix(Farmer __instance, out ReasonScope? __state)
        {
            __state = null;
            if (
                Context.IsMultiplayer
                || Game1.player is null
                || !ReferenceEquals(__instance, Game1.player)
            )
            {
                return;
            }

            __state = EnterReason(ReasonWeeklyGiftBonus);
        }

        [HarmonyPostfix]
        private static void Postfix(ReasonScope? __state)
        {
            ExitReason(__state);
        }
    }

    /// <summary>对话选项与附加参数的好感度来源补丁。</summary>
    [HarmonyPatch(typeof(Dialogue), nameof(Dialogue.chooseResponse))]
    private static class DialogueResponseContextPatch
    {
        [HarmonyPrefix]
        private static void Prefix(out ReasonScope? __state)
        {
            __state = EnterReason(ReasonEvent);
        }

        [HarmonyPostfix]
        private static void Postfix(ReasonScope? __state)
        {
            ExitReason(__state);
        }
    }

    /// <summary>事件脚本 friendship 命令的好感度来源补丁。</summary>
    [HarmonyPatch(typeof(Event.DefaultCommands), nameof(Event.DefaultCommands.Friendship))]
    private static class EventFriendshipCommandContextPatch
    {
        [HarmonyPrefix]
        private static void Prefix(out ReasonScope? __state)
        {
            __state = EnterReason(ReasonEvent);
        }

        [HarmonyPostfix]
        private static void Postfix(ReasonScope? __state)
        {
            ExitReason(__state);
        }
    }

    /// <summary>花舞节邀请回答的好感度来源补丁。</summary>
    [HarmonyPatch(typeof(Event), nameof(Event.answerDialogueQuestion))]
    private static class EventAnswerContextPatch
    {
        [HarmonyPrefix]
        private static void Prefix(object[] __args, out ReasonScope? __state)
        {
            __state = null;
            if (
                __args.Length > 1
                && __args[1] is string answerKey
                && answerKey == "danceAsk"
            )
            {
                __state = EnterReason(ReasonFestival);
            }
        }

        [HarmonyPostfix]
        private static void Postfix(ReasonScope? __state)
        {
            ExitReason(__state);
        }
    }

    /// <summary>Luau 汤地区好感度变化的好感度来源补丁。</summary>
    [HarmonyPatch(typeof(Utility), nameof(Utility.improveFriendshipWithEveryoneInRegion))]
    private static class RegionFriendshipContextPatch
    {
        [HarmonyPrefix]
        private static void Prefix(out ReasonScope? __state)
        {
            __state = EnterReason(ReasonFestival);
        }

        [HarmonyPostfix]
        private static void Postfix(ReasonScope? __state)
        {
            ExitReason(__state);
        }
    }

    /// <summary>物品交付任务的好感度来源补丁。</summary>
    [HarmonyPatch(typeof(ItemDeliveryQuest), nameof(ItemDeliveryQuest.OnItemOfferedToNpc))]
    private static class ItemDeliveryQuestContextPatch
    {
        [HarmonyPrefix]
        private static void Prefix(out ReasonScope? __state)
        {
            __state = EnterReason(ReasonQuest);
        }

        [HarmonyPostfix]
        private static void Postfix(ReasonScope? __state)
        {
            ExitReason(__state);
        }
    }

    /// <summary>丢失物品任务的好感度来源补丁。</summary>
    [HarmonyPatch(typeof(LostItemQuest), nameof(LostItemQuest.OnNpcSocialized))]
    private static class LostItemQuestContextPatch
    {
        [HarmonyPrefix]
        private static void Prefix(out ReasonScope? __state)
        {
            __state = EnterReason(ReasonQuest);
        }

        [HarmonyPostfix]
        private static void Postfix(ReasonScope? __state)
        {
            ExitReason(__state);
        }
    }

    /// <summary>秘密丢失物品任务的好感度来源补丁。</summary>
    [HarmonyPatch(typeof(SecretLostItemQuest), nameof(SecretLostItemQuest.OnNpcSocialized))]
    private static class SecretLostItemQuestContextPatch
    {
        [HarmonyPrefix]
        private static void Prefix(out ReasonScope? __state)
        {
            __state = EnterReason(ReasonQuest);
        }

        [HarmonyPostfix]
        private static void Postfix(ReasonScope? __state)
        {
            ExitReason(__state);
        }
    }

    /// <summary>社交任务的好感度来源补丁。</summary>
    [HarmonyPatch(typeof(SocializeQuest), nameof(SocializeQuest.OnNpcSocialized))]
    private static class SocializeQuestContextPatch
    {
        [HarmonyPrefix]
        private static void Prefix(out ReasonScope? __state)
        {
            __state = EnterReason(ReasonQuest);
        }

        [HarmonyPostfix]
        private static void Postfix(ReasonScope? __state)
        {
            ExitReason(__state);
        }
    }

    /// <summary>特别订单好感度奖励的好感度来源补丁。</summary>
    [HarmonyPatch(typeof(FriendshipReward), nameof(FriendshipReward.Grant))]
    private static class FriendshipRewardContextPatch
    {
        [HarmonyPrefix]
        private static void Prefix(out ReasonScope? __state)
        {
            __state = EnterReason(ReasonSpecialOrder);
        }

        [HarmonyPostfix]
        private static void Postfix(ReasonScope? __state)
        {
            ExitReason(__state);
        }
    }

    /// <summary>触发器行动 AddFriendshipPoints 的好感度来源补丁。</summary>
    [HarmonyPatch(
        typeof(TriggerActionManager.DefaultActions),
        nameof(TriggerActionManager.DefaultActions.AddFriendshipPoints)
    )]
    private static class TriggerActionContextPatch
    {
        [HarmonyPrefix]
        private static void Prefix(out ReasonScope? __state)
        {
            __state = EnterReason(ReasonTriggerAction);
        }

        [HarmonyPostfix]
        private static void Postfix(ReasonScope? __state)
        {
            ExitReason(__state);
        }
    }

    /// <summary>社区中心公告板感谢信的好感度来源补丁。</summary>
    [HarmonyPatch(
        typeof(LetterViewerMenu),
        MethodType.Constructor,
        new[] { typeof(string), typeof(string), typeof(bool) }
    )]
    private static class MailReceiptContextPatch
    {
        [HarmonyPrefix]
        private static void Prefix(object[] __args, out ReasonScope? __state)
        {
            __state = null;
            if (
                __args.Length > 1
                && __args[1] is string mailTitle
                && mailTitle == "ccBulletinThankYou"
            )
            {
                __state = EnterReason(ReasonMail);
            }
        }

        [HarmonyPostfix]
        private static void Postfix(ReasonScope? __state)
        {
            ExitReason(__state);
        }
    }

    /// <summary>潘姆房屋升级的好感度来源补丁。</summary>
    [HarmonyPatch(typeof(Town), nameof(Town.DayUpdate))]
    private static class TownDayUpdateContextPatch
    {
        [HarmonyPrefix]
        private static void Prefix(out ReasonScope? __state)
        {
            __state = EnterReason(ReasonHouseUpgrade);
        }

        [HarmonyPostfix]
        private static void Postfix(ReasonScope? __state)
        {
            ExitReason(__state);
        }
    }

    /// <summary>离婚直接清零好感度的补丁。</summary>
    [HarmonyPatch(typeof(Farmer), nameof(Farmer.doDivorce))]
    private static class DivorcePatch
    {
        [HarmonyPrefix]
        private static void Prefix(Farmer __instance, out DivorceSnapshot? __state)
        {
            __state = null;
            if (
                Context.IsMultiplayer
                || Game1.player is null
                || !ReferenceEquals(__instance, Game1.player)
            )
            {
                return;
            }

            string? spouse = __instance.spouse;
            if (string.IsNullOrEmpty(spouse))
            {
                return;
            }

            if (!__instance.friendshipData.TryGetValue(spouse, out Friendship? friendship))
            {
                return;
            }

            if (friendship.Points == 0)
            {
                return;
            }

            __state = new DivorceSnapshot(
                spouse,
                ResolveNpcNameById(spouse),
                friendship.Points
            );
        }

        [HarmonyPostfix]
        private static void Postfix(Farmer __instance, DivorceSnapshot? __state)
        {
            if (__state is null || Context.IsMultiplayer)
            {
                return;
            }

            if (!__instance.friendshipData.TryGetValue(__state.NpcId, out Friendship? friendship))
            {
                return;
            }

            int after = friendship.Points;
            if (after == __state.FriendshipBefore)
            {
                return;
            }

            RaiseNpcFriendshipChanged(
                __state.NpcId,
                __state.NpcName,
                __state.FriendshipBefore,
                after,
                ReasonDivorce
            );
        }
    }

    /// <summary>一次好感度变化前的 NPC 与点数快照。</summary>
    private sealed class FriendshipChangeState
    {
        public FriendshipChangeState(
            string npcId,
            string npcName,
            int friendshipBefore,
            string changeReason
        )
        {
            NpcId = npcId;
            NpcName = npcName;
            FriendshipBefore = friendshipBefore;
            ChangeReason = changeReason;
        }

        public string NpcId { get; }

        public string NpcName { get; }

        public int FriendshipBefore { get; }

        public string ChangeReason { get; }
    }

    /// <summary>一次来源上下文切换前的来源快照。</summary>
    private sealed class ReasonScope
    {
        public ReasonScope(string? previousReason)
        {
            PreviousReason = previousReason;
        }

        public string? PreviousReason { get; }
    }

    /// <summary>一次 NPC 主动交互前的来源与枯萎花束分手快照。</summary>
    private sealed class TryToReceiveState
    {
        public TryToReceiveState(ReasonScope? reasonScope, BreakupSnapshot? breakup)
        {
            ReasonScope = reasonScope;
            Breakup = breakup;
        }

        public ReasonScope? ReasonScope { get; }

        public BreakupSnapshot? Breakup { get; }
    }

    /// <summary>枯萎花束分手前的好感度快照。</summary>
    private sealed class BreakupSnapshot
    {
        public BreakupSnapshot(string npcId, string npcName, int friendshipBefore)
        {
            NpcId = npcId;
            NpcName = npcName;
            FriendshipBefore = friendshipBefore;
        }

        public string NpcId { get; }

        public string NpcName { get; }

        public int FriendshipBefore { get; }
    }

    /// <summary>离婚前的好感度快照。</summary>
    private sealed class DivorceSnapshot
    {
        public DivorceSnapshot(string npcId, string npcName, int friendshipBefore)
        {
            NpcId = npcId;
            NpcName = npcName;
            FriendshipBefore = friendshipBefore;
        }

        public string NpcId { get; }

        public string NpcName { get; }

        public int FriendshipBefore { get; }
    }
}
