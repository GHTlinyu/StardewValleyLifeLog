using HarmonyLib;
using StardewModdingAPI;
using StardewValley.SpecialOrders;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 特别订单完成事件补丁。SMAPI 未提供特别订单完成事件，因此通过 Harmony 在 <see cref="SpecialOrder.CheckCompletion"/> 执行前后检测订单由进行中变为完成。
/// </summary>
[HarmonyPatch(typeof(SpecialOrder), nameof(SpecialOrder.CheckCompletion))]
internal static class SpecialOrderCompletedPatches
{
    /// <summary>单人游戏中特别订单完成时触发。</summary>
    public static event EventHandler<QuestEventArgs>? QuestCompleted;

    /// <summary>在完成检查前记录订单状态。</summary>
    [HarmonyPrefix]
    private static void Prefix(SpecialOrder __instance, out SpecialOrderStatus __state)
    {
        __state = __instance.questState.Value;
    }

    /// <summary>在订单由进行中变为完成后触发 <see cref="QuestCompleted"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(SpecialOrder __instance, SpecialOrderStatus __state)
    {
        if (
            Context.IsMultiplayer
            || __state != SpecialOrderStatus.InProgress
            || __instance.questState.Value != SpecialOrderStatus.Complete
        )
        {
            return;
        }

        QuestCompleted?.Invoke(
            null,
            QuestCompletedPatches.CreateSpecialOrderEventArgs(
                __instance,
                QuestCompletedPatches.StatusCompleted
            )
        );
    }
}
