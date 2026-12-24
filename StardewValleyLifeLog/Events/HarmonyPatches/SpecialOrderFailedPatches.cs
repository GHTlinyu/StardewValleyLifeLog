using HarmonyLib;
using StardewModdingAPI;
using StardewValley.SpecialOrders;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 特别订单失败事件补丁。SMAPI 未提供特别订单失败事件，因此通过 Harmony 在 <see cref="SpecialOrder.OnFail"/> 执行前后检测订单由进行中变为失败。
/// </summary>
[HarmonyPatch(typeof(SpecialOrder), nameof(SpecialOrder.OnFail))]
internal static class SpecialOrderFailedPatches
{
    /// <summary>单人游戏中特别订单到期或触发失败条件时触发。</summary>
    public static event EventHandler<QuestEventArgs>? QuestFailed;

    /// <summary>在订单失败处理前记录订单状态。</summary>
    [HarmonyPrefix]
    private static void Prefix(SpecialOrder __instance, out SpecialOrderStatus __state)
    {
        __state = __instance.questState.Value;
    }

    /// <summary>在订单由进行中变为失败后触发 <see cref="QuestFailed"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(SpecialOrder __instance, SpecialOrderStatus __state)
    {
        if (
            Context.IsMultiplayer
            || __state != SpecialOrderStatus.InProgress
            || __instance.questState.Value != SpecialOrderStatus.Failed
        )
        {
            return;
        }

        QuestFailed?.Invoke(
            null,
            QuestCompletedPatches.CreateSpecialOrderEventArgs(
                __instance,
                QuestCompletedPatches.StatusFailed
            )
        );
    }
}
