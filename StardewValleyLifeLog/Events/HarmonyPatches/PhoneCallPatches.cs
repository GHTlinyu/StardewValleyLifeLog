using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValley.GameData;
using StardewValley.Objects;
using StardewValley.TokenizableStrings;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 通电话事件补丁。SMAPI 未提供电话外拨与来电事件，因此通过 Harmony 在电话选项确认、拨通无子菜单号码以及接听来电时触发事件。
/// </summary>
[HarmonyPatch(
    typeof(GameLocation),
    nameof(GameLocation.answerDialogueAction),
    new[] { typeof(string), typeof(string[]) }
)]
internal static class PhoneCallPatches
{
    private const string CategoryOutgoing = "outgoing";
    private const string CategoryIncoming = "incoming";
    private const string TelephonePrefix = "telephone_";
    private const string SaloonCallId = "Saloon";
    private const string AdventureGuildCallId = "AdventureGuild";
    private const string IncomingPhoneCallsAsset = "Data\\IncomingPhoneCalls";

    private static readonly Dictionary<string, string> OutgoingActionNames = new()
    {
        ["Carpenter_ShopStock"] = "查看商店库存",
        ["Carpenter_HouseCost"] = "查看房屋升级费用",
        ["Carpenter_BuildingCost"] = "查看建筑升级费用",
        ["Blacksmith_UpgradeCost"] = "查看工具升级费用",
        ["SeedShop_CheckSeedStock"] = "查看商店库存",
        ["AnimalShop_CheckAnimalPrices"] = "查看家畜价格",
        ["Saloon"] = "询问营业与今日菜品",
        ["AdventureGuild"] = "找回矿洞丢失物品",
    };

    private static readonly Dictionary<string, string> IncomingCallActionNames = new()
    {
        ["0"] = "询问农场有没有猪",
        ["1"] = "关心农场近况",
        ["2"] = "感谢光顾并宣传商店",
        ["3"] = "听不懂的预录留言",
        ["4"] = "感谢酱料",
        ["5"] = "推销帽子",
        ["6"] = "诡异低语",
        ["7"] = "Joja 退款骗局",
    };

    /// <summary>单人游戏中本地玩家完成电话外拨或接听来电后触发。</summary>
    public static event EventHandler<PhoneCallEventArgs>? PhoneCallOccurred;

    /// <summary>电话第二级事项选项确认后触发外拨事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(string? questionAndAnswer, bool __result)
    {
        if (
            Context.IsMultiplayer
            || !__result
            || Game1.player is null
            || string.IsNullOrWhiteSpace(questionAndAnswer)
        )
        {
            return;
        }

        if (!questionAndAnswer.StartsWith(TelephonePrefix, StringComparison.Ordinal))
        {
            return;
        }

        string actionId = questionAndAnswer.Substring(TelephonePrefix.Length);
        if (
            string.IsNullOrWhiteSpace(actionId)
            || actionId == "HangUp"
            || actionId.EndsWith("_HangUp", StringComparison.Ordinal)
        )
        {
            return;
        }

        int separatorIndex = actionId.IndexOf('_');
        if (separatorIndex <= 0)
        {
            return;
        }

        string callId = actionId.Substring(0, separatorIndex);
        string? npcId = ResolveOutgoingNpcId(callId);
        if (npcId is null)
        {
            return;
        }

        string actionName = OutgoingActionNames.TryGetValue(actionId, out string? name)
            ? name
            : actionId;
        RaiseOutgoingCall(npcId, actionId, actionName);
    }

    /// <summary>无第二级事项选项的电话号码拨通补丁。</summary>
    [HarmonyPatch(
        typeof(DefaultPhoneHandler),
        nameof(DefaultPhoneHandler.TryHandleOutgoingCall),
        new[] { typeof(string) }
    )]
    private static class DirectOutgoingCallPatch
    {
        /// <summary>Gus 与 Marlon 号码拨通后触发外拨事件。</summary>
        [HarmonyPostfix]
        private static void Postfix(string? callId, bool __result)
        {
            if (
                Context.IsMultiplayer
                || !__result
                || Game1.player is null
                || string.IsNullOrWhiteSpace(callId)
            )
            {
                return;
            }

            if (callId != SaloonCallId && callId != AdventureGuildCallId)
            {
                return;
            }

            string? npcId = ResolveOutgoingNpcId(callId);
            if (npcId is null)
            {
                return;
            }

            string actionName = OutgoingActionNames.TryGetValue(callId, out string? name)
                ? name
                : callId;
            RaiseOutgoingCall(npcId, callId, actionName);
        }
    }

