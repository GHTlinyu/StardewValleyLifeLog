using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Locations;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// Joja 会员入会事件补丁。SMAPI 未提供 Joja 会员购买事件，因此通过 Harmony 在 <see cref="JojaMart.answerDialogue"/> 执行前后检测本地玩家确认支付入会费用成功。
/// </summary>
[HarmonyPatch(typeof(JojaMart), nameof(JojaMart.answerDialogue))]
internal static class JojaMembershipPatches
{
    /// <summary>单人游戏中本地玩家成功支付费用成为 Joja 会员后触发。</summary>
    public static event EventHandler<MilestoneEventArgs>? JojaMembershipPurchased;

    /// <summary>在对话回答处理前判断是否为入会确认且金币充足，并记录支付前金币数量。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        JojaMart __instance,
        Response answer,
        out MembershipPurchaseState? __state
    )
    {
        __state = null;
        if (Context.IsMultiplayer || Game1.player is null)
        {
            return;
        }

        bool isSignUpConfirmation =
            __instance.lastQuestionKey is not null
            && __instance.afterQuestion is null
            && ArgUtility.SplitBySpaceAndGet(__instance.lastQuestionKey, 0)
                + "_"
                + answer.responseKey
                == "JojaSignUp_Yes";
        if (
            !isSignUpConfirmation
            || Game1.player.Money < JojaMart.JojaMembershipPrice
        )
        {
            return;
        }

        __state = new MembershipPurchaseState(Game1.player.Money);
    }

    /// <summary>在确认实际扣除入会费用后触发 Joja 会员里程碑事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(MembershipPurchaseState? __state)
    {
        if (__state is null || Context.IsMultiplayer || Game1.player is null)
        {
            return;
        }

        if (
            Game1.player.Money
            != __state.MoneyBefore - JojaMart.JojaMembershipPrice
        )
        {
            return;
        }

        JojaMembershipPurchased?.Invoke(
            null,
            new MilestoneEventArgs(
                MilestoneEventArgs.CategoryJoja,
                null,
                null,
                null,
                null,
                "jojaMember",
                "Joja 会员",
                Array.Empty<MilestoneRewardEventArgs>()
            )
        );
    }

    /// <summary>入会支付前的金币数量快照。</summary>
    private sealed class MembershipPurchaseState
    {
        public MembershipPurchaseState(int moneyBefore)
        {
            MoneyBefore = moneyBefore;
        }

        public int MoneyBefore { get; }
    }
}
