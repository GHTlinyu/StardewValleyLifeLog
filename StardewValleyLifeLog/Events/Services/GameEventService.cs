using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;
using StardewValleyLifeLog.Data.Repositories;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.Services;

/// <summary>
/// 游戏事件入库服务：将事件数据交给对应数据仓储写入 SQLite。
/// </summary>
internal sealed class GameEventService
{
    /// <summary>日志输出接口。</summary>
    public IMonitor Monitor { get; }

    /// <summary>创建游戏事件入库服务。</summary>
    /// <param name="monitor">日志输出接口。</param>
    public GameEventService(IMonitor monitor)
    {
        Monitor = monitor;
    }

    /// <summary>保存一条 NPC 对话事件及其对话详情。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">NPC 对话事件数据。</param>
    /// <returns>通用事件与对话详情均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    public bool SaveNpcDialogueEvent(GameEvent gameEvent, NpcDialogueEventArgs eventArgs)
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 npc_dialogue_event_details 写入（EventType={gameEvent.EventType}，NPC={eventArgs.NpcName}）。",
                LogLevel.Warn
            );
            return false;
        }

        NpcDialogueEventDetail detail = new()
        {
            GameEventId = gameEventId,
            NpcName = eventArgs.NpcName,
            NpcDisplayName = eventArgs.NpcDisplayName,
            DialogueText = eventArgs.DialogueText,
        };
        return NpcDialogueEventDetailRepository.Insert(detail, Monitor) != 0;
    }
}
