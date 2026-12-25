using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValleyLifeLog.Events.Models;
using SObject = StardewValley.Object;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// NPC 送礼事件补丁（receiveGift 流程）。SMAPI 未提供 NPC 收礼事件，因此通过 Harmony 在 <see cref="NPC.receiveGift"/> 执行前后记录 NPC、礼物、喜好反应与回应文本。
/// </summary>
[HarmonyPatch(typeof(NPC), nameof(NPC.receiveGift))]
internal static class NpcGiftPatches
{
    /// <summary>单人游戏中本地玩家向 NPC 成功送出礼物后触发。</summary>
    public static event EventHandler<NpcGiftEventArgs>? NpcGiftGiven;

    /// <summary>在 NPC 收礼处理前记录 NPC、礼物与喜好反应。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        NPC __instance,
        SObject? o,
        Farmer? giver,
        bool showResponse,
        out NpcGiftState? __state
    )
    {
        __state = null;
        if (
            Context.IsMultiplayer
            || Game1.player is null
            || giver is null
            || !ReferenceEquals(giver, Game1.player)
            || o is null
            || !__instance.CanReceiveGifts()
        )
        {
            return;
        }

        string itemId = o.QualifiedItemId;
        if (string.IsNullOrEmpty(itemId))
        {
            itemId = o.ItemId;
        }

        if (string.IsNullOrEmpty(itemId))
        {
            return;
        }

        string itemName = string.IsNullOrEmpty(o.DisplayName) ? itemId : o.DisplayName;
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

        int taste = __instance.getGiftTasteForThisItem(o);
        __state = new NpcGiftState(
            npcId,
            npcName,
            itemId,
            itemName,
            o.Quality,
            MapReaction(taste),
            showResponse
        );
    }

    /// <summary>在 NPC 收礼处理后读取实际回应文本并触发事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(NPC __instance, NpcGiftState? __state)
    {
        if (__state is null || Context.IsMultiplayer)
        {
            return;
        }

        string? responseText = null;
        if (__state.CaptureResponse && __instance.CurrentDialogue.Count > 0)
        {
            string text = __instance.CurrentDialogue.Peek().getCurrentDialogue();
            if (!string.IsNullOrEmpty(text))
            {
                responseText = text;
            }
        }

        NpcGiftGiven?.Invoke(
            null,
            new NpcGiftEventArgs(
                __state.NpcId,
                __state.NpcName,
                __state.ItemId,
                __state.ItemName,
                __state.Quality,
                __state.Reaction,
                responseText
            )
        );
    }

    /// <summary>把 NPC 礼物喜好数值映射为 reaction 字符串。</summary>
    private static string MapReaction(int taste)
    {
        return taste switch
        {
            NPC.gift_taste_love => "love",
            NPC.gift_taste_like => "like",
            NPC.gift_taste_dislike => "dislike",
            NPC.gift_taste_hate => "hate",
            NPC.gift_taste_stardroptea => "special",
            NPC.gift_taste_neutral => "neutral",
            _ => "neutral",
        };
    }

    /// <summary>一次 NPC 收礼前的礼物与回应捕获状态。</summary>
    private sealed class NpcGiftState
    {
        public NpcGiftState(
            string npcId,
            string npcName,
            string itemId,
            string itemName,
            int quality,
            string reaction,
            bool captureResponse
        )
        {
            NpcId = npcId;
            NpcName = npcName;
            ItemId = itemId;
            ItemName = itemName;
            Quality = quality;
            Reaction = reaction;
            CaptureResponse = captureResponse;
        }

        public string NpcId { get; }

        public string NpcName { get; }

        public string ItemId { get; }

        public string ItemName { get; }

        public int Quality { get; }

        public string Reaction { get; }

        public bool CaptureResponse { get; }
    }
}
