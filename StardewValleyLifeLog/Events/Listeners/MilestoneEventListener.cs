using StardewModdingAPI;
using StardewValley;
using StardewValleyLifeLog.Events.HarmonyPatches;
using StardewValleyLifeLog.Events.Models;
using StardewValleyLifeLog.Events.Services;
using StardewValleyLifeLog.Events.Utils;

namespace StardewValleyLifeLog.Events.Listeners;

/// <summary>
/// 里程碑事件监听器。
/// </summary>
internal sealed class MilestoneEventListener
{
    private const string MilestoneEventType = "milestone_event";

    private readonly GameEventService _gameEventService;

    private bool _isRegistered;

    /// <summary>SMAPI 的 Mod 辅助接口。</summary>
    public IModHelper Helper { get; }

    /// <summary>日志输出接口。</summary>
    public IMonitor Monitor { get; }

    /// <summary>创建里程碑事件监听器。</summary>
    /// <param name="helper">SMAPI 的 Mod 辅助接口。</param>
    /// <param name="monitor">日志输出接口。</param>
    /// <param name="gameEventService">游戏事件入库服务。</param>
    public MilestoneEventListener(
        IModHelper helper,
        IMonitor monitor,
        GameEventService gameEventService
    )
    {
        Helper = helper;
        Monitor = monitor;
        _gameEventService = gameEventService;
    }

    /// <summary>注册里程碑事件的监听。</summary>
    public void Register()
    {
        if (_isRegistered)
        {
            return;
        }

        BundleCompletedPatches.BundleCompleted += OnBundleCompleted;
        AreaCompletedPatches.AreaCompleted += OnAreaCompleted;
        JojaMembershipPatches.JojaMembershipPurchased += OnJojaMilestone;
        JojaProjectPatches.JojaProjectPurchased += OnJojaMilestone;
        JojaMovieTheaterPatches.JojaMovieTheaterPurchased += OnJojaMilestone;
        _isRegistered = true;
    }

    /// <summary>取消已注册的里程碑事件监听。</summary>
    public void Unregister()
    {
        if (!_isRegistered)
        {
            return;
        }

        BundleCompletedPatches.BundleCompleted -= OnBundleCompleted;
        AreaCompletedPatches.AreaCompleted -= OnAreaCompleted;
        JojaMembershipPatches.JojaMembershipPurchased -= OnJojaMilestone;
        JojaProjectPatches.JojaProjectPurchased -= OnJojaMilestone;
        JojaMovieTheaterPatches.JojaMovieTheaterPurchased -= OnJojaMilestone;
        _isRegistered = false;
    }

    /// <summary>贡献包完成时写入里程碑事件。</summary>
    private void OnBundleCompleted(object? sender, MilestoneEventArgs e)
    {
        SaveMilestoneEvent(e);
    }

    /// <summary>区域完成时写入区域完成里程碑；若所有区域均完成，再写入社区中心整体完成里程碑。</summary>
    private void OnAreaCompleted(object? sender, AreaCompletedEventArgs e)
    {
        if (Context.IsMultiplayer)
        {
            return;
        }

        SaveMilestoneEvent(
            new MilestoneEventArgs(
                MilestoneEventArgs.CategoryCommunityCenter,
                null,
                null,
                e.AreaId,
                e.AreaName,
                null,
                null,
                e.Rewards
            )
        );

        if (e.IsAllAreasComplete)
        {
            SaveMilestoneEvent(
                new MilestoneEventArgs(
                    MilestoneEventArgs.CategoryCommunityCenter,
                    null,
                    null,
                    null,
                    null,
                    null,
                    null,
                    Array.Empty<MilestoneRewardEventArgs>()
                )
            );
        }
    }

    /// <summary>Joja 会员、社区发展项目或电影院购买成功时写入里程碑事件。</summary>
    private void OnJojaMilestone(object? sender, MilestoneEventArgs e)
    {
        SaveMilestoneEvent(e);
    }

    /// <summary>将里程碑事件映射为 <see cref="GameEvent"/>、输出日志并写入数据库。</summary>
    private void SaveMilestoneEvent(MilestoneEventArgs eventArgs)
    {
        if (Context.IsMultiplayer)
        {
            return;
        }

        GameEvent gameEvent = CreateGameEvent(eventArgs.Category);

        Monitor.Log(
            "MilestoneEventListener：里程碑事件触发。"
                + $"EventType={gameEvent.EventType}，Category={gameEvent.Category}，SaveId={gameEvent.SaveId}，"
                + $"GameDay={gameEvent.GameDay}，GameTime={gameEvent.GameTime}，OccurredAt={gameEvent.OccurredAt:O}，"
                + $"WhichFarm={gameEvent.WhichFarm}，LocationName={gameEvent.LocationName ?? "(null)"}，"
                + $"TileX={gameEvent.TileX?.ToString() ?? "(null)"}，TileY={gameEvent.TileY?.ToString() ?? "(null)"}；"
                + $"BundleId={eventArgs.BundleId?.ToString() ?? "(null)"}，BundleName={eventArgs.BundleName ?? "(null)"}，"
                + $"AreaId={eventArgs.AreaId?.ToString() ?? "(null)"}，AreaName={eventArgs.AreaName ?? "(null)"}，"
                + $"ProjectId={eventArgs.ProjectId ?? "(null)"}，ProjectName={eventArgs.ProjectName ?? "(null)"}，"
                + $"RewardCount={eventArgs.Rewards.Count}",
            LogLevel.Info
        );

        _gameEventService.SaveMilestoneEvent(gameEvent, eventArgs);
    }

    /// <summary>把事件触发时的当前游戏状态与玩家所在瓦片坐标映射为 <see cref="GameEvent"/>。</summary>
    private static GameEvent CreateGameEvent(string category)
    {
        return new GameEvent
        {
            EventType = MilestoneEventType,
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
