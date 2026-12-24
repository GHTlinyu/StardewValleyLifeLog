using StardewModdingAPI;
using StardewValley;
using StardewValleyLifeLog.Events.HarmonyPatches;
using StardewValleyLifeLog.Events.Models;
using StardewValleyLifeLog.Events.Services;

namespace StardewValleyLifeLog.Events.Listeners;

/// <summary>
/// 伐木事件监听器。
/// </summary>
internal sealed class TreeChoppedEventListener
{
    private const string TreeChoppedEventType = "tree_chopped";

    private readonly GameEventService _gameEventService;

    private bool _isRegistered;

    /// <summary>SMAPI 的 Mod 辅助接口。</summary>
    public IModHelper Helper { get; }

    /// <summary>日志输出接口。</summary>
    public IMonitor Monitor { get; }

    /// <summary>创建伐木事件监听器。</summary>
    /// <param name="helper">SMAPI 的 Mod 辅助接口。</param>
    /// <param name="monitor">日志输出接口。</param>
    /// <param name="gameEventService">游戏事件入库服务。</param>
    public TreeChoppedEventListener(
        IModHelper helper,
        IMonitor monitor,
        GameEventService gameEventService
    )
    {
        Helper = helper;
        Monitor = monitor;
        _gameEventService = gameEventService;
    }

    /// <summary>注册伐木事件的监听。</summary>
    public void Register()
    {
        if (_isRegistered)
        {
            return;
        }

        TreeChopPatches.TreeChopped += OnTreeChopped;
        TreeFallPatches.TreeChopped += OnTreeChopped;
        FruitTreeChopPatches.TreeChopped += OnTreeChopped;
        FruitTreeFallPatches.TreeChopped += OnTreeChopped;
        ResourceClumpChopPatches.TreeChopped += OnTreeChopped;
        TwigChopPatches.TreeChopped += OnTreeChopped;
        _isRegistered = true;
    }

    /// <summary>取消已注册的伐木事件监听。</summary>
    public void Unregister()
    {
        if (!_isRegistered)
        {
            return;
        }

        TreeChopPatches.TreeChopped -= OnTreeChopped;
        TreeFallPatches.TreeChopped -= OnTreeChopped;
        FruitTreeChopPatches.TreeChopped -= OnTreeChopped;
        FruitTreeFallPatches.TreeChopped -= OnTreeChopped;
        ResourceClumpChopPatches.TreeChopped -= OnTreeChopped;
        TwigChopPatches.TreeChopped -= OnTreeChopped;
        _isRegistered = false;
    }

    /// <summary>砍伐完成时映射为 <see cref="GameEvent"/>、输出日志并写入数据库。</summary>
    private void OnTreeChopped(object? sender, TreeChoppedEventArgs e)
    {
        GameEvent gameEvent = CreateGameEvent(e);

        Monitor.Log(
            "TreeChoppedEventListener：伐木事件触发。"
                + $"EventType={gameEvent.EventType}，Category={gameEvent.Category}，SaveId={gameEvent.SaveId}，"
                + $"GameDay={gameEvent.GameDay}，GameTime={gameEvent.GameTime}，OccurredAt={gameEvent.OccurredAt:O}，"
                + $"WhichFarm={gameEvent.WhichFarm}，LocationName={gameEvent.LocationName ?? "(null)"}，"
                + $"TileX={gameEvent.TileX?.ToString() ?? "(null)"}，TileY={gameEvent.TileY?.ToString() ?? "(null)"}；"
                + $"TreeType={e.TreeType}，DropCount={e.Drops.Count}",
            LogLevel.Info
        );

        _gameEventService.SaveTreeChoppedEvent(gameEvent, e);
    }

    /// <summary>把当前游戏状态与玩家所在瓦片坐标映射为 <see cref="GameEvent"/>。</summary>
    private static GameEvent CreateGameEvent(TreeChoppedEventArgs eventArgs)
    {
        GameLocation? location = Game1.currentLocation;
        Farmer? player = Game1.player;

        return new GameEvent
        {
            EventType = TreeChoppedEventType,
            Category = eventArgs.Category,
            SaveId = Constants.SaveFolderName ?? string.Empty,
            GameDay = Game1.Date.ToString(),
            GameTime = Game1.getTimeOfDayString(Game1.timeOfDay),
            OccurredAt = DateTime.Now,
            WhichFarm = Game1.GetFarmTypeKey(),
            LocationName = location?.Name,
            TileX = player?.TilePoint.X,
            TileY = player?.TilePoint.Y,
        };
    }
}
