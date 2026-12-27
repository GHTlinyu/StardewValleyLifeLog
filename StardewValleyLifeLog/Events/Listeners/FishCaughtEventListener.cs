using StardewModdingAPI;
using StardewValley;
using StardewValleyLifeLog.Events.HarmonyPatches;
using StardewValleyLifeLog.Events.Models;
using StardewValleyLifeLog.Events.Services;
using StardewValleyLifeLog.Events.Utils;

namespace StardewValleyLifeLog.Events.Listeners;

/// <summary>
/// 钓鱼事件监听器。
/// </summary>
internal sealed class FishCaughtEventListener
{
    private const string FishCaughtEventType = "fish_caught";

    private readonly GameEventService _gameEventService;

    private bool _isRegistered;

    /// <summary>SMAPI 的 Mod 辅助接口。</summary>
    public IModHelper Helper { get; }

    /// <summary>日志输出接口。</summary>
    public IMonitor Monitor { get; }

    /// <summary>创建钓鱼事件监听器。</summary>
    /// <param name="helper">SMAPI 的 Mod 辅助接口。</param>
    /// <param name="monitor">日志输出接口。</param>
    /// <param name="gameEventService">游戏事件入库服务。</param>
    public FishCaughtEventListener(
        IModHelper helper,
        IMonitor monitor,
        GameEventService gameEventService
    )
    {
        Helper = helper;
        Monitor = monitor;
        _gameEventService = gameEventService;
    }

    /// <summary>注册钓鱼事件的监听。</summary>
    public void Register()
    {
        if (_isRegistered)
        {
            return;
        }

        FishingRodTickPatches.FishCaught += OnFishCaught;
        FishingRodDonePatches.FishCaught += OnFishCaught;
        FishingRodPullPatches.FishCaught += OnFishCaught;
        FishingRodTreasurePatches.FishCaught += OnFishCaught;
        _isRegistered = true;
    }

    /// <summary>取消已注册的钓鱼事件监听。</summary>
    public void Unregister()
    {
        if (!_isRegistered)
        {
            return;
        }

        FishingRodTickPatches.FishCaught -= OnFishCaught;
        FishingRodDonePatches.FishCaught -= OnFishCaught;
        FishingRodPullPatches.FishCaught -= OnFishCaught;
        FishingRodTreasurePatches.FishCaught -= OnFishCaught;
        _isRegistered = false;
    }

    /// <summary>钓鱼结果确定时映射为 <see cref="GameEvent"/>、输出日志并写入数据库。</summary>
    private void OnFishCaught(object? sender, FishCaughtEventArgs e)
    {
        if (Context.IsMultiplayer)
        {
            return;
        }

        GameEvent gameEvent = CreateGameEvent(e);

        Monitor.Log(
            "FishCaughtEventListener：钓鱼事件触发。"
                + $"EventType={gameEvent.EventType}，Category={gameEvent.Category}，SaveId={gameEvent.SaveId}，"
                + $"GameDay={gameEvent.GameDay}，GameTime={gameEvent.GameTime}，OccurredAt={gameEvent.OccurredAt:O}，"
                + $"WhichFarm={gameEvent.WhichFarm}，LocationName={gameEvent.LocationName ?? "(null)"}，"
                + $"TileX={gameEvent.TileX?.ToString() ?? "(null)"}，TileY={gameEvent.TileY?.ToString() ?? "(null)"}；"
                + $"ItemId={e.ItemId ?? "(null)"}，ItemName={e.ItemName ?? "(null)"}，"
                + $"Quantity={e.Quantity}，Quality={e.Quality}，FishSize={e.FishSize?.ToString() ?? "(null)"}，"
                + $"IsPerfect={e.IsPerfect}，HasTreasure={e.HasTreasure}，"
                + $"DurationSeconds={e.DurationSeconds?.ToString() ?? "(null)"}，TreasureCount={e.Treasures.Count}",
            LogLevel.Info
        );

        _gameEventService.SaveFishCaughtEvent(gameEvent, e);
    }

    /// <summary>把当前游戏状态与玩家所在瓦片坐标映射为 <see cref="GameEvent"/>。</summary>
    private static GameEvent CreateGameEvent(FishCaughtEventArgs eventArgs)
    {
        return new GameEvent
        {
            EventType = FishCaughtEventType,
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
