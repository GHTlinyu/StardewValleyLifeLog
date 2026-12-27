using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValleyLifeLog.Events.HarmonyPatches;
using StardewValleyLifeLog.Events.Models;
using StardewValleyLifeLog.Events.Services;
using StardewValleyLifeLog.Events.Utils;

namespace StardewValleyLifeLog.Events.Listeners;

/// <summary>
/// 玩家晕倒/击倒事件监听器。
/// </summary>
internal sealed class PlayerFaintedEventListener
{
    private const string PlayerFaintedEventType = "player_fainted";

    private readonly GameEventService _gameEventService;

    private bool _isRegistered;

    private PendingFaintedEvent? _pendingPassOut;

    private PendingFaintedEvent? _pendingKnockedOut;

    /// <summary>SMAPI 的 Mod 辅助接口。</summary>
    public IModHelper Helper { get; }

    /// <summary>日志输出接口。</summary>
    public IMonitor Monitor { get; }

    /// <summary>创建玩家晕倒/击倒事件监听器。</summary>
    /// <param name="helper">SMAPI 的 Mod 辅助接口。</param>
    /// <param name="monitor">日志输出接口。</param>
    /// <param name="gameEventService">游戏事件入库服务。</param>
    public PlayerFaintedEventListener(
        IModHelper helper,
        IMonitor monitor,
        GameEventService gameEventService
    )
    {
        Helper = helper;
        Monitor = monitor;
        _gameEventService = gameEventService;
    }

    /// <summary>注册玩家晕倒/击倒事件的监听。</summary>
    public void Register()
    {
        if (_isRegistered)
        {
            return;
        }

        PassOutPatches.PlayerPassedOut += OnPlayerPassedOut;
        KnockedOutPatches.PlayerKnockedOut += OnPlayerKnockedOut;
        PlayerMoneyChangedPatches.MoneyChanged += OnMoneyChanged;
        DeathLossSettledPatches.DeathLossSettled += OnDeathLossSettled;
        Helper.Events.GameLoop.DayStarted += OnDayStarted;
        Helper.Events.GameLoop.SaveLoaded += OnSaveLoaded;
        _isRegistered = true;
    }

    /// <summary>取消已注册的玩家晕倒/击倒事件监听。</summary>
    public void Unregister()
    {
        if (!_isRegistered)
        {
            return;
        }

        PassOutPatches.PlayerPassedOut -= OnPlayerPassedOut;
        KnockedOutPatches.PlayerKnockedOut -= OnPlayerKnockedOut;
        PlayerMoneyChangedPatches.MoneyChanged -= OnMoneyChanged;
        DeathLossSettledPatches.DeathLossSettled -= OnDeathLossSettled;
        Helper.Events.GameLoop.DayStarted -= OnDayStarted;
        Helper.Events.GameLoop.SaveLoaded -= OnSaveLoaded;
        _isRegistered = false;
    }

    /// <summary>玩家开始晕倒时保存发生时的快照，等待实际损失结算后写入事件。</summary>
    private void OnPlayerPassedOut(object? sender, PlayerFaintedTriggerEventArgs e)
    {
        if (Context.IsMultiplayer || _pendingPassOut is not null)
        {
            return;
        }

        _pendingPassOut = new PendingFaintedEvent(
            CreateGameEvent(e.Category),
            e,
            Game1.player?.Money ?? 0
        );
    }

    /// <summary>本地玩家金币减少时检测是否为晕倒扣款，若是则结算晕倒事件。</summary>
    private void OnMoneyChanged(object? sender, PlayerMoneyChangedEventArgs e)
    {
        if (Context.IsMultiplayer || _pendingPassOut is null || e.NewMoney >= e.OldMoney)
        {
            return;
        }

        PendingFaintedEvent pending = _pendingPassOut;
        _pendingPassOut = null;
        int moneyLost = e.OldMoney - e.NewMoney;
        List<PlayerFaintedLostItemEventArgs> lostItems = new();
        if (moneyLost > 0)
        {
            lostItems.Add(
                new PlayerFaintedLostItemEventArgs("(O)GoldCoin", "金币", moneyLost, 0)
            );
        }

        SavePendingEvent(pending, lostItems);
    }

    /// <summary>玩家生命值归零时保存击倒快照；复活救回立即写入，其余等待损失结算。</summary>
    private void OnPlayerKnockedOut(object? sender, PlayerFaintedTriggerEventArgs e)
    {
        if (Context.IsMultiplayer)
        {
            return;
        }

        PendingFaintedEvent pending = new(
            CreateGameEvent(e.Category),
            e,
            Game1.player?.Money ?? 0
        );
        if (e.IsRevived)
        {
            SavePendingEvent(pending, Array.Empty<PlayerFaintedLostItemEventArgs>());
            return;
        }

        _pendingKnockedOut = pending;
    }

