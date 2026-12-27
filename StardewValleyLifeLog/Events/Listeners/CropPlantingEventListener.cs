using StardewModdingAPI;
using StardewValley;
using StardewValleyLifeLog.Events.HarmonyPatches;
using StardewValleyLifeLog.Events.Models;
using StardewValleyLifeLog.Events.Services;
using StardewValleyLifeLog.Events.Utils;

namespace StardewValleyLifeLog.Events.Listeners;

/// <summary>
/// 种植事件监听器。
/// </summary>
internal sealed class CropPlantingEventListener
{
    private const string CropPlantingEventType = "crop_planting";
    private const string FarmingCategory = "farming";

    private readonly GameEventService _gameEventService;

    private bool _isRegistered;

    /// <summary>SMAPI 的 Mod 辅助接口。</summary>
    public IModHelper Helper { get; }

    /// <summary>日志输出接口。</summary>
    public IMonitor Monitor { get; }

    /// <summary>创建种植事件监听器。</summary>
    /// <param name="helper">SMAPI 的 Mod 辅助接口。</param>
    /// <param name="monitor">日志输出接口。</param>
    /// <param name="gameEventService">游戏事件入库服务。</param>
    public CropPlantingEventListener(
        IModHelper helper,
        IMonitor monitor,
        GameEventService gameEventService
    )
    {
        Helper = helper;
        Monitor = monitor;
        _gameEventService = gameEventService;
    }

    /// <summary>注册种植事件的监听。</summary>
    public void Register()
    {
        if (_isRegistered)
        {
            return;
        }

        CropPlantingPatches.CropPlanted += OnCropPlanted;
        _isRegistered = true;
    }

    /// <summary>取消已注册的种植事件监听。</summary>
    public void Unregister()
    {
        if (!_isRegistered)
        {
            return;
        }

        CropPlantingPatches.CropPlanted -= OnCropPlanted;
        _isRegistered = false;
    }

    /// <summary>种植完成时映射为 <see cref="GameEvent"/>、输出日志并写入数据库。</summary>
    private void OnCropPlanted(object? sender, CropPlantingEventArgs e)
    {
        if (Context.IsMultiplayer)
        {
            return;
        }

        GameEvent gameEvent = CreateGameEvent(e);

        Monitor.Log(
            "CropPlantingEventListener：种植事件触发。"
                + $"EventType={gameEvent.EventType}，Category={gameEvent.Category}，SaveId={gameEvent.SaveId}，"
                + $"GameDay={gameEvent.GameDay}，GameTime={gameEvent.GameTime}，OccurredAt={gameEvent.OccurredAt:O}，"
                + $"WhichFarm={gameEvent.WhichFarm}，LocationName={gameEvent.LocationName ?? "(null)"}，"
                + $"TileX={gameEvent.TileX?.ToString() ?? "(null)"}，TileY={gameEvent.TileY?.ToString() ?? "(null)"}；"
                + $"SeedId={e.SeedId}，SeedName={e.SeedName}，IsGardenPot={e.IsGardenPot}",
            LogLevel.Info
        );

        _gameEventService.SaveCropPlantingEvent(gameEvent, e);
    }

    /// <summary>把当前游戏状态与种植瓦片坐标映射为 <see cref="GameEvent"/>。</summary>
    private static GameEvent CreateGameEvent(CropPlantingEventArgs eventArgs)
    {
        return new GameEvent
        {
            EventType = CropPlantingEventType,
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
