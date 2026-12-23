using StardewModdingAPI;
using StardewValley;
using StardewValleyLifeLog.Events.HarmonyPatches;
using StardewValleyLifeLog.Events.Models;
using StardewValleyLifeLog.Events.Services;

namespace StardewValleyLifeLog.Events.Listeners;

/// <summary>
/// 草籽种植事件监听器。
/// </summary>
internal sealed class GrassPlantingEventListener
{
    private const string GrassPlantingEventType = "grass_planting";
    private const string FarmingCategory = "farming";

    private readonly GameEventService _gameEventService;

    private bool _isRegistered;

    /// <summary>SMAPI 的 Mod 辅助接口。</summary>
    public IModHelper Helper { get; }

    /// <summary>日志输出接口。</summary>
    public IMonitor Monitor { get; }

    /// <summary>创建草籽种植事件监听器。</summary>
    /// <param name="helper">SMAPI 的 Mod 辅助接口。</param>
    /// <param name="monitor">日志输出接口。</param>
    /// <param name="gameEventService">游戏事件入库服务。</param>
    public GrassPlantingEventListener(
        IModHelper helper,
        IMonitor monitor,
        GameEventService gameEventService
    )
    {
        Helper = helper;
        Monitor = monitor;
        _gameEventService = gameEventService;
    }

    /// <summary>注册草籽种植事件的监听。</summary>
    public void Register()
    {
        if (_isRegistered)
        {
            return;
        }

        GrassPlantingPatches.GrassPlanted += OnGrassPlanted;
        _isRegistered = true;
    }

    /// <summary>取消已注册的草籽种植事件监听。</summary>
    public void Unregister()
    {
        if (!_isRegistered)
        {
            return;
        }

        GrassPlantingPatches.GrassPlanted -= OnGrassPlanted;
        _isRegistered = false;
    }

    /// <summary>草籽放置完成时映射为 <see cref="GameEvent"/>、输出日志并写入数据库。</summary>
    private void OnGrassPlanted(object? sender, GrassPlantingEventArgs e)
    {
        GameEvent gameEvent = CreateGameEvent(e);

        Monitor.Log(
            "GrassPlantingEventListener：草籽种植事件触发。"
                + $"EventType={gameEvent.EventType}，Category={gameEvent.Category}，SaveId={gameEvent.SaveId}，"
                + $"GameDay={gameEvent.GameDay}，GameTime={gameEvent.GameTime}，OccurredAt={gameEvent.OccurredAt:O}，"
                + $"WhichFarm={gameEvent.WhichFarm}，LocationName={gameEvent.LocationName ?? "(null)"}，"
                + $"TileX={gameEvent.TileX?.ToString() ?? "(null)"}，TileY={gameEvent.TileY?.ToString() ?? "(null)"}；"
                + $"ItemId={e.ItemId}，ItemName={e.ItemName}",
            LogLevel.Info
        );

        _gameEventService.SaveGrassPlantingEvent(gameEvent, e);
    }

    /// <summary>把当前游戏状态与放置瓦片坐标映射为 <see cref="GameEvent"/>。</summary>
    private static GameEvent CreateGameEvent(GrassPlantingEventArgs eventArgs)
    {
        GameLocation? location = Game1.currentLocation;

        return new GameEvent
        {
            EventType = GrassPlantingEventType,
            Category = FarmingCategory,
            SaveId = Constants.SaveFolderName ?? string.Empty,
            GameDay = Game1.Date.ToString(),
            GameTime = Game1.getTimeOfDayString(Game1.timeOfDay),
            OccurredAt = DateTime.Now,
            WhichFarm = Game1.GetFarmTypeKey(),
            LocationName = location?.Name,
            TileX = eventArgs.TileX,
            TileY = eventArgs.TileY,
        };
    }
}