    /// <summary>击倒损失结算后收集实际丢失物品与金币损失并写入事件。</summary>
    private void OnDeathLossSettled(object? sender, DeathLossSettledEventArgs e)
    {
        if (Context.IsMultiplayer || _pendingKnockedOut is null)
        {
            return;
        }

        PendingFaintedEvent pending = _pendingKnockedOut;
        _pendingKnockedOut = null;
        List<PlayerFaintedLostItemEventArgs> lostItems = new(e.LostItems);
        int moneyLost = Math.Max(0, pending.MoneyBefore - e.CurrentMoney);
        if (moneyLost > 0)
        {
            lostItems.Add(
                new PlayerFaintedLostItemEventArgs("(O)GoldCoin", "金币", moneyLost, 0)
            );
        }

        SavePendingEvent(pending, lostItems);
    }

    /// <summary>新的一天开始时结算无扣款的安全区域晕倒，并清理未完成的待写入状态。</summary>
    private void OnDayStarted(object? sender, DayStartedEventArgs e)
    {
        if (Context.IsMultiplayer)
        {
            _pendingPassOut = null;
            _pendingKnockedOut = null;
            return;
        }

        if (_pendingPassOut is not null)
        {
            PendingFaintedEvent pending = _pendingPassOut;
            _pendingPassOut = null;
            SavePendingEvent(pending, Array.Empty<PlayerFaintedLostItemEventArgs>());
        }

        if (_pendingKnockedOut is not null)
        {
            PendingFaintedEvent pending = _pendingKnockedOut;
            _pendingKnockedOut = null;
            SavePendingEvent(pending, Array.Empty<PlayerFaintedLostItemEventArgs>());
        }
    }

    /// <summary>读档时清理上个存档未完成的延迟事件。</summary>
    private void OnSaveLoaded(object? sender, SaveLoadedEventArgs e)
    {
        _pendingPassOut = null;
        _pendingKnockedOut = null;
    }

    /// <summary>将延迟保存的晕倒/击倒快照与损失物品写入数据库。</summary>
    private void SavePendingEvent(
        PendingFaintedEvent pending,
        IReadOnlyList<PlayerFaintedLostItemEventArgs> lostItems
    )
    {
        if (Context.IsMultiplayer)
        {
            return;
        }

        PlayerFaintedTriggerEventArgs trigger = pending.Trigger;
        PlayerFaintedEventArgs eventArgs = new(
            trigger.Category,
            trigger.FloorLevel,
            trigger.MonsterId,
            trigger.MonsterName,
            trigger.Stamina,
            trigger.Health,
            lostItems
        );
        GameEvent gameEvent = pending.GameEvent;

        Monitor.Log(
            "PlayerFaintedEventListener：玩家晕倒/击倒事件触发。"
                + $"EventType={gameEvent.EventType}，Category={gameEvent.Category}，SaveId={gameEvent.SaveId}，"
                + $"GameDay={gameEvent.GameDay}，GameTime={gameEvent.GameTime}，OccurredAt={gameEvent.OccurredAt:O}，"
                + $"WhichFarm={gameEvent.WhichFarm}，LocationName={gameEvent.LocationName ?? "(null)"}，"
                + $"TileX={gameEvent.TileX?.ToString() ?? "(null)"}，TileY={gameEvent.TileY?.ToString() ?? "(null)"}；"
                + $"FloorLevel={eventArgs.FloorLevel?.ToString() ?? "(null)"}，"
                + $"MonsterId={eventArgs.MonsterId ?? "(null)"}，MonsterName={eventArgs.MonsterName ?? "(null)"}，"
                + $"Stamina={eventArgs.Stamina}，Health={eventArgs.Health}，LostItemCount={eventArgs.LostItems.Count}",
            LogLevel.Info
        );

        _gameEventService.SavePlayerFaintedEvent(gameEvent, eventArgs);
    }

    /// <summary>把事件触发时的当前游戏状态与玩家所在瓦片坐标映射为 <see cref="GameEvent"/>。</summary>
    private static GameEvent CreateGameEvent(string category)
    {
        return new GameEvent
        {
            EventType = PlayerFaintedEventType,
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

    /// <summary>等待损失结算的晕倒/击倒事件数据。</summary>
    private sealed class PendingFaintedEvent
    {
        public PendingFaintedEvent(
            GameEvent gameEvent,
            PlayerFaintedTriggerEventArgs trigger,
            int moneyBefore
        )
        {
            GameEvent = gameEvent;
            Trigger = trigger;
            MoneyBefore = moneyBefore;
        }

        public GameEvent GameEvent { get; }

        public PlayerFaintedTriggerEventArgs Trigger { get; }

        public int MoneyBefore { get; }
    }
}
