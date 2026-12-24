using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Menus;
using StardewValley.Quests;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 任务取消事件补丁。玩家可在任务日志界面取消可取消的任务，因此通过 Harmony 在 <see cref="QuestLog.receiveLeftClick"/> 执行前后对比任务日志检测被取消移除的未完成任务。
/// </summary>
[HarmonyPatch(typeof(QuestLog), nameof(QuestLog.receiveLeftClick))]
internal static class DailyQuestCancelledPatches
{
    /// <summary>单人游戏中玩家在任务日志取消任务后触发。</summary>
    public static event EventHandler<QuestEventArgs>? QuestFailed;

    /// <summary>在点击前记录本地玩家当前任务日志。</summary>
    [HarmonyPrefix]
    private static void Prefix(out List<Quest>? __state)
    {
        __state = null;
        if (Context.IsMultiplayer || Game1.player is null)
        {
            return;
        }

        __state = Game1.player.questLog.ToList();
    }

    /// <summary>在点击后检测被取消移除的未完成任务并触发 <see cref="QuestFailed"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(List<Quest>? __state)
    {
        if (__state is null || Game1.player is null)
        {
            return;
        }

        foreach (Quest quest in __state)
        {
            if (
                Game1.player.questLog.Any(q => ReferenceEquals(q, quest))
                || quest.completed.Value
            )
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
