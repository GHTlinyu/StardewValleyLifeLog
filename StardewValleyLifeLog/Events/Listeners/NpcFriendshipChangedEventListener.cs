using StardewModdingAPI;
using StardewValley;
using StardewValleyLifeLog.Events.HarmonyPatches;
using StardewValleyLifeLog.Events.Models;
using StardewValleyLifeLog.Events.Services;
using StardewValleyLifeLog.Events.Utils;

namespace StardewValleyLifeLog.Events.Listeners;

/// <summary>
/// NPC 好感度变化事件监听器。
/// </summary>
internal sealed class NpcFriendshipChangedEventListener
{
    private const string NpcFriendshipChangedEventType = "npc_friendship_changed";
    private const string SocialCategory = "social";

    private readonly GameEventService _gameEventService;

    private bool _isRegistered;

    /// <summary>SMAPI 的 Mod 辅助接口。</summary>
    public IModHelper Helper { get; }

    /// <summary>日志输出接口。</summary>
    public IMonitor Monitor { get; }

    /// <summary>创建 NPC 好感度变化事件监听器。</summary>
    /// <param name="helper">SMAPI 的 Mod 辅助接口。</param>
    /// <param name="monitor">日志输出接口。</param>
    /// <param name="gameEventService">游戏事件入库服务。</param>
    public NpcFriendshipChangedEventListener(
        IModHelper helper,
        IMonitor monitor,
        GameEventService gameEventService
    )
    {
        Helper = helper;
        Monitor = monitor;
        _gameEventService = gameEventService;
    }

    /// <summary>注册 NPC 好感度变化事件的监听。</summary>
    public void Register()
    {
        if (_isRegistered)
        {
            return;
        }

        NpcFriendshipChangePatches.NpcFriendshipChanged += OnNpcFriendshipChanged;
        _isRegistered = true;
    }

    /// <summary>取消已注册的 NPC 好感度变化事件监听。</summary>
    public void Unregister()
    {
        if (!_isRegistered)
        {
            return;
        }

        NpcFriendshipChangePatches.NpcFriendshipChanged -= OnNpcFriendshipChanged;
        _isRegistered = false;
    }

    /// <summary>NPC 好感度实际变化时映射为 <see cref="GameEvent"/>、输出日志并写入数据库。</summary>
    private void OnNpcFriendshipChanged(object? sender, NpcFriendshipChangedEventArgs e)
    {
        if (Context.IsMultiplayer)
        {
            return;
        }

        GameEvent gameEvent = CreateGameEvent();

        Monitor.Log(
            "NpcFriendshipChangedEventListener：NPC 好感度变化事件触发。"
                + $"EventType={gameEvent.EventType}，Category={gameEvent.Category}，SaveId={gameEvent.SaveId}，"
                + $"GameDay={gameEvent.GameDay}，GameTime={gameEvent.GameTime}，OccurredAt={gameEvent.OccurredAt:O}，"
                + $"WhichFarm={gameEvent.WhichFarm}，LocationName={gameEvent.LocationName ?? "(null)"}，"
                + $"TileX={gameEvent.TileX?.ToString() ?? "(null)"}，TileY={gameEvent.TileY?.ToString() ?? "(null)"}；"
                + $"NpcId={e.NpcId}，NpcName={e.NpcName}，FriendshipBefore={e.FriendshipBefore}，"
                + $"FriendshipAfter={e.FriendshipAfter}，FriendshipChange={e.FriendshipChange}，"
                + $"ChangeReason={e.ChangeReason}",
            LogLevel.Info
        );

        _gameEventService.SaveNpcFriendshipChangedEvent(gameEvent, e);
    }

    /// <summary>把当前游戏状态与玩家所在瓦片坐标映射为 <see cref="GameEvent"/>。</summary>
    private static GameEvent CreateGameEvent()
    {
        return new GameEvent
        {
            EventType = NpcFriendshipChangedEventType,
            Category = SocialCategory,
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
