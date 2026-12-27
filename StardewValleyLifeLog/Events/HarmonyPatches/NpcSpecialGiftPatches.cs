using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValleyLifeLog.Events.Models;
using SObject = StardewValley.Object;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// NPC 送礼事件补丁（花束与美人鱼吊坠）。SMAPI 未提供接受花束或美人鱼吊坠事件，因此通过 Harmony 在 <see cref="NPC.tryToReceiveActiveObject"/> 执行前后检测成功接受花束或美人鱼吊坠并记录。
/// </summary>
[HarmonyPatch(typeof(NPC), nameof(NPC.tryToReceiveActiveObject))]
internal static class NpcSpecialGiftPatches
{
    private const string BouquetItemId = "(O)458";
    private const string MermaidPendantItemId = "(O)460";

    /// <summary>单人游戏中本地玩家向 NPC 成功赠送花束或美人鱼吊坠后触发。</summary>
    public static event EventHandler<NpcGiftEventArgs>? NpcGiftGiven;

    /// <summary>在交互处理前识别花束或美人鱼吊坠并记录交互前的关系状态与物品信息。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        NPC __instance,
        Farmer? who,
        bool probe,
        out SpecialGiftState? __state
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
        if (activeObject is null)
        {
            return;
        }

        string itemId = activeObject.QualifiedItemId;
        if (itemId != BouquetItemId && itemId != MermaidPendantItemId)
        {
            return;
        }

        who.friendshipData.TryGetValue(__instance.Name, out Friendship? friendship);
        string itemName = string.IsNullOrEmpty(activeObject.DisplayName)
            ? itemId
            : activeObject.DisplayName;
        string npcId = __instance.Name;
        string npcName = __instance.displayName;
        if (string.IsNullOrEmpty(npcName))
        {
            npcName = NPC.GetDisplayName(npcId);
        }

        if (string.IsNullOrEmpty(npcName))
        {
            npcName = npcId;
        }

        __state = new SpecialGiftState(
            npcId,
            npcName,
            itemId,
            itemName,
            activeObject.Quality,
            friendship?.Status
        );
    }

    /// <summary>在交互处理后检测花束或美人鱼吊坠是否被成功接受并触发事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(
        NPC __instance,
        Farmer? who,
        bool __result,
        SpecialGiftState? __state
    )
    {
        if (
            __state is null
            || !__result
            || Context.IsMultiplayer
            || who is null
            || !ReferenceEquals(who, Game1.player)
        )
        {
            return;
        }

        who.friendshipData.TryGetValue(__instance.Name, out Friendship? friendship);
        if (friendship is null)
        {
            return;
        }

        bool accepted = __state.ItemId == BouquetItemId
            ? friendship.Status == FriendshipStatus.Dating
                && __state.StatusBefore != FriendshipStatus.Dating
            : friendship.Status == FriendshipStatus.Engaged
                && __state.StatusBefore != FriendshipStatus.Engaged
                && who.spouse == __instance.Name;
        if (!accepted)
        {
            return;
        }

        NpcGiftGiven?.Invoke(
            null,
            new NpcGiftEventArgs(
                __state.NpcId,
                __state.NpcName,
                __state.ItemId,
                __state.ItemName,
                __state.Quality,
                "special",
                null
            )
        );
    }

    /// <summary>一次花束或美人鱼吊坠交互前的状态快照。</summary>
    private sealed class SpecialGiftState
    {
        public SpecialGiftState(
            string npcId,
            string npcName,
            string itemId,
            string itemName,
            int quality,
            FriendshipStatus? statusBefore
        )
        {
            NpcId = npcId;
            NpcName = npcName;
            ItemId = itemId;
            ItemName = itemName;
            Quality = quality;
            StatusBefore = statusBefore;
        }

        public string NpcId { get; }

        public string NpcName { get; }

        public string ItemId { get; }

        public string ItemName { get; }

        public int Quality { get; }

        public FriendshipStatus? StatusBefore { get; }
    }
}
