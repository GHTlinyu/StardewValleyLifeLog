using StardewModdingAPI;
using StardewValley;
using StardewValleyLifeLog.Events.HarmonyPatches;
using StardewValleyLifeLog.Events.Models;
using StardewValleyLifeLog.Events.Services;
using StardewValleyLifeLog.Events.Utils;

namespace StardewValleyLifeLog.Events.Listeners;

/// <summary>
/// 物品出售事件监听器。
/// </summary>
internal sealed class ItemSoldEventListener
{
    private const string ItemSoldEventType = "item_sold";
    private const string EconomyCategory = "economy";

    private readonly GameEventService _gameEventService;

    private bool _isRegistered;

    /// <summary>SMAPI 的 Mod 辅助接口。</summary>
    public IModHelper Helper { get; }

    /// <summary>日志输出接口。</summary>
    public IMonitor Monitor { get; }

    /// <summary>创建物品出售事件监听器。</summary>
    /// <param name="helper">SMAPI 的 Mod 辅助接口。</param>
    /// <param name="monitor">日志输出接口。</param>
    /// <param name="gameEventService">游戏事件入库服务。</param>
    public ItemSoldEventListener(
        IModHelper helper,
        IMonitor monitor,
        GameEventService gameEventService
    )
    {
        Helper = helper;
        Monitor = monitor;
        _gameEventService = gameEventService;
    }

    /// <summary>注册物品出售事件的监听。</summary>
    public void Register()
    {
        if (_isRegistered)
        {
            return;
        }

        ShopSellPatches.ItemSold += OnItemSold;
        ShippingSellPatches.ItemSold += OnItemSold;
        _isRegistered = true;
    }

    /// <summary>取消已注册的物品出售事件监听。</summary>
    public void Unregister()
    {
        if (!_isRegistered)
        {
            return;
        }

        ShopSellPatches.ItemSold -= OnItemSold;
        ShippingSellPatches.ItemSold -= OnItemSold;
        _isRegistered = false;
    }

    /// <summary>物品出售完成时映射为 <see cref="GameEvent"/>、输出日志并写入数据库。</summary>
    private void OnItemSold(object? sender, ItemSoldEventArgs e)
    {
        if (Context.IsMultiplayer)
        {
            return;
        }

        GameEvent gameEvent = CreateGameEvent();

        Monitor.Log(
            "ItemSoldEventListener：物品出售事件触发。"
                + $"EventType={gameEvent.EventType}，Category={gameEvent.Category}，SaveId={gameEvent.SaveId}，"
                + $"GameDay={gameEvent.GameDay}，GameTime={gameEvent.GameTime}，OccurredAt={gameEvent.OccurredAt:O}，"
                + $"WhichFarm={gameEvent.WhichFarm}，LocationName={gameEvent.LocationName ?? "(null)"}，"
                + $"TileX={gameEvent.TileX?.ToString() ?? "(null)"}，TileY={gameEvent.TileY?.ToString() ?? "(null)"}；"
                + $"ItemId={e.ItemId}，ItemName={e.ItemName}，Quantity={e.Quantity}，Quality={e.Quality}，"
                + $"UnitPrice={e.UnitPrice}，TotalPrice={e.TotalPrice}，Channel={e.Channel}，"
                + $"ShopId={e.ShopId ?? "(null)"}，ShopName={e.ShopName ?? "(null)"}",
            LogLevel.Info
        );

        _gameEventService.SaveItemSoldEvent(gameEvent, e);
    }

    /// <summary>把当前游戏状态映射为 <see cref="GameEvent"/>。</summary>
    private static GameEvent CreateGameEvent()
    {
        return new GameEvent
        {
            EventType = ItemSoldEventType,
            Category = EconomyCategory,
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
