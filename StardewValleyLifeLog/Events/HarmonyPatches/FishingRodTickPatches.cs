using System.Diagnostics;
using HarmonyLib;
using Microsoft.Xna.Framework;
using StardewValley;
using StardewValley.Menus;
using StardewValley.Tools;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 钓鱼状态补丁。SMAPI 未提供钓鱼起竿与错过咬钩等结果事件，因此通过 Harmony 在 <see cref="FishingRod.tickUpdate"/> 前后跟踪本次钓鱼状态并获取未进入小游戏的失败结果。
/// </summary>
[HarmonyPatch(typeof(FishingRod), nameof(FishingRod.tickUpdate))]
internal static class FishingRodTickPatches
{
    internal const string SuccessCategory = "success";
    internal const string EscapedCategory = "escaped";
    internal const string FailedCategory = "failed";

    /// <summary>本地玩家钓鱼失败或鱼逃脱后触发。</summary>
    public static event EventHandler<FishCaughtEventArgs>? FishCaught;

    /// <summary>当前本地玩家的钓鱼会话状态。</summary>
    internal static FishingSession? CurrentSession { get; private set; }

    /// <summary>在每次钓鱼更新前记录本次钓鱼状态并开始计时。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        FishingRod __instance,
        GameTime time,
        Farmer who,
        out FishingTickState? __state
    )
    {
        __state = null;
        if (!ReferenceEquals(who, Game1.player))
        {
            return;
        }

        FishingSession? session = CurrentSession;
        if (__instance.isTimingCast)
        {
            if (
                session is null
                || session.Completed
                || session.TimingCastEnded
                || !ReferenceEquals(session.Rod, __instance)
            )
            {
                session = new FishingSession(__instance);
                CurrentSession = session;
            }
        }

        if (session is null || !ReferenceEquals(session.Rod, __instance))
        {
            return;
        }

        if (!__instance.isTimingCast)
        {
            session.TimingCastEnded = true;
        }

        if (session.Completed)
        {
            return;
        }

        __state = new FishingTickState(
            session,
            __instance.isNibbling,
            __instance.castedButBobberStillInAir
        );
    }

    /// <summary>在钓鱼状态更新后检测小游戏开始、错过咬钩与空竿。</summary>
    [HarmonyPostfix]
    private static void Postfix(FishingRod __instance, FishingTickState? __state)
    {
        if (__state is null)
        {
            return;
        }

        FishingSession session = __state.Session;
        if (session.Completed)
        {
            return;
        }

        if (!session.MinigameStarted && Game1.activeClickableMenu is BobberBar)
        {
            session.MinigameStarted = true;
        }

        if (session.SuccessCaptured)
        {
            return;
        }

        bool missedNibble =
            __state.WasNibbling
            && !__instance.isNibbling
            && !__instance.hit
            && !__instance.isReeling
            && __instance.isFishing;
        if (missedNibble)
        {
            FishCaught?.Invoke(null, CreateOutcomeEventArgs(FailedCategory));
        }

        bool emptyCast =
            __state.WasCastedInAir
            && !__instance.castedButBobberStillInAir
            && !__instance.isFishing
            && !__instance.isReeling
            && !__instance.pullingOutOfWater
            && !__instance.fishCaught
            && !__instance.showingTreasure
            && !__instance.hit
            && !__instance.isNibbling
            && !__instance.isCasting
            && !__instance.isTimingCast;
        if (emptyCast)
        {
            session.Completed = true;
            FishCaught?.Invoke(null, CreateOutcomeEventArgs(FailedCategory));
        }
    }

    /// <summary>创建失败或鱼逃脱的事件数据。</summary>
    internal static FishCaughtEventArgs CreateOutcomeEventArgs(string category)
    {
        return new FishCaughtEventArgs(
            category,
            null,
            null,
            0,
            0,
            null,
            false,
            false,
            null,
            Array.Empty<FishCaughtTreasureEventArgs>()
        );
    }

    /// <summary>一次钓鱼更新的状态快照。</summary>
    private sealed class FishingTickState
    {
        public FishingTickState(
            FishingSession session,
            bool wasNibbling,
            bool wasCastedInAir
        )
        {
            Session = session;
            WasNibbling = wasNibbling;
            WasCastedInAir = wasCastedInAir;
        }

        public FishingSession Session { get; }

        public bool WasNibbling { get; }

        public bool WasCastedInAir { get; }
    }
}

/// <summary>一次本地玩家钓鱼会话的状态。</summary>
internal sealed class FishingSession
{
    public FishingSession(FishingRod rod)
    {
        Rod = rod;
        StartTimestamp = Stopwatch.GetTimestamp();
    }

    public FishingRod Rod { get; }

    public long StartTimestamp { get; }

    public bool TimingCastEnded { get; set; }

    public bool MinigameStarted { get; set; }

    public bool SuccessCaptured { get; set; }

    public bool Completed { get; set; }

    public FishCaughtEventArgs? PendingTreasureSuccess { get; set; }

    public double GetElapsedSeconds()
    {
        double elapsed =
            (Stopwatch.GetTimestamp() - StartTimestamp) / (double)Stopwatch.Frequency;
        return Math.Round(elapsed, 2);
    }
}
