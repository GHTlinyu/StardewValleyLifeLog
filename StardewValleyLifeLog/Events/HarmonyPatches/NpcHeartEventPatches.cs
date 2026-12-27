using System.Globalization;
using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// NPC 红心事件补丁。SMAPI 未提供事件开始播放事件，因此通过 Harmony 在 <see cref="GameLocation.startEvent"/> 执行后解析事件数据中的好感度前置条件并触发事件。
/// </summary>
[HarmonyPatch(typeof(GameLocation), nameof(GameLocation.startEvent), new[] { typeof(Event) })]
internal static class NpcHeartEventPatches
{
    private const string EventsAssetPrefix = "Data\\Events\\";
    private const int HeartPointsPerLevel = 250;

    /// <summary>单人游戏中本地玩家开始播放带好感度前置条件的 NPC 事件时触发。</summary>
    public static event EventHandler<NpcHeartEventEventArgs>? NpcHeartEventStarted;

    /// <summary>在事件开始前记录当前是否允许开始事件。</summary>
    [HarmonyPrefix]
    private static void Prefix(out bool __state)
    {
        __state = !Context.IsMultiplayer
            && Game1.player is not null
            && !Game1.eventUp
            && !Game1.eventOver;
    }

    /// <summary>在事件开始后解析事件数据中的好感度前置条件并触发 <see cref="NpcHeartEventStarted"/>。</summary>
    [HarmonyPostfix]
    private static void Postfix(GameLocation __instance, Event? evt, bool __state)
    {
        if (!__state || Context.IsMultiplayer || evt is null)
        {
            return;
        }

        if (!ReferenceEquals(__instance.currentEvent, evt) || !Game1.eventUp)
        {
            return;
        }

        if (evt.isFestival || evt.isWedding || evt.isMemory)
        {
            return;
        }

        string? assetName = evt.fromAssetName;
        if (
            string.IsNullOrWhiteSpace(assetName)
            || string.IsNullOrWhiteSpace(evt.id)
            || !assetName
                .Replace('/', '\\')
                .StartsWith(EventsAssetPrefix, StringComparison.OrdinalIgnoreCase)
        )
        {
            return;
        }

        if (!Game1.content.DoesAssetExist<Dictionary<string, string>>(assetName))
        {
            return;
        }

        Dictionary<string, string>? eventData = Game1.content.Load<
            Dictionary<string, string>
        >(assetName);
        if (eventData is null)
        {
            return;
        }

        List<NpcHeartEventNpcEventArgs>? npcs = null;
        foreach (KeyValuePair<string, string> entry in eventData)
        {
            string[] eventKeyParts = Event.SplitPreconditions(entry.Key);
            if (
                eventKeyParts.Length == 0
                || !string.Equals(eventKeyParts[0], evt.id, StringComparison.Ordinal)
            )
            {
                continue;
            }

            List<NpcHeartEventNpcEventArgs> parsed = ParseFriendshipNpcs(eventKeyParts);
            if (parsed.Count > 0)
            {
                npcs = parsed;
                break;
            }
        }

        if (npcs is null)
        {
            return;
        }

        NpcHeartEventStarted?.Invoke(
            null,
            new NpcHeartEventEventArgs(evt.id, npcs)
        );
    }

    /// <summary>从事件键的各前置条件中解析所有非取反的 <c>f &lt;NPC&gt; &lt;好感度点数&gt;</c> 条件。</summary>
    private static List<NpcHeartEventNpcEventArgs> ParseFriendshipNpcs(string[] eventKeyParts)
    {
        List<NpcHeartEventNpcEventArgs> npcs = new();
        HashSet<string> seenNpcIds = new(StringComparer.Ordinal);
        for (int i = 1; i < eventKeyParts.Length; i++)
        {
            string precondition = eventKeyParts[i].Trim();
            if (precondition.Length == 0 || precondition.StartsWith('!'))
            {
                continue;
            }

            string[] tokens = ArgUtility.SplitBySpaceQuoteAware(precondition);
            if (
                tokens.Length < 3
                || !string.Equals(tokens[0], "f", StringComparison.Ordinal)
            )
            {
                continue;
            }

            string npcId = tokens[1];
            if (
                string.IsNullOrWhiteSpace(npcId)
                || !int.TryParse(
                    tokens[2],
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out int heartPoints
                )
                || heartPoints < 0
                || !seenNpcIds.Add(npcId)
            )
            {
                continue;
            }

            string npcName = NPC.GetDisplayName(npcId);
            if (string.IsNullOrWhiteSpace(npcName))
            {
                npcName = npcId;
            }

            npcs.Add(
                new NpcHeartEventNpcEventArgs(
                    npcId,
                    npcName,
                    heartPoints,
                    heartPoints / HeartPointsPerLevel
                )
            );
        }

        return npcs;
    }
}
