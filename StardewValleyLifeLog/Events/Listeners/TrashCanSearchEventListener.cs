using StardewModdingAPI;
using StardewValley;
using StardewValleyLifeLog.Events.HarmonyPatches;
using StardewValleyLifeLog.Events.Models;
using StardewValleyLifeLog.Events.Services;
using StardewValleyLifeLog.Events.Utils;

namespace StardewValleyLifeLog.Events.Listeners;

/// <summary>
/// 翻垃圾桶事件监听器。
/// </summary>
internal sealed class TrashCanSearchEventListener
{
    private const string TrashCanSearchEventType = "trash_can_search";
    private const string ExplorationCategory = "exploration";

    private readonly GameEventService _gameEventService;

    private bool _isRegistered;

    /// <summary>SMAPI 的 Mod 辅助接口。</summary>
    public IModHelper Helper { get; }

    /// <summary>日志输出接口。</summary>
    public IMonitor Monitor { get; }

    /// <summary>创建翻垃圾桶事件监听器。</summary>
    /// <param name="helper">SMAPI 的 Mod 辅助接口。</param>
    /// <param name="monitor">日志输出接口。</param>
    /// <param name="gameEventService">游戏事件入库服务。</param>
    public TrashCanSearchEventListener(
        IModHelper helper,
        IMonitor monitor,
        GameEventService gameEventService
    )
    {
        Helper = helper;
        Monitor = monitor;
        _gameEventService = gameEventService;
    }

    /// <summary>注册翻垃圾桶事件的监听。</summary>
    public void Register()
    {
        if (_isRegistered)
        {
            return;
        }

        TrashCanSearchPatches.TrashCanSearched += OnTrashCanSearched;
        _isRegistered = true;
    }

    /// <summary>取消已注册的翻垃圾桶事件监听。</summary>
    public void Unregister()
    {
        if (!_isRegistered)
        {
            return;
        }

        TrashCanSearchPatches.TrashCanSearched -= OnTrashCanSearched;
        _isRegistered = false;
    }

    /// <summary>翻垃圾桶完成时映射为 <see cref="GameEvent"/>、输出日志并写入数据库。</summary>
    private void OnTrashCanSearched(object? sender, TrashCanSearchEventArgs e)
    {
        if (Context.IsMultiplayer)
        {
            return;
        }

        GameEvent gameEvent = CreateGameEvent(e);

        Monitor.Log(
            "TrashCanSearchEventListener：翻垃圾桶事件触发。"
                + $"EventType={gameEvent.EventType}，Category={gameEvent.Category}，SaveId={gameEvent.SaveId}，"
                + $"GameDay={gameEvent.GameDay}，GameTime={gameEvent.GameTime}，OccurredAt={gameEvent.OccurredAt:O}，"
                + $"WhichFarm={gameEvent.WhichFarm}，LocationName={gameEvent.LocationName ?? "(null)"}，"
                + $"TileX={gameEvent.TileX?.ToString() ?? "(null)"}，TileY={gameEvent.TileY?.ToString() ?? "(null)"}；"
                + $"TrashCanId={e.TrashCanId}，ItemId={e.ItemId ?? "(null)"}，ItemName={e.ItemName ?? "(null)"}，"
                + $"Quantity={e.Quantity}，Quality={e.Quality}，IsMegaSuccess={e.IsMegaSuccess}，"
                + $"IsDoubleMegaSuccess={e.IsDoubleMegaSuccess}，WitnessNpcId={e.WitnessNpcId ?? "(null)"}，"
                + $"WitnessNpcName={e.WitnessNpcName ?? "(null)"}，"
                + $"FriendshipChange={e.FriendshipChange?.ToString() ?? "(null)"}",
            LogLevel.Info
        );

        _gameEventService.SaveTrashCanSearchEvent(gameEvent, e);
    }

    /// <summary>把当前游戏状态与翻垃圾桶坐标映射为 <see cref="GameEvent"/>。</summary>
    private static GameEvent CreateGameEvent(TrashCanSearchEventArgs eventArgs)
    {
        return new GameEvent
        {
            EventType = TrashCanSearchEventType,
            Category = ExplorationCategory,
            SaveId = GameEventContextHandler.GetSaveId(),
            GameDay = GameEventContextHandler.GetGameDay(),
            GameTime = GameEventContextHandler.GetGameTime(),
            OccurredAt = GameEventContextHandler.GetOccurredAt(),
            WhichFarm = GameEventContextHandler.GetWhichFarm(),
            LocationName = GameEventContextHandler.GetLocationName(),
            Weather = GameEventContextHandler.GetWeather(Game1.currentLocation),
            DailyLuck = GameEventContextHandler.GetDailyLuck(),
            TileX = GameEventContextHandler.GetTileX(eventArgs.TileX),
            TileY = GameEventContextHandler.GetTileY(eventArgs.TileY),
        };
    }
}
