using StardewModdingAPI;
using StardewValley;
using StardewValleyLifeLog.Events.HarmonyPatches;
using StardewValleyLifeLog.Events.Models;
using StardewValleyLifeLog.Events.Services;
using StardewValleyLifeLog.Events.Utils;

namespace StardewValleyLifeLog.Events.Listeners;

/// <summary>
/// 通电话事件监听器。
/// </summary>
internal sealed class PhoneCallEventListener
{
    private const string PhoneCallEventType = "phone_call";

    private readonly GameEventService _gameEventService;

    private bool _isRegistered;

    /// <summary>SMAPI 的 Mod 辅助接口。</summary>
    public IModHelper Helper { get; }

    /// <summary>日志输出接口。</summary>
    public IMonitor Monitor { get; }

    /// <summary>创建通电话事件监听器。</summary>
    /// <param name="helper">SMAPI 的 Mod 辅助接口。</param>
    /// <param name="monitor">日志输出接口。</param>
    /// <param name="gameEventService">游戏事件入库服务。</param>
    public PhoneCallEventListener(
        IModHelper helper,
        IMonitor monitor,
        GameEventService gameEventService
    )
    {
        Helper = helper;
        Monitor = monitor;
        _gameEventService = gameEventService;
    }

    /// <summary>注册通电话事件的监听。</summary>
    public void Register()
    {
        if (_isRegistered)
        {
            return;
        }

        PhoneCallPatches.PhoneCallOccurred += OnPhoneCallOccurred;
        _isRegistered = true;
    }

    /// <summary>取消已注册的通电话事件监听。</summary>
    public void Unregister()
    {
        if (!_isRegistered)
        {
            return;
        }

        PhoneCallPatches.PhoneCallOccurred -= OnPhoneCallOccurred;
        _isRegistered = false;
    }

    /// <summary>玩家完成电话外拨或接听来电时映射为 <see cref="GameEvent"/>、输出日志并写入数据库。</summary>
    private void OnPhoneCallOccurred(object? sender, PhoneCallEventArgs e)
    {
        if (Context.IsMultiplayer)
        {
            return;
        }

        GameEvent gameEvent = CreateGameEvent(e.Category);

        Monitor.Log(
            "PhoneCallEventListener：通电话事件触发。"
                + $"EventType={gameEvent.EventType}，Category={gameEvent.Category}，SaveId={gameEvent.SaveId}，"
                + $"GameDay={gameEvent.GameDay}，GameTime={gameEvent.GameTime}，OccurredAt={gameEvent.OccurredAt:O}，"
                + $"WhichFarm={gameEvent.WhichFarm}，LocationName={gameEvent.LocationName ?? "(null)"}，"
                + $"TileX={gameEvent.TileX?.ToString() ?? "(null)"}，TileY={gameEvent.TileY?.ToString() ?? "(null)"}；"
                + $"NpcId={e.NpcId ?? "(null)"}，NpcName={e.NpcName ?? "(null)"}，"
                + $"ActionId={e.ActionId}，ActionName={e.ActionName}",
            LogLevel.Info
        );

        _gameEventService.SavePhoneCallEvent(gameEvent, e);
    }

    /// <summary>把当前游戏状态、玩家所在瓦片坐标与通话方向映射为 <see cref="GameEvent"/>。</summary>
    private static GameEvent CreateGameEvent(string category)
    {
        return new GameEvent
        {
            EventType = PhoneCallEventType,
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
