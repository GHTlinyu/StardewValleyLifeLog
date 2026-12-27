using StardewModdingAPI;
using StardewValley;
using StardewValleyLifeLog.Events.HarmonyPatches;
using StardewValleyLifeLog.Events.Models;
using StardewValleyLifeLog.Events.Services;
using StardewValleyLifeLog.Events.Utils;

namespace StardewValleyLifeLog.Events.Listeners;

/// <summary>
/// 玩家穿搭事件监听器。
/// </summary>
internal sealed class PlayerOutfitChangedEventListener
{
    private const string PlayerOutfitChangedEventType = "player_outfit_changed";

    private readonly GameEventService _gameEventService;

    private bool _isRegistered;

    /// <summary>SMAPI 的 Mod 辅助接口。</summary>
    public IModHelper Helper { get; }

    /// <summary>日志输出接口。</summary>
    public IMonitor Monitor { get; }

    /// <summary>创建玩家穿搭事件监听器。</summary>
    /// <param name="helper">SMAPI 的 Mod 辅助接口。</param>
    /// <param name="monitor">日志输出接口。</param>
    /// <param name="gameEventService">游戏事件入库服务。</param>
    public PlayerOutfitChangedEventListener(
        IModHelper helper,
        IMonitor monitor,
        GameEventService gameEventService
    )
    {
        Helper = helper;
        Monitor = monitor;
        _gameEventService = gameEventService;
    }

    /// <summary>注册玩家穿搭事件的监听。</summary>
    public void Register()
    {
        if (_isRegistered)
        {
            return;
        }

        PlayerOutfitChangedPatches.PlayerOutfitChanged += OnPlayerOutfitChanged;
        _isRegistered = true;
    }

    /// <summary>取消已注册的玩家穿搭事件监听。</summary>
    public void Unregister()
    {
        if (!_isRegistered)
        {
            return;
        }

        PlayerOutfitChangedPatches.PlayerOutfitChanged -= OnPlayerOutfitChanged;
        _isRegistered = false;
    }

    /// <summary>玩家装备槽变化时映射为 <see cref="GameEvent"/>、输出日志并写入数据库。</summary>
    private void OnPlayerOutfitChanged(object? sender, PlayerOutfitChangedEventArgs e)
    {
        if (Context.IsMultiplayer)
        {
            return;
        }

        GameEvent gameEvent = CreateGameEvent(e.Category);

        Monitor.Log(
            "PlayerOutfitChangedEventListener：玩家穿搭事件触发。"
                + $"EventType={gameEvent.EventType}，Category={gameEvent.Category}，SaveId={gameEvent.SaveId}，"
                + $"GameDay={gameEvent.GameDay}，GameTime={gameEvent.GameTime}，OccurredAt={gameEvent.OccurredAt:O}，"
                + $"WhichFarm={gameEvent.WhichFarm}，LocationName={gameEvent.LocationName ?? "(null)"}，"
                + $"TileX={gameEvent.TileX?.ToString() ?? "(null)"}，TileY={gameEvent.TileY?.ToString() ?? "(null)"}；"
                + $"ItemId={e.ItemId ?? "(null)"}，ItemName={e.ItemName ?? "(null)"}，"
                + $"PreviousItemId={e.PreviousItemId ?? "(null)"}，PreviousItemName={e.PreviousItemName ?? "(null)"}",
            LogLevel.Info
        );

        _gameEventService.SavePlayerOutfitChangedEvent(gameEvent, e);
    }

    /// <summary>把当前游戏状态、玩家所在瓦片坐标与穿搭部位映射为 <see cref="GameEvent"/>。</summary>
    private static GameEvent CreateGameEvent(string category)
    {
        return new GameEvent
        {
            EventType = PlayerOutfitChangedEventType,
            Category = category,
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
