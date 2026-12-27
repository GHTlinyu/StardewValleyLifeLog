using StardewModdingAPI;
using StardewValley;
using StardewValleyLifeLog.Events.HarmonyPatches;
using StardewValleyLifeLog.Events.Models;
using StardewValleyLifeLog.Events.Services;
using StardewValleyLifeLog.Events.Utils;

namespace StardewValleyLifeLog.Events.Listeners;

/// <summary>
/// 任务事件监听器。
/// </summary>
internal sealed class QuestEventListener
{
    private const string QuestEventType = "quest_event";

    private readonly GameEventService _gameEventService;

    private bool _isRegistered;

    /// <summary>SMAPI 的 Mod 辅助接口。</summary>
    public IModHelper Helper { get; }

    /// <summary>日志输出接口。</summary>
    public IMonitor Monitor { get; }

    /// <summary>创建任务事件监听器。</summary>
    /// <param name="helper">SMAPI 的 Mod 辅助接口。</param>
    /// <param name="monitor">日志输出接口。</param>
    /// <param name="gameEventService">游戏事件入库服务。</param>
    public QuestEventListener(
        IModHelper helper,
        IMonitor monitor,
        GameEventService gameEventService
    )
    {
        Helper = helper;
        Monitor = monitor;
        _gameEventService = gameEventService;
    }

    /// <summary>注册任务事件的监听。</summary>
    public void Register()
    {
        if (_isRegistered)
        {
            return;
        }

        QuestCompletedPatches.QuestCompleted += OnQuestEvent;
        SecretQuestCompletedPatches.QuestCompleted += OnQuestEvent;
        SpecialOrderCompletedPatches.QuestCompleted += OnQuestEvent;
        QuestExpiredPatches.QuestFailed += OnQuestEvent;
        DailyQuestCancelledPatches.QuestFailed += OnQuestEvent;
        SpecialOrderFailedPatches.QuestFailed += OnQuestEvent;
        _isRegistered = true;
    }

    /// <summary>取消已注册的任务事件监听。</summary>
    public void Unregister()
    {
        if (!_isRegistered)
        {
            return;
        }

        QuestCompletedPatches.QuestCompleted -= OnQuestEvent;
        SecretQuestCompletedPatches.QuestCompleted -= OnQuestEvent;
        SpecialOrderCompletedPatches.QuestCompleted -= OnQuestEvent;
        QuestExpiredPatches.QuestFailed -= OnQuestEvent;
        DailyQuestCancelledPatches.QuestFailed -= OnQuestEvent;
        SpecialOrderFailedPatches.QuestFailed -= OnQuestEvent;
        _isRegistered = false;
    }

    /// <summary>任务状态变化时映射为 <see cref="GameEvent"/>、输出日志并写入数据库。</summary>
    private void OnQuestEvent(object? sender, QuestEventArgs e)
    {
        if (Context.IsMultiplayer)
        {
            return;
        }

        GameEvent gameEvent = CreateGameEvent(e);

        Monitor.Log(
            "QuestEventListener：任务事件触发。"
                + $"EventType={gameEvent.EventType}，Category={gameEvent.Category}，SaveId={gameEvent.SaveId}，"
                + $"GameDay={gameEvent.GameDay}，GameTime={gameEvent.GameTime}，OccurredAt={gameEvent.OccurredAt:O}，"
                + $"WhichFarm={gameEvent.WhichFarm}，LocationName={gameEvent.LocationName ?? "(null)"}，"
                + $"TileX={gameEvent.TileX?.ToString() ?? "(null)"}，TileY={gameEvent.TileY?.ToString() ?? "(null)"}；"
                + $"QuestId={e.QuestId}，Status={e.Status}，QuestName={e.QuestName}，"
                + $"NpcId={e.NpcId ?? "(null)"}，NpcName={e.NpcName ?? "(null)"}，RewardCount={e.Rewards.Count}",
            LogLevel.Info
        );

        _gameEventService.SaveQuestEvent(gameEvent, e);
    }

    /// <summary>把当前游戏状态与玩家所在瓦片坐标映射为 <see cref="GameEvent"/>。</summary>
    private static GameEvent CreateGameEvent(QuestEventArgs eventArgs)
    {
        return new GameEvent
        {
            EventType = QuestEventType,
            Category = eventArgs.Category,
            SaveId = GameEventContextHandler.GetSaveId(),
            GameDay = GameEventContextHandler.GetGameDay(),
            GameTime = GameEventContextHandler.GetGameTime(),
            OccurredAt = GameEventContextHandler.GetOccurredAt(),
            WhichFarm = GameEventContextHandler.GetWhichFarm(),
            LocationName = GameEventContextHandler.GetLocationName(),
            Weather = GameEventContextHandler.GetWeather(Game1.currentLocation),
            DailyLuck = GameEventContextHandler.GetDailyLuck(),
            TileX = GameEventContextHandler.GetTileX(),
            TileY = GameEventContextHandler.GetTileY(),
        };
    }
}
