using StardewModdingAPI;
using StardewValley;
using StardewValleyLifeLog.Events.HarmonyPatches;
using StardewValleyLifeLog.Events.Models;
using StardewValleyLifeLog.Events.Services;
using StardewValleyLifeLog.Events.Utils;

namespace StardewValleyLifeLog.Events.Listeners;

/// <summary>
/// 农作物浇水事件监听器。
/// </summary>
internal sealed class CropWateringEventListener
{
    private const string CropWateringEventType = "crop_watering";
    private const string FarmingCategory = "farming";

    private readonly GameEventService _gameEventService;

    private bool _isRegistered;

    /// <summary>SMAPI 的 Mod 辅助接口。</summary>
    public IModHelper Helper { get; }

    /// <summary>日志输出接口。</summary>
    public IMonitor Monitor { get; }

    /// <summary>创建农作物浇水事件监听器。</summary>
    /// <param name="helper">SMAPI 的 Mod 辅助接口。</param>
    /// <param name="monitor">日志输出接口。</param>
    /// <param name="gameEventService">游戏事件入库服务。</param>
    public CropWateringEventListener(
        IModHelper helper,
        IMonitor monitor,
        GameEventService gameEventService
    )
    {
        Helper = helper;
        Monitor = monitor;
        _gameEventService = gameEventService;
    }

    /// <summary>注册农作物浇水事件的监听。</summary>
    public void Register()
    {
        if (_isRegistered)
        {
            return;
        }

        CropWateringPatches.CropWatered += OnCropWatered;
        _isRegistered = true;
    }

    /// <summary>取消已注册的农作物浇水事件监听。</summary>
    public void Unregister()
    {
        if (!_isRegistered)
        {
            return;
        }

        CropWateringPatches.CropWatered -= OnCropWatered;
        _isRegistered = false;
    }

    /// <summary>浇水完成时映射为 <see cref="GameEvent"/>、输出日志并写入数据库。</summary>
    private void OnCropWatered(object? sender, CropWateringEventArgs e)
    {
        if (Context.IsMultiplayer)
        {
            return;
        }

        GameEvent gameEvent = CreateGameEvent(e);

        Monitor.Log(
            "CropWateringEventListener：农作物浇水事件触发。"
                + $"EventType={gameEvent.EventType}，Category={gameEvent.Category}，SaveId={gameEvent.SaveId}，"
                + $"GameDay={gameEvent.GameDay}，GameTime={gameEvent.GameTime}，OccurredAt={gameEvent.OccurredAt:O}，"
                + $"WhichFarm={gameEvent.WhichFarm}，LocationName={gameEvent.LocationName ?? "(null)"}，"
                + $"TileX={gameEvent.TileX?.ToString() ?? "(null)"}，TileY={gameEvent.TileY?.ToString() ?? "(null)"}；"
                + $"CropItemId={e.CropItemId ?? "(null)"}，CropItemName={e.CropItemName ?? "(null)"}，"
                + $"CanLevel={e.CanLevel}，IsCharged={e.IsCharged}，StaminaCost={e.StaminaCost}，IsGardenPot={e.IsGardenPot}",
            LogLevel.Info
        );

        _gameEventService.SaveCropWateringEvent(gameEvent, e);
    }

    /// <summary>把当前游戏状态与浇水瓦片坐标映射为 <see cref="GameEvent"/>。</summary>
    private static GameEvent CreateGameEvent(CropWateringEventArgs eventArgs)
    {
        return new GameEvent
        {
            EventType = CropWateringEventType,
            Category = FarmingCategory,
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
