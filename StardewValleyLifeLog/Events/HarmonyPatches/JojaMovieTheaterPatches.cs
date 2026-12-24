using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Locations;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// Joja 购买电影院事件补丁。SMAPI 未提供电影院购买事件，因此通过 Harmony 在 <see cref="JojaMart"/> 的购买电影院处理方法执行前后检测本地玩家确认支付成功。
/// </summary>
[HarmonyPatch(typeof(JojaMart), "buyMovieTheater")]
internal static class JojaMovieTheaterPatches
{
    private const int MovieTheaterPrice = 500000;

    /// <summary>单人游戏中本地玩家在 JojaMart 成功支付费用购买电影院后触发。</summary>
    public static event EventHandler<MilestoneEventArgs>? JojaMovieTheaterPurchased;

    /// <summary>在购买处理前判断是否确认购买且金币充足，并记录支付前金币数量。</summary>
    [HarmonyPrefix]
    private static void Prefix(int response, out MovieTheaterPurchaseState? __state)
    {
        __state = null;
        if (
            Context.IsMultiplayer
            || Game1.player is null
            || response != 0
            || Game1.player.Money < MovieTheaterPrice
        )
        {
            return;
        }

        __state = new MovieTheaterPurchaseState(Game1.player.Money);
    }

    /// <summary>在确认实际扣除购买电影院费用后触发事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(MovieTheaterPurchaseState? __state)
    {
        if (__state is null || Context.IsMultiplayer || Game1.player is null)
        {
            return;
        }

        if (Game1.player.Money != __state.MoneyBefore - MovieTheaterPrice)
        {
            return;
        }

        JojaMovieTheaterPurchased?.Invoke(
            null,
            new MilestoneEventArgs(
                MilestoneEventArgs.CategoryJoja,
                null,
                null,
                null,
                null,
                "jojaMovieTheater",
                "电影院",
                Array.Empty<MilestoneRewardEventArgs>()
            )
        );
    }

    /// <summary>购买电影院支付前的金币数量快照。</summary>
    private sealed class MovieTheaterPurchaseState
    {
        public MovieTheaterPurchaseState(int moneyBefore)
        {
            MoneyBefore = moneyBefore;
        }

        public int MoneyBefore { get; }
    }
}
