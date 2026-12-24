using HarmonyLib;
using StardewValley;
using StardewValley.Extensions;
using StardewValley.Tools;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 钓鱼成功补丁。SMAPI 未提供钓起结果事件，因此通过 Harmony 在 <see cref="FishingRod.pullFishFromWater"/> 执行前获取成功钓鱼的物品、数量、品质、尺寸、完美状态与耗时。
/// </summary>
[HarmonyPatch(typeof(FishingRod), nameof(FishingRod.pullFishFromWater))]
internal static class FishingRodPullPatches
{
    /// <summary>本地玩家成功钓起物品后触发。</summary>
    public static event EventHandler<FishCaughtEventArgs>? FishCaught;

    /// <summary>在钓起处理前记录成功结果，非宝箱钓获立即触发事件，宝箱钓获等待宝箱内容生成后触发。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        FishingRod __instance,
        string fishId,
        int fishSize,
        int fishQuality,
        bool treasureCaught,
        bool wasPerfect,
        bool fromFishPond,
        int numCaught
    )
    {
        if (!ReferenceEquals(__instance.lastUser, Game1.player))
        {
            return;
        }

        FishingSession? session = FishingRodTickPatches.CurrentSession;
        FishingSession? activeSession =
            session is not null
            && ReferenceEquals(session.Rod, __instance)
            && !session.Completed
            && !session.SuccessCaptured
                ? session
                : null;

        if (fromFishPond)
        {
            if (activeSession is not null)
            {
                activeSession.SuccessCaptured = true;
                activeSession.Completed = true;
            }

            return;
        }

        int finalQuality = fishQuality;
        if (finalQuality >= 2 && wasPerfect)
        {
            finalQuality = 4;
        }
        else if (finalQuality >= 1 && wasPerfect)
        {
            finalQuality = 2;
        }

        if (finalQuality < 0)
        {
            finalQuality = 0;
        }

        Item item = ItemRegistry.Create(fishId);
        string itemId = string.IsNullOrEmpty(item.QualifiedItemId)
            ? fishId
            : item.QualifiedItemId;
        string itemName = string.IsNullOrEmpty(item.DisplayName)
            ? itemId
            : item.DisplayName;
        int quantity =
            item.HasTypeObject()
            && itemId != "(O)79"
            && itemId != "(O)842"
            && numCaught > 0
                ? numCaught
                : 1;
        int? size = fishSize >= 0 ? (int)Math.Round(fishSize * 2.54) : null;
        double? durationSeconds = session is not null && ReferenceEquals(session.Rod, __instance)
            ? session.GetElapsedSeconds()
            : null;

        FishCaughtEventArgs eventArgs = new(
            FishingRodTickPatches.SuccessCategory,
            itemId,
            itemName,
            quantity,
            finalQuality,
            size,
            wasPerfect,
            treasureCaught,
            durationSeconds,
            Array.Empty<FishCaughtTreasureEventArgs>()
        );

        if (activeSession is not null)
        {
            activeSession.SuccessCaptured = true;
        }

        if (treasureCaught)
        {
            if (session is not null && ReferenceEquals(session.Rod, __instance))
            {
                session.PendingTreasureSuccess = eventArgs;
            }

            return;
        }

        if (session is not null && ReferenceEquals(session.Rod, __instance))
        {
            session.Completed = true;
        }

        FishCaught?.Invoke(null, eventArgs);
    }
}
