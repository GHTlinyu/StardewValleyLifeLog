using StardewModdingAPI;
using StardewValley;
using StardewValleyLifeLog.Events.HarmonyPatches;
using StardewValleyLifeLog.Events.Models;
using StardewValleyLifeLog.Events.Services;
using StardewValleyLifeLog.Events.Utils;

namespace StardewValleyLifeLog.Events.Listeners;

/// <summary>
/// 手工制作事件监听器。
/// </summary>
internal sealed class ItemCraftedEventListener
{
    private const string ItemCraftedEventType = "item_crafted";

    private readonly GameEventService _gameEventService;

    private bool _isRegistered;

    /// <summary>SMAPI 的 Mod 辅助接口。</summary>
    public IModHelper Helper { get; }

    /// <summary>日志输出接口。</summary>
    public IMonitor Monitor { get; }

    /// <summary>创建手工制作事件监听器。</summary>
    /// <param name="helper">SMAPI 的 Mod 辅助接口。</param>
    /// <param name="monitor">日志输出接口。</param>
    /// <param name="gameEventService">游戏事件入库服务。</param>
    public ItemCraftedEventListener(
        IModHelper helper,
        IMonitor monitor,
        GameEventService gameEventService
    )
    {
        Helper = helper;
        Monitor = monitor;
        _gameEventService = gameEventService;
    }

    /// <summary>注册手工制作事件的监听。</summary>
    public void Register()
    {
        if (_isRegistered)
        {
            return;
        }

        CraftingPageLeftClickPatches.ItemCrafted += OnItemCrafted;
        CraftingPageRightClickPatches.ItemCrafted += OnItemCrafted;
        _isRegistered = true;
    }

    /// <summary>取消已注册的手工制作事件监听。</summary>
    public void Unregister()
    {
        if (!_isRegistered)
        {
            return;
        }

        CraftingPageLeftClickPatches.ItemCrafted -= OnItemCrafted;
        CraftingPageRightClickPatches.ItemCrafted -= OnItemCrafted;
        _isRegistered = false;
    }

    /// <summary>手工制作成功时映射为 <see cref="GameEvent"/>、输出日志并写入数据库。</summary>
    private void OnItemCrafted(object? sender, ItemCraftedEventArgs e)
    {
        if (Context.IsMultiplayer)
        {
            return;
        }

        GameEvent gameEvent = CreateGameEvent(e);

        Monitor.Log(
            $"{nameof(ItemCraftedEventListener)}：已记录事件 {gameEvent.EventType}（GameDay={gameEvent.GameDay}，GameTime={gameEvent.GameTime}，SaveId={gameEvent.SaveId}）。",
            LogLevel.Info
        );

        _gameEventService.SaveItemCraftedEvent(gameEvent, e);
    }

    /// <summary>把当前游戏状态与玩家所在瓦片坐标映射为 <see cref="GameEvent"/>。</summary>
    private static GameEvent CreateGameEvent(ItemCraftedEventArgs eventArgs)
    {
        return new GameEvent
        {
            EventType = ItemCraftedEventType,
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