    /// <summary>接听来电补丁。</summary>
    [HarmonyPatch(
        typeof(Phone),
        nameof(Phone.HandleIncomingCall),
        new[] { typeof(string) }
    )]
    private static class IncomingCallPatch
    {
        /// <summary>本地玩家成功接听来电后触发来电事件。</summary>
        [HarmonyPostfix]
        private static void Postfix(string? callId, bool __result)
        {
            if (
                Context.IsMultiplayer
                || !__result
                || Game1.player is null
                || string.IsNullOrWhiteSpace(callId)
            )
            {
                return;
            }

            (string? npcId, string? npcName) = ResolveIncomingCaller(callId);
            string actionName = IncomingCallActionNames.TryGetValue(callId, out string? name)
                ? name
                : (!string.IsNullOrWhiteSpace(npcName) ? npcName : callId);
            RaiseCall(CategoryIncoming, npcId, npcName, callId, actionName);
        }
    }

    /// <summary>将外拨号码标识映射为被叫 NPC 内部名。</summary>
    private static string? ResolveOutgoingNpcId(string callId)
    {
        return callId switch
        {
            "Carpenter" => "Robin",
            "Blacksmith" => "Clint",
            "SeedShop" => "Pierre",
            "AnimalShop" => "Marnie",
            "Saloon" => "Gus",
            "AdventureGuild" => "Marlon",
            _ => null,
        };
    }

    /// <summary>读取来电人信息；无法识别来电人或来电数据时对应字段为 <c>null</c>。</summary>
    private static (string? NpcId, string? NpcName) ResolveIncomingCaller(string callId)
    {
        IncomingPhoneCallData? callData = GetIncomingCallData(callId);
        if (callData is null)
        {
            return (null, null);
        }

        string? npcId = string.IsNullOrWhiteSpace(callData.FromNpc)
            ? null
            : callData.FromNpc;
        string? npcName = null;
        if (npcId is not null)
        {
            string displayName = NPC.GetDisplayName(npcId);
            npcName = string.IsNullOrWhiteSpace(displayName) ? npcId : displayName;
        }

        string? fromDisplayName = ParseDisplayName(callData.FromDisplayName);
        if (fromDisplayName is not null)
        {
            npcName = fromDisplayName;
        }

        return (npcId, npcName);
    }

    /// <summary>读取原版来电数据定义；资产不存在或找不到来电时返回 <c>null</c>。</summary>
    private static IncomingPhoneCallData? GetIncomingCallData(string callId)
    {
        if (
            !Game1.content.DoesAssetExist<Dictionary<string, IncomingPhoneCallData>>(
                IncomingPhoneCallsAsset
            )
        )
        {
            return null;
        }

        Dictionary<string, IncomingPhoneCallData>? calls = Game1.content.Load<
            Dictionary<string, IncomingPhoneCallData>
        >(IncomingPhoneCallsAsset);
        if (calls is null || !calls.TryGetValue(callId, out IncomingPhoneCallData? callData))
        {
            return null;
        }

        return callData;
    }

    /// <summary>解析来电显示名称文本中的游戏令牌。</summary>
    private static string? ParseDisplayName(string? text)
    {
        string input = text ?? string.Empty;
        if (string.IsNullOrWhiteSpace(input))
        {
            return null;
        }

        string parsed = TokenParser.ParseText(input) ?? string.Empty;
        return string.IsNullOrWhiteSpace(parsed) ? null : parsed;
    }

    /// <summary>读取被叫 NPC 显示名称并触发外拨事件。</summary>
    private static void RaiseOutgoingCall(string npcId, string actionId, string actionName)
    {
        string npcName = NPC.GetDisplayName(npcId);
        if (string.IsNullOrWhiteSpace(npcName))
        {
            npcName = npcId;
        }

        RaiseCall(CategoryOutgoing, npcId, npcName, actionId, actionName);
    }

    /// <summary>触发通电话事件。</summary>
    private static void RaiseCall(
        string category,
        string? npcId,
        string? npcName,
        string actionId,
        string actionName
    )
    {
        PhoneCallOccurred?.Invoke(
            null,
            new PhoneCallEventArgs(category, npcId, npcName, actionId, actionName)
        );
    }
}
