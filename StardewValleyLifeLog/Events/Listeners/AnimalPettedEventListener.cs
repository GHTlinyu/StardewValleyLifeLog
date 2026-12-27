using StardewModdingAPI;
using StardewValley;
using StardewValleyLifeLog.Events.HarmonyPatches;
using StardewValleyLifeLog.Events.Models;
using StardewValleyLifeLog.Events.Services;
using StardewValleyLifeLog.Events.Utils;

namespace StardewValleyLifeLog.Events.Listeners;

/// <summary>
/// 家畜摸摸事件监听器。
/// </summary>
internal sealed class AnimalPettedEventListener
{
    private const string AnimalPettedEventType = "animal_petted";
    private const string FarmAnimalCategory = "farm_animal";

    private readonly GameEventService _gameEventService;

    private bool _isRegistered;

    /// <summary>SMAPI 的 Mod 辅助接口。</summary>
    public IModHelper Helper { get; }

    /// <summary>日志输出接口。</summary>
    public IMonitor Monitor { get; }

    /// <summary>创建家畜摸摸事件监听器。</summary>
    /// <param name="helper">SMAPI 的 Mod 辅助接口。</param>
    /// <param name="monitor">日志输出接口。</param>
    /// <param name="gameEventService">游戏事件入库服务。</param>
    public AnimalPettedEventListener(
        IModHelper helper,
        IMonitor monitor,
        GameEventService gameEventService
    )
    {
        Helper = helper;
        Monitor = monitor;
        _gameEventService = gameEventService;
    }

    /// <summary>注册家畜摸摸事件的监听。</summary>
    public void Register()
    {
        if (_isRegistered)
        {
            return;
        }

        FarmAnimalPettedPatches.AnimalPetted += OnAnimalPetted;
        PetPettedPatches.AnimalPetted += OnAnimalPetted;
        _isRegistered = true;
    }

    /// <summary>取消已注册的家畜摸摸事件监听。</summary>
    public void Unregister()
    {
        if (!_isRegistered)
        {
            return;
        }

        FarmAnimalPettedPatches.AnimalPetted -= OnAnimalPetted;
        PetPettedPatches.AnimalPetted -= OnAnimalPetted;
        _isRegistered = false;
    }

    /// <summary>家畜摸摸成功时映射为 <see cref="GameEvent"/>、输出日志并写入数据库。</summary>
    private void OnAnimalPetted(object? sender, AnimalPettedEventArgs e)
    {
        if (Context.IsMultiplayer)
        {
            return;
        }

        GameEvent gameEvent = CreateGameEvent();

        Monitor.Log(
            "AnimalPettedEventListener：家畜摸摸事件触发。"
                + $"EventType={gameEvent.EventType}，Category={gameEvent.Category}，SaveId={gameEvent.SaveId}，"
                + $"GameDay={gameEvent.GameDay}，GameTime={gameEvent.GameTime}，OccurredAt={gameEvent.OccurredAt:O}，"
                + $"WhichFarm={gameEvent.WhichFarm}，LocationName={gameEvent.LocationName ?? "(null)"}，"
                + $"TileX={gameEvent.TileX?.ToString() ?? "(null)"}，TileY={gameEvent.TileY?.ToString() ?? "(null)"}；"
                + $"AnimalTypeId={e.AnimalTypeId}，AnimalTypeName={e.AnimalTypeName}，AnimalName={e.AnimalName}，"
                + $"AnimalUniqueId={e.AnimalUniqueId}，FriendshipBefore={e.FriendshipBefore}，FriendshipAfter={e.FriendshipAfter}",
            LogLevel.Info
        );

        _gameEventService.SaveAnimalPettedEvent(gameEvent, e);
    }

    /// <summary>把当前游戏状态与玩家所在瓦片坐标映射为 <see cref="GameEvent"/>。</summary>
    private static GameEvent CreateGameEvent()
    {
        return new GameEvent
        {
            EventType = AnimalPettedEventType,
            Category = FarmAnimalCategory,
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
