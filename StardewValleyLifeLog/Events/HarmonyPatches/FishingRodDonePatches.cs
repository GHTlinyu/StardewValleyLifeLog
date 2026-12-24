using HarmonyLib;
using StardewValley;
using StardewValley.Tools;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 钓鱼结束补丁。SMAPI 未提供提前收杆与鱼逃脱结果事件，因此通过 Harmony 在 <see cref="FishingRod.doneFishing"/> 执行前根据当前钓鱼状态获取失败与逃脱结果。
/// </summary>
[HarmonyPatch(typeof(FishingRod), nameof(FishingRod.doneFishing))]
internal static class FishingRodDonePatches
{
    /// <summary>本地玩家提前收杆失败或鱼逃脱后触发。</summary>
    public static event EventHandler<FishCaughtEventArgs>? FishCaught;

    /// <summary>在钓鱼结束前判断失败或鱼逃脱并触发 <see cref="FishCaught"/> 事件。</summary>
    [HarmonyPrefix]
    private static void Prefix(FishingRod __instance, Farmer? who)
    {
        if (!ReferenceEquals(who, Game1.player))
        {
            return;
        }

        FishingSession? session = FishingRodTickPatches.CurrentSession;
        if (
            session is null
            || session.Completed
            || session.SuccessCaptured
            || !ReferenceEquals(session.Rod, __instance)
        )
        {
            return;
        }

        string category = session.MinigameStarted
            ? FishingRodTickPatches.EscapedCategory
            : FishingRodTickPatches.FailedCategory;
        session.Completed = true;
        FishCaught?.Invoke(
            null,
            FishingRodTickPatches.CreateOutcomeEventArgs(category)
        );
    }
}
