using HarmonyLib;
using StardewModdingAPI;
using StardewValley.Quests;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 隐藏任务完成事件补丁。<see cref="SecretLostItemQuest"/> 重写了 <see cref="Quest.questComplete"/> 且未调用基类实现，因此通过 Harmony 单独在 <see cref="SecretLostItemQuest.questComplete"/> 执行前后检测完成状态变化。
/// </summary>
[HarmonyPatch(typeof(SecretLostItemQuest), nameof(SecretLostItemQuest.questComplete))]
internal static class SecretQuestCompletedPatches
{
    /// <summary>单人游戏中隐藏任务完成时触发。</summary>
    public static event EventHandler<QuestEventArgs>? QuestCompleted;

    /// <summary>在隐藏任务完成方法执行前记录任务是否已完成。</summary>
    [HarmonyPrefix]
    private static void Prefix(SecretLostItemQuest __instance, out bool __state)
    {
        __state = Context.IsMultiplayer || __instance.completed.Value;
    }

    /// <summary>在隐藏任务由未完成变为完成后触发 <see cref="QuestCompleted"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(SecretLostItemQuest __instance, bool __state)
    {
        if (__state || Context.IsMultiplayer || !__instance.completed.Value)
        {
            return;
        }

        string category = QuestCompletedPatches.GetQuestCategory(__instance);
        QuestCompleted?.Invoke(
            null,
            QuestCompletedPatches.CreateQuestEventArgs(
                __instance,
                category,
                QuestCompletedPatches.StatusCompleted,
                QuestCompletedPatches.CreateQuestRewards(__instance)
            )
        );
    }
}
