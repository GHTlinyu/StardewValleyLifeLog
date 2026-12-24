using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Quests;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 任务到期失败事件补丁。SMAPI 未提供任务到期失败事件，因此通过 Harmony 在 <see cref="Farmer.dayupdate"/> 执行前后对比任务日志检测因到期被移除的未完成任务。
/// </summary>
[HarmonyPatch(typeof(Farmer), nameof(Farmer.dayupdate))]
internal static class QuestExpiredPatches
{
    /// <summary>单人游戏中任务因到期未完成被移出任务日志后触发。</summary>
    public static event EventHandler<QuestEventArgs>? QuestFailed;

    /// <summary>在日更新前记录本地玩家当前任务日志。</summary>
    [HarmonyPrefix]
    private static void Prefix(Farmer __instance, out List<Quest>? __state)
    {
        __state = null;
        if (
            Context.IsMultiplayer
            || Game1.player is null
            || !ReferenceEquals(__instance, Game1.player)
        )
        {
            return;
        }

        __state = __instance.questLog.ToList();
    }

    /// <summary>在日更新后检测到期被移除的未完成任务并触发 <see cref="QuestFailed"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(Farmer __instance, List<Quest>? __state)
    {
        if (__state is null)
        {
            return;
        }

        foreach (Quest quest in __state)
        {
            if (__instance.questLog.Any(q => ReferenceEquals(q, quest)))
            {
                continue;
            }

            if (quest.completed.Value || quest.daysLeft.Value > 0)
            {
                continue;
            }

            string category = QuestCompletedPatches.GetQuestCategory(quest);
            QuestFailed?.Invoke(
                null,
                QuestCompletedPatches.CreateQuestEventArgs(
                    quest,
                    category,
                    QuestCompletedPatches.StatusFailed
                )
            );
        }
    }
}
