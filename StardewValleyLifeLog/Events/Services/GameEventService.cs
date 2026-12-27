using System.Threading;
using StardewModdingAPI;
using StardewValleyLifeLog.Data.Entity;
using StardewValleyLifeLog.Data.Repositories;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.Services;

/// <summary>
/// 游戏事件入库服务：事件先进入有界队列，再由后台线程消费并交给对应数据仓储异步写入 SQLite。
/// </summary>
internal sealed class GameEventService
{
    private readonly GameEventQueue<PendingEventWrite> _queue = new();
    private readonly object _lifecycleLock = new();

    private Thread? _consumerThread;
    private CancellationTokenSource? _consumerCancellation;
    private long _pendingWriteCount;
    private int _shutdownStarted;
    private int _queueFullWarningLogged;
    private long _droppedEventCount;

    /// <summary>日志输出接口。</summary>
    public IMonitor Monitor { get; }

    /// <summary>创建游戏事件入库服务。</summary>
    /// <param name="monitor">日志输出接口。</param>
    public GameEventService(IMonitor monitor)
    {
        Monitor = monitor;
    }

    /// <summary>启动后台事件写入线程；应在数据库初始化成功后调用。</summary>
    public void Start()
    {
        lock (_lifecycleLock)
        {
            if (_consumerThread is not null || Volatile.Read(ref _shutdownStarted) != 0)
            {
                return;
            }

            CancellationTokenSource cancellation = new();
            Thread thread = new(() => ConsumeQueue(cancellation.Token))
            {
                Name = "StardewValleyLifeLog.GameEventWriter",
                IsBackground = true,
            };
            _consumerCancellation = cancellation;
            _consumerThread = thread;
            thread.Start();
        }
    }

    /// <summary>关闭事件队列并等待后台线程写完剩余事件；超过等待时间后取消剩余写入并记录未写入数量。</summary>
    /// <param name="timeout">等待后台写入队列写完的最长时间。</param>
    public void Shutdown(TimeSpan timeout)
    {
        if (Interlocked.Exchange(ref _shutdownStarted, 1) != 0)
        {
            return;
        }

        _queue.Complete();

        Thread? thread;
        CancellationTokenSource? cancellation;
        lock (_lifecycleLock)
        {
            thread = _consumerThread;
            cancellation = _consumerCancellation;
        }

        if (thread is null)
        {
            long pendingBeforeStart = Math.Max(0L, Interlocked.Read(ref _pendingWriteCount));
            if (pendingBeforeStart > 0)
            {
                Monitor.Log(
                    $"GameEventService：后台事件写入线程未启动，仍有 {pendingBeforeStart} 条事件未写入数据库。",
                    LogLevel.Warn
                );
            }
            return;
        }

        bool finished = thread.Join(timeout);
        long remaining = Math.Max(0L, Interlocked.Read(ref _pendingWriteCount));
        if (!finished)
        {
            cancellation?.Cancel();
            Monitor.Log(
                $"GameEventService：等待后台事件写入超时（{timeout.TotalSeconds:0.#} 秒），剩余未写入事件 {remaining} 条，结束等待。",
                LogLevel.Warn
            );
            return;
        }

        cancellation?.Dispose();
        if (remaining > 0)
        {
            Monitor.Log(
                $"GameEventService：后台事件写入线程已结束，仍有 {remaining} 条事件未写入数据库。",
                LogLevel.Warn
            );
        }
    }

    /// <summary>将事件写入任务加入队列。</summary>
    private bool EnqueueWrite(string eventType, Action writeAction)
    {
        if (Context.IsMultiplayer)
        {
            return false;
        }

        PendingEventWrite pending = new(eventType, writeAction);
        Interlocked.Increment(ref _pendingWriteCount);
        if (_queue.Enqueue(pending))
        {
            if (Interlocked.Exchange(ref _queueFullWarningLogged, 0) == 1)
            {
                long dropped = Interlocked.Exchange(ref _droppedEventCount, 0);
                Monitor.Log(
                    $"GameEventService：事件队列已恢复接收，此前共丢弃 {dropped} 条事件。",
                    LogLevel.Info
                );
            }
            return true;
        }

        Interlocked.Decrement(ref _pendingWriteCount);
        Interlocked.Increment(ref _droppedEventCount);
        if (Interlocked.Exchange(ref _queueFullWarningLogged, 1) == 0)
        {
            Monitor.Log(
                $"GameEventService：事件队列已满或已关闭，无法加入事件（EventType={eventType}），新事件将被丢弃直到队列被取空。",
                LogLevel.Warn
            );
        }
        return false;
    }

    /// <summary>后台线程消费队列并执行事件写入。</summary>
    private void ConsumeQueue(CancellationToken cancellationToken)
    {
        try
        {
            IAsyncEnumerator<PendingEventWrite> enumerator = _queue
                .ReadAllAsync(cancellationToken)
                .GetAsyncEnumerator(cancellationToken);
            try
            {
                while (enumerator.MoveNextAsync().AsTask().GetAwaiter().GetResult())
                {
                    PendingEventWrite pending = enumerator.Current;
                    try
                    {
                        pending.WriteAction();
                    }
                    catch (Exception ex)
                    {
                        Monitor.Log(
                            $"GameEventService：后台写入事件异常（EventType={pending.EventType}）：{ex}",
                            LogLevel.Error
                        );
                    }
                    finally
                    {
                        Interlocked.Decrement(ref _pendingWriteCount);
                    }
                }
            }
            finally
            {
                enumerator.DisposeAsync().AsTask().GetAwaiter().GetResult();
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
        catch (Exception ex)
        {
            Monitor.Log($"GameEventService：后台事件写入线程异常结束：{ex}", LogLevel.Error);
        }
    }

    /// <summary>队列中的待写入事件任务。</summary>
    private sealed class PendingEventWrite
    {
        public PendingEventWrite(string eventType, Action writeAction)
        {
            EventType = eventType;
            WriteAction = writeAction;
        }

        public string EventType { get; }

        public Action WriteAction { get; }
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SaveNpcDialogueEvent(GameEvent gameEvent, NpcDialogueEventArgs eventArgs)
    {
        return EnqueueWrite(gameEvent.EventType, () => WriteNpcDialogueEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条 NPC 对话事件及其对话详情。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">NPC 对话事件数据。</param>
    /// <returns>通用事件与对话详情均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WriteNpcDialogueEvent(GameEvent gameEvent, NpcDialogueEventArgs eventArgs)
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 npc_dialogue_event_details 写入（EventType={gameEvent.EventType}，NPC={eventArgs.NpcName}）。",
                LogLevel.Warn
            );
            return false;
        }

        NpcDialogueEventDetail detail = new()
        {
            GameEventId = gameEventId,
            NpcName = eventArgs.NpcName,
            NpcDisplayName = eventArgs.NpcDisplayName,
            DialogueText = eventArgs.DialogueText,
        };
        return NpcDialogueEventDetailRepository.Insert(detail, Monitor) != 0;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SaveHoeDiggingEvent(GameEvent gameEvent, HoeDiggingEventArgs eventArgs)
    {
        return EnqueueWrite(gameEvent.EventType, () => WriteHoeDiggingEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条锄头挖掘事件、挖掘详情及挖掘物品掉落。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">锄头挖掘事件数据。</param>
    /// <returns>通用事件、挖掘详情与全部掉落均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WriteHoeDiggingEvent(GameEvent gameEvent, HoeDiggingEventArgs eventArgs)
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 hoe_digging_event_details 与 hoe_digging_event_drops 写入（EventType={gameEvent.EventType}，Category={gameEvent.Category}）。",
                LogLevel.Warn
            );
            return false;
        }

        HoeDiggingEventDetail detail = new()
        {
            GameEventId = gameEventId,
            HoeLevel = eventArgs.HoeLevel,
            StaminaCost = eventArgs.StaminaCost,
            IsCharged = eventArgs.IsCharged,
        };
        if (HoeDiggingEventDetailRepository.Insert(detail, Monitor) == 0)
        {
            Monitor.Log(
                $"GameEventService：hoe_digging_event_details 写入失败，跳过 hoe_digging_event_drops 写入（GameEventId={gameEventId}）。",
                LogLevel.Warn
            );
            return false;
        }

        bool allDropsSaved = true;
        foreach (HoeDiggingDropEventArgs dropArgs in eventArgs.Drops)
        {
            HoeDiggingEventDrop drop = new()
            {
                GameEventId = gameEventId,
                ItemId = dropArgs.ItemId,
                ItemName = dropArgs.ItemName,
                Quantity = dropArgs.Quantity,
                Quality = dropArgs.Quality,
            };
            if (HoeDiggingEventDropRepository.Insert(drop, Monitor) == 0)
            {
                allDropsSaved = false;
            }
        }

        return allDropsSaved;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SaveItemPurchasedEvent(GameEvent gameEvent, ItemPurchasedEventArgs eventArgs)
    {
        return EnqueueWrite(gameEvent.EventType, () => WriteItemPurchasedEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条物品购买事件及其购买详情。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">物品购买事件数据。</param>
    /// <returns>通用事件与购买详情均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WriteItemPurchasedEvent(GameEvent gameEvent, ItemPurchasedEventArgs eventArgs)
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 item_purchased_event_details 写入（EventType={gameEvent.EventType}，ItemId={eventArgs.ItemId}，ShopId={eventArgs.ShopId}）。",
                LogLevel.Warn
            );
            return false;
        }

        ItemPurchasedEventDetail detail = new()
        {
            GameEventId = gameEventId,
            ItemId = eventArgs.ItemId,
            ItemName = eventArgs.ItemName,
            Quantity = eventArgs.Quantity,
            Quality = eventArgs.Quality,
            UnitPrice = eventArgs.UnitPrice,
            TotalPrice = eventArgs.TotalPrice,
            ShopId = eventArgs.ShopId,
            ShopName = eventArgs.ShopName,
        };
        return ItemPurchasedEventDetailRepository.Insert(detail, Monitor) != 0;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SaveItemSoldEvent(GameEvent gameEvent, ItemSoldEventArgs eventArgs)
    {
        return EnqueueWrite(gameEvent.EventType, () => WriteItemSoldEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条物品出售事件及其出售详情。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">物品出售事件数据。</param>
    /// <returns>通用事件与出售详情均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WriteItemSoldEvent(GameEvent gameEvent, ItemSoldEventArgs eventArgs)
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 item_sold_event_details 写入（EventType={gameEvent.EventType}，ItemId={eventArgs.ItemId}，Channel={eventArgs.Channel}）。",
                LogLevel.Warn
            );
            return false;
        }

        ItemSoldEventDetail detail = new()
        {
            GameEventId = gameEventId,
            ItemId = eventArgs.ItemId,
            ItemName = eventArgs.ItemName,
            Quantity = eventArgs.Quantity,
            Quality = eventArgs.Quality,
            UnitPrice = eventArgs.UnitPrice,
            TotalPrice = eventArgs.TotalPrice,
            Channel = eventArgs.Channel,
            ShopId = eventArgs.ShopId,
            ShopName = eventArgs.ShopName,
        };
        return ItemSoldEventDetailRepository.Insert(detail, Monitor) != 0;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SaveTrashCanSearchEvent(GameEvent gameEvent, TrashCanSearchEventArgs eventArgs)
    {
        return EnqueueWrite(gameEvent.EventType, () => WriteTrashCanSearchEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条翻垃圾桶事件及其详情。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">翻垃圾桶事件数据。</param>
    /// <returns>通用事件与翻垃圾桶详情均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WriteTrashCanSearchEvent(GameEvent gameEvent, TrashCanSearchEventArgs eventArgs)
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 trash_can_search_event_details 写入（EventType={gameEvent.EventType}，TrashCanId={eventArgs.TrashCanId}）。",
                LogLevel.Warn
            );
            return false;
        }

        TrashCanSearchEventDetail detail = new()
        {
            GameEventId = gameEventId,
            TrashCanId = eventArgs.TrashCanId,
            ItemId = eventArgs.ItemId,
            ItemName = eventArgs.ItemName,
            Quantity = eventArgs.Quantity,
            Quality = eventArgs.Quality,
            IsMegaSuccess = eventArgs.IsMegaSuccess,
            IsDoubleMegaSuccess = eventArgs.IsDoubleMegaSuccess,
            WitnessNpcId = eventArgs.WitnessNpcId,
            WitnessNpcName = eventArgs.WitnessNpcName,
            FriendshipChange = eventArgs.FriendshipChange,
        };
        return TrashCanSearchEventDetailRepository.Insert(detail, Monitor) != 0;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SaveCropPlantingEvent(GameEvent gameEvent, CropPlantingEventArgs eventArgs)
    {
        return EnqueueWrite(gameEvent.EventType, () => WriteCropPlantingEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条种植事件及其详情。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">种植事件数据。</param>
    /// <returns>通用事件与种植详情均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WriteCropPlantingEvent(GameEvent gameEvent, CropPlantingEventArgs eventArgs)
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 crop_planting_event_details 写入（EventType={gameEvent.EventType}，SeedId={eventArgs.SeedId}）。",
                LogLevel.Warn
            );
            return false;
        }

        CropPlantingEventDetail detail = new()
        {
            GameEventId = gameEventId,
            SeedId = eventArgs.SeedId,
            SeedName = eventArgs.SeedName,
            IsGardenPot = eventArgs.IsGardenPot,
        };
        return CropPlantingEventDetailRepository.Insert(detail, Monitor) != 0;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SaveTreePlantingEvent(GameEvent gameEvent, TreePlantingEventArgs eventArgs)
    {
        return EnqueueWrite(gameEvent.EventType, () => WriteTreePlantingEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条树苗种植事件及其详情。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">树苗种植事件数据。</param>
    /// <returns>通用事件与树苗种植详情均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WriteTreePlantingEvent(GameEvent gameEvent, TreePlantingEventArgs eventArgs)
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 tree_planting_event_details 写入（EventType={gameEvent.EventType}，ItemId={eventArgs.ItemId}）。",
                LogLevel.Warn
            );
            return false;
        }

        TreePlantingEventDetail detail = new()
        {
            GameEventId = gameEventId,
            ItemId = eventArgs.ItemId,
            ItemName = eventArgs.ItemName,
            IsGardenPot = eventArgs.IsGardenPot,
        };
        return TreePlantingEventDetailRepository.Insert(detail, Monitor) != 0;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SaveGrassPlantingEvent(GameEvent gameEvent, GrassPlantingEventArgs eventArgs)
    {
        return EnqueueWrite(gameEvent.EventType, () => WriteGrassPlantingEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条草籽种植事件及其详情。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">草籽种植事件数据。</param>
    /// <returns>通用事件与草籽种植详情均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WriteGrassPlantingEvent(GameEvent gameEvent, GrassPlantingEventArgs eventArgs)
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 grass_planting_event_details 写入（EventType={gameEvent.EventType}，ItemId={eventArgs.ItemId}）。",
                LogLevel.Warn
            );
            return false;
        }

        GrassPlantingEventDetail detail = new()
        {
            GameEventId = gameEventId,
            ItemId = eventArgs.ItemId,
            ItemName = eventArgs.ItemName,
        };
        return GrassPlantingEventDetailRepository.Insert(detail, Monitor) != 0;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SaveCropHarvestEvent(GameEvent gameEvent, CropHarvestEventArgs eventArgs)
    {
        return EnqueueWrite(gameEvent.EventType, () => WriteCropHarvestEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条农作物收获事件及其详情。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">农作物收获事件数据。</param>
    /// <returns>通用事件与农作物收获详情均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WriteCropHarvestEvent(GameEvent gameEvent, CropHarvestEventArgs eventArgs)
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 crop_harvest_event_details 写入（EventType={gameEvent.EventType}，Category={gameEvent.Category}，ItemId={eventArgs.ItemId}）。",
                LogLevel.Warn
            );
            return false;
        }

        CropHarvestEventDetail detail = new()
        {
            GameEventId = gameEventId,
            ItemId = eventArgs.ItemId,
            ItemName = eventArgs.ItemName,
            Quantity = eventArgs.Quantity,
            Quality = eventArgs.Quality,
        };
        return CropHarvestEventDetailRepository.Insert(detail, Monitor) != 0;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SaveFishCaughtEvent(GameEvent gameEvent, FishCaughtEventArgs eventArgs)
    {
        return EnqueueWrite(gameEvent.EventType, () => WriteFishCaughtEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条钓鱼事件、钓鱼详情及宝箱内物品。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">钓鱼事件数据。</param>
    /// <returns>通用事件、钓鱼详情与全部宝箱物品均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WriteFishCaughtEvent(GameEvent gameEvent, FishCaughtEventArgs eventArgs)
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 fish_caught_event_details 与 fish_caught_event_treasures 写入（EventType={gameEvent.EventType}，Category={gameEvent.Category}）。",
                LogLevel.Warn
            );
            return false;
        }

        FishCaughtEventDetail detail = new()
        {
            GameEventId = gameEventId,
            ItemId = eventArgs.ItemId,
            ItemName = eventArgs.ItemName,
            Quantity = eventArgs.Quantity,
            Quality = eventArgs.Quality,
            FishSize = eventArgs.FishSize,
            IsPerfect = eventArgs.IsPerfect,
            HasTreasure = eventArgs.HasTreasure,
            DurationSeconds = eventArgs.DurationSeconds,
        };
        if (FishCaughtEventDetailRepository.Insert(detail, Monitor) == 0)
        {
            Monitor.Log(
                $"GameEventService：fish_caught_event_details 写入失败，跳过 fish_caught_event_treasures 写入（GameEventId={gameEventId}）。",
                LogLevel.Warn
            );
            return false;
        }

        bool allTreasuresSaved = true;
        foreach (FishCaughtTreasureEventArgs treasureArgs in eventArgs.Treasures)
        {
            FishCaughtEventTreasure treasure = new()
            {
                GameEventId = gameEventId,
                ItemId = treasureArgs.ItemId,
                ItemName = treasureArgs.ItemName,
                Quantity = treasureArgs.Quantity,
                Quality = treasureArgs.Quality,
            };
            if (FishCaughtEventTreasureRepository.Insert(treasure, Monitor) == 0)
            {
                allTreasuresSaved = false;
            }
        }

        return allTreasuresSaved;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SaveForageCollectedEvent(
        GameEvent gameEvent,
        ForageCollectedEventArgs eventArgs
    )
    {
        return EnqueueWrite(gameEvent.EventType, () => WriteForageCollectedEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条采集事件及其详情。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">采集事件数据。</param>
    /// <returns>通用事件与采集详情均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WriteForageCollectedEvent(
        GameEvent gameEvent,
        ForageCollectedEventArgs eventArgs
    )
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 forage_collected_event_details 写入（EventType={gameEvent.EventType}，ItemId={eventArgs.ItemId}）。",
                LogLevel.Warn
            );
            return false;
        }

        ForageCollectedEventDetail detail = new()
        {
            GameEventId = gameEventId,
            ItemId = eventArgs.ItemId,
            ItemName = eventArgs.ItemName,
            Quantity = eventArgs.Quantity,
            Quality = eventArgs.Quality,
        };
        return ForageCollectedEventDetailRepository.Insert(detail, Monitor) != 0;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SaveTreeChoppedEvent(GameEvent gameEvent, TreeChoppedEventArgs eventArgs)
    {
        return EnqueueWrite(gameEvent.EventType, () => WriteTreeChoppedEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条伐木事件、伐木详情及伐木物品掉落。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">伐木事件数据。</param>
    /// <returns>通用事件、伐木详情与全部掉落均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WriteTreeChoppedEvent(GameEvent gameEvent, TreeChoppedEventArgs eventArgs)
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 tree_chopped_event_details 与 tree_chopped_event_drops 写入（EventType={gameEvent.EventType}，Category={gameEvent.Category}，TreeType={eventArgs.TreeType}）。",
                LogLevel.Warn
            );
            return false;
        }

        TreeChoppedEventDetail detail = new()
        {
            GameEventId = gameEventId,
            TreeType = eventArgs.TreeType,
        };
        if (TreeChoppedEventDetailRepository.Insert(detail, Monitor) == 0)
        {
            Monitor.Log(
                $"GameEventService：tree_chopped_event_details 写入失败，跳过 tree_chopped_event_drops 写入（GameEventId={gameEventId}，TreeType={eventArgs.TreeType}）。",
                LogLevel.Warn
            );
            return false;
        }

        bool allDropsSaved = true;
        foreach (TreeChoppedDropEventArgs dropArgs in eventArgs.Drops)
        {
            TreeChoppedEventDrop drop = new()
            {
                GameEventId = gameEventId,
                ItemId = dropArgs.ItemId,
                ItemName = dropArgs.ItemName,
                Quantity = dropArgs.Quantity,
                Quality = dropArgs.Quality,
            };
            if (TreeChoppedEventDropRepository.Insert(drop, Monitor) == 0)
            {
                allDropsSaved = false;
            }
        }

        return allDropsSaved;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SaveOreMinedEvent(GameEvent gameEvent, OreMinedEventArgs eventArgs)
    {
        return EnqueueWrite(gameEvent.EventType, () => WriteOreMinedEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条挖矿事件、挖矿详情及挖矿物品掉落。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">挖矿事件数据。</param>
    /// <returns>通用事件、挖矿详情与全部掉落均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WriteOreMinedEvent(GameEvent gameEvent, OreMinedEventArgs eventArgs)
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 ore_mined_event_details 与 ore_mined_event_drops 写入（EventType={gameEvent.EventType}，Category={gameEvent.Category}，StoneId={eventArgs.StoneId}）。",
                LogLevel.Warn
            );
            return false;
        }

        OreMinedEventDetail detail = new()
        {
            GameEventId = gameEventId,
            StoneId = eventArgs.StoneId,
            StoneType = eventArgs.StoneType,
            PickaxeLevel = eventArgs.PickaxeLevel,
        };
        if (OreMinedEventDetailRepository.Insert(detail, Monitor) == 0)
        {
            Monitor.Log(
                $"GameEventService：ore_mined_event_details 写入失败，跳过 ore_mined_event_drops 写入（GameEventId={gameEventId}，StoneId={eventArgs.StoneId}）。",
                LogLevel.Warn
            );
            return false;
        }

        bool allDropsSaved = true;
        foreach (OreMinedDropEventArgs dropArgs in eventArgs.Drops)
        {
            OreMinedEventDrop drop = new()
            {
                GameEventId = gameEventId,
                ItemId = dropArgs.ItemId,
                ItemName = dropArgs.ItemName,
                Quantity = dropArgs.Quantity,
                Quality = dropArgs.Quality,
            };
            if (OreMinedEventDropRepository.Insert(drop, Monitor) == 0)
            {
                allDropsSaved = false;
            }
        }

        return allDropsSaved;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SaveMuseumDonationEvent(
        GameEvent gameEvent,
        MuseumDonationEventArgs eventArgs
    )
    {
        return EnqueueWrite(gameEvent.EventType, () => WriteMuseumDonationEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条博物馆捐赠事件、捐赠详情及捐赠触发的奖励。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">博物馆捐赠事件数据。</param>
    /// <returns>通用事件、捐赠详情与全部奖励均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WriteMuseumDonationEvent(
        GameEvent gameEvent,
        MuseumDonationEventArgs eventArgs
    )
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 museum_donation_event_details 与 museum_donation_event_reward 写入（EventType={gameEvent.EventType}，ItemId={eventArgs.ItemId}）。",
                LogLevel.Warn
            );
            return false;
        }

        MuseumDonationEventDetail detail = new()
        {
            GameEventId = gameEventId,
            ItemId = eventArgs.ItemId,
            ItemName = eventArgs.ItemName,
        };
        if (MuseumDonationEventDetailRepository.Insert(detail, Monitor) == 0)
        {
            Monitor.Log(
                $"GameEventService：museum_donation_event_details 写入失败，跳过 museum_donation_event_reward 写入（GameEventId={gameEventId}，ItemId={eventArgs.ItemId}）。",
                LogLevel.Warn
            );
            return false;
        }

        bool allRewardsSaved = true;
        foreach (MuseumDonationRewardEventArgs rewardArgs in eventArgs.Rewards)
        {
            MuseumDonationEventReward reward = new()
            {
                GameEventId = gameEventId,
                RewardId = rewardArgs.RewardId,
                RewardItemId = rewardArgs.RewardItemId,
                RewardItemName = rewardArgs.RewardItemName,
                Quantity = rewardArgs.Quantity,
            };
            if (MuseumDonationEventRewardRepository.Insert(reward, Monitor) == 0)
            {
                allRewardsSaved = false;
            }
        }

        return allRewardsSaved;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SaveQuestEvent(GameEvent gameEvent, QuestEventArgs eventArgs)
    {
        return EnqueueWrite(gameEvent.EventType, () => WriteQuestEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条任务事件、任务详情及任务完成奖励。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">任务事件数据。</param>
    /// <returns>通用事件、任务详情与全部奖励均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WriteQuestEvent(GameEvent gameEvent, QuestEventArgs eventArgs)
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 quest_event_details 与 quest_event_rewards 写入（EventType={gameEvent.EventType}，QuestId={eventArgs.QuestId}，Status={eventArgs.Status}）。",
                LogLevel.Warn
            );
            return false;
        }

        QuestEventDetail detail = new()
        {
            GameEventId = gameEventId,
            QuestId = eventArgs.QuestId,
            QuestName = eventArgs.QuestName,
            QuestDescription = eventArgs.QuestDescription,
            CurrentObjective = eventArgs.CurrentObjective,
            NpcId = eventArgs.NpcId,
            NpcName = eventArgs.NpcName,
            Status = eventArgs.Status,
        };
        if (QuestEventDetailRepository.Insert(detail, Monitor) == 0)
        {
            Monitor.Log(
                $"GameEventService：quest_event_details 写入失败，跳过 quest_event_rewards 写入（GameEventId={gameEventId}，QuestId={eventArgs.QuestId}，Status={eventArgs.Status}）。",
                LogLevel.Warn
            );
            return false;
        }

        bool allRewardsSaved = true;
        foreach (QuestRewardEventArgs rewardArgs in eventArgs.Rewards)
        {
            QuestEventReward reward = new()
            {
                GameEventId = gameEventId,
                RewardType = rewardArgs.RewardType,
                RewardId = rewardArgs.RewardId,
                RewardName = rewardArgs.RewardName,
                Quantity = rewardArgs.Quantity,
            };
            if (QuestEventRewardRepository.Insert(reward, Monitor) == 0)
            {
                allRewardsSaved = false;
            }
        }

        return allRewardsSaved;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SaveItemCraftedEvent(GameEvent gameEvent, ItemCraftedEventArgs eventArgs)
    {
        return EnqueueWrite(gameEvent.EventType, () => WriteItemCraftedEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条手工制作事件及其制作详情。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">手工制作事件数据。</param>
    /// <returns>通用事件与制作详情均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WriteItemCraftedEvent(GameEvent gameEvent, ItemCraftedEventArgs eventArgs)
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 item_crafted_event_details 写入（EventType={gameEvent.EventType}，ItemId={eventArgs.ItemId}）。",
                LogLevel.Warn
            );
            return false;
        }

        ItemCraftedEventDetail detail = new()
        {
            GameEventId = gameEventId,
            ItemId = eventArgs.ItemId,
            ItemName = eventArgs.ItemName,
            Quantity = eventArgs.Quantity,
        };
        return ItemCraftedEventDetailRepository.Insert(detail, Monitor) != 0;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SaveItemCookedEvent(GameEvent gameEvent, ItemCookedEventArgs eventArgs)
    {
        return EnqueueWrite(gameEvent.EventType, () => WriteItemCookedEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条烹饪事件及其烹饪详情。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">烹饪事件数据。</param>
    /// <returns>通用事件与烹饪详情均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WriteItemCookedEvent(GameEvent gameEvent, ItemCookedEventArgs eventArgs)
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 item_cooked_event_details 写入（EventType={gameEvent.EventType}，ItemId={eventArgs.ItemId}）。",
                LogLevel.Warn
            );
            return false;
        }

        ItemCookedEventDetail detail = new()
        {
            GameEventId = gameEventId,
            ItemId = eventArgs.ItemId,
            ItemName = eventArgs.ItemName,
            Quantity = eventArgs.Quantity,
        };
        return ItemCookedEventDetailRepository.Insert(detail, Monitor) != 0;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SaveMonsterDefeatedEvent(
        GameEvent gameEvent,
        MonsterDefeatedEventArgs eventArgs
    )
    {
        return EnqueueWrite(gameEvent.EventType, () => WriteMonsterDefeatedEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条怪物击败事件、击败详情及怪物掉落。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">怪物击败事件数据。</param>
    /// <returns>通用事件、击败详情与全部掉落均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WriteMonsterDefeatedEvent(
        GameEvent gameEvent,
        MonsterDefeatedEventArgs eventArgs
    )
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 monster_defeated_event_details 与 monster_defeated_event_drops 写入（EventType={gameEvent.EventType}，MonsterId={eventArgs.MonsterId}）。",
                LogLevel.Warn
            );
            return false;
        }

        MonsterDefeatedEventDetail detail = new()
        {
            GameEventId = gameEventId,
            MonsterId = eventArgs.MonsterId,
            MonsterName = eventArgs.MonsterName,
            FloorLevel = eventArgs.FloorLevel,
            Weapon = eventArgs.Weapon,
            WeaponId = eventArgs.WeaponId,
            WeaponLevel = eventArgs.WeaponLevel,
        };
        if (MonsterDefeatedEventDetailRepository.Insert(detail, Monitor) == 0)
        {
            Monitor.Log(
                $"GameEventService：monster_defeated_event_details 写入失败，跳过 monster_defeated_event_drops 写入（GameEventId={gameEventId}，MonsterId={eventArgs.MonsterId}）。",
                LogLevel.Warn
            );
            return false;
        }

        bool allDropsSaved = true;
        foreach (MonsterDefeatedDropEventArgs dropArgs in eventArgs.Drops)
        {
            MonsterDefeatedEventDrop drop = new()
            {
                GameEventId = gameEventId,
                ItemId = dropArgs.ItemId,
                ItemName = dropArgs.ItemName,
                Quantity = dropArgs.Quantity,
                Quality = dropArgs.Quality,
            };
            if (MonsterDefeatedEventDropRepository.Insert(drop, Monitor) == 0)
            {
                allDropsSaved = false;
            }
        }

        return allDropsSaved;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SavePlayerFaintedEvent(
        GameEvent gameEvent,
        PlayerFaintedEventArgs eventArgs
    )
    {
        return EnqueueWrite(gameEvent.EventType, () => WritePlayerFaintedEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条玩家晕倒/击倒事件、详情及损失物品记录。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">玩家晕倒/击倒事件数据。</param>
    /// <returns>通用事件、详情与全部损失物品均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WritePlayerFaintedEvent(
        GameEvent gameEvent,
        PlayerFaintedEventArgs eventArgs
    )
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 player_fainted_event_details 与 player_fainted_event_lost_items 写入（EventType={gameEvent.EventType}，Category={gameEvent.Category}）。",
                LogLevel.Warn
            );
            return false;
        }

        PlayerFaintedEventDetail detail = new()
        {
            GameEventId = gameEventId,
            FloorLevel = eventArgs.FloorLevel,
            MonsterId = eventArgs.MonsterId,
            MonsterName = eventArgs.MonsterName,
            Stamina = eventArgs.Stamina,
            Health = eventArgs.Health,
        };
        if (PlayerFaintedEventDetailRepository.Insert(detail, Monitor) == 0)
        {
            Monitor.Log(
                $"GameEventService：player_fainted_event_details 写入失败，跳过 player_fainted_event_lost_items 写入（GameEventId={gameEventId}）。",
                LogLevel.Warn
            );
            return false;
        }

        bool allLostItemsSaved = true;
        foreach (
            PlayerFaintedLostItemEventArgs lostItemArgs in eventArgs.LostItems
        )
        {
            PlayerFaintedEventLostItem lostItem = new()
            {
                GameEventId = gameEventId,
                ItemId = lostItemArgs.ItemId,
                ItemName = lostItemArgs.ItemName,
                Quantity = lostItemArgs.Quantity,
                Quality = lostItemArgs.Quality,
            };
            if (PlayerFaintedEventLostItemRepository.Insert(lostItem, Monitor) == 0)
            {
                allLostItemsSaved = false;
            }
        }

        return allLostItemsSaved;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SaveMilestoneEvent(GameEvent gameEvent, MilestoneEventArgs eventArgs)
    {
        return EnqueueWrite(gameEvent.EventType, () => WriteMilestoneEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条里程碑事件、详情及奖励记录。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">里程碑事件数据。</param>
    /// <returns>通用事件、详情与全部奖励均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WriteMilestoneEvent(GameEvent gameEvent, MilestoneEventArgs eventArgs)
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 milestone_event_details 与 milestone_event_rewards 写入（EventType={gameEvent.EventType}，Category={gameEvent.Category}，BundleId={eventArgs.BundleId?.ToString() ?? "(null)"}，AreaId={eventArgs.AreaId?.ToString() ?? "(null)"}，ProjectId={eventArgs.ProjectId ?? "(null)"}）。",
                LogLevel.Warn
            );
            return false;
        }

        MilestoneEventDetail detail = new()
        {
            GameEventId = gameEventId,
            BundleId = eventArgs.BundleId,
            BundleName = eventArgs.BundleName,
            AreaId = eventArgs.AreaId,
            AreaName = eventArgs.AreaName,
            ProjectId = eventArgs.ProjectId,
            ProjectName = eventArgs.ProjectName,
        };
        if (MilestoneEventDetailRepository.Insert(detail, Monitor) == 0)
        {
            Monitor.Log(
                $"GameEventService：milestone_event_details 写入失败，跳过 milestone_event_rewards 写入（GameEventId={gameEventId}，Category={gameEvent.Category}）。",
                LogLevel.Warn
            );
            return false;
        }

        bool allRewardsSaved = true;
        foreach (MilestoneRewardEventArgs rewardArgs in eventArgs.Rewards)
        {
            MilestoneEventReward reward = new()
            {
                GameEventId = gameEventId,
                RewardType = rewardArgs.RewardType,
                RewardId = rewardArgs.RewardId,
                RewardName = rewardArgs.RewardName,
                Quantity = rewardArgs.Quantity,
                Quality = rewardArgs.Quality,
            };
            if (MilestoneEventRewardRepository.Insert(reward, Monitor) == 0)
            {
                allRewardsSaved = false;
            }
        }

        return allRewardsSaved;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SaveArtisanGoodsHarvestEvent(
        GameEvent gameEvent,
        ArtisanGoodsHarvestEventArgs eventArgs
    )
    {
        return EnqueueWrite(gameEvent.EventType, () => WriteArtisanGoodsHarvestEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条手工制品收获事件及其详情。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">手工制品收获事件数据。</param>
    /// <returns>通用事件与收获详情均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WriteArtisanGoodsHarvestEvent(
        GameEvent gameEvent,
        ArtisanGoodsHarvestEventArgs eventArgs
    )
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 artisan_goods_harvest_event_details 写入（EventType={gameEvent.EventType}，ItemId={eventArgs.ItemId}，MachineId={eventArgs.MachineId}）。",
                LogLevel.Warn
            );
            return false;
        }

        ArtisanGoodsHarvestEventDetail detail = new()
        {
            GameEventId = gameEventId,
            ItemId = eventArgs.ItemId,
            ItemName = eventArgs.ItemName,
            Quantity = eventArgs.Quantity,
            Quality = eventArgs.Quality,
            MachineId = eventArgs.MachineId,
            MachineName = eventArgs.MachineName,
        };
        return ArtisanGoodsHarvestEventDetailRepository.Insert(detail, Monitor) != 0;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SaveAnimalPettedEvent(
        GameEvent gameEvent,
        AnimalPettedEventArgs eventArgs
    )
    {
        return EnqueueWrite(gameEvent.EventType, () => WriteAnimalPettedEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条家畜摸摸事件及其详情。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">家畜摸摸事件数据。</param>
    /// <returns>通用事件与摸摸详情均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WriteAnimalPettedEvent(
        GameEvent gameEvent,
        AnimalPettedEventArgs eventArgs
    )
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 animal_petted_event_details 写入（EventType={gameEvent.EventType}，AnimalTypeId={eventArgs.AnimalTypeId}，AnimalUniqueId={eventArgs.AnimalUniqueId}）。",
                LogLevel.Warn
            );
            return false;
        }

        AnimalPettedEventDetail detail = new()
        {
            GameEventId = gameEventId,
            AnimalTypeId = eventArgs.AnimalTypeId,
            AnimalTypeName = eventArgs.AnimalTypeName,
            AnimalName = eventArgs.AnimalName,
            AnimalUniqueId = eventArgs.AnimalUniqueId,
            FriendshipBefore = eventArgs.FriendshipBefore,
            FriendshipAfter = eventArgs.FriendshipAfter,
        };
        return AnimalPettedEventDetailRepository.Insert(detail, Monitor) != 0;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SaveAnimalProduceCollectedEvent(
        GameEvent gameEvent,
        AnimalProduceCollectedEventArgs eventArgs
    )
    {
        return EnqueueWrite(gameEvent.EventType, () => WriteAnimalProduceCollectedEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条家畜产物收集事件及其详情。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">家畜产物收集事件数据。</param>
    /// <returns>通用事件与产物详情均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WriteAnimalProduceCollectedEvent(
        GameEvent gameEvent,
        AnimalProduceCollectedEventArgs eventArgs
    )
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 animal_produce_collected_event_details 写入（EventType={gameEvent.EventType}，ItemId={eventArgs.ItemId}）。",
                LogLevel.Warn
            );
            return false;
        }

        AnimalProduceCollectedEventDetail detail = new()
        {
            GameEventId = gameEventId,
            ItemId = eventArgs.ItemId,
            ItemName = eventArgs.ItemName,
            Quantity = eventArgs.Quantity,
            Quality = eventArgs.Quality,
            AnimalTypeId = eventArgs.AnimalTypeId,
            AnimalTypeName = eventArgs.AnimalTypeName,
            AnimalName = eventArgs.AnimalName,
            AnimalUniqueId = eventArgs.AnimalUniqueId,
        };
        return AnimalProduceCollectedEventDetailRepository.Insert(detail, Monitor) != 0;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SaveSkillLevelUpEvent(
        GameEvent gameEvent,
        SkillLevelUpEventArgs eventArgs
    )
    {
        return EnqueueWrite(gameEvent.EventType, () => WriteSkillLevelUpEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条玩家技能升级事件及其详情。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">玩家技能升级事件数据。</param>
    /// <returns>通用事件与升级详情均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WriteSkillLevelUpEvent(
        GameEvent gameEvent,
        SkillLevelUpEventArgs eventArgs
    )
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 skill_level_up_event_details 写入（EventType={gameEvent.EventType}，SkillId={eventArgs.SkillId}，LevelAfter={eventArgs.LevelAfter}）。",
                LogLevel.Warn
            );
            return false;
        }

        SkillLevelUpEventDetail detail = new()
        {
            GameEventId = gameEventId,
            SkillId = eventArgs.SkillId,
            SkillName = eventArgs.SkillName,
            LevelBefore = eventArgs.LevelBefore,
            LevelAfter = eventArgs.LevelAfter,
            ProfessionId = eventArgs.ProfessionId,
            ProfessionName = eventArgs.ProfessionName,
        };
        return SkillLevelUpEventDetailRepository.Insert(detail, Monitor) != 0;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SaveBombExplodedEvent(GameEvent gameEvent, BombExplodedEventArgs eventArgs)
    {
        return EnqueueWrite(gameEvent.EventType, () => WriteBombExplodedEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条炸弹爆炸事件、详情、被摧毁物与掉落物。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">炸弹爆炸事件数据。</param>
    /// <returns>通用事件、详情、全部被摧毁物与掉落均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WriteBombExplodedEvent(GameEvent gameEvent, BombExplodedEventArgs eventArgs)
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 bomb_explosion_event_details、bomb_explosion_event_destroyed_objects 与 bomb_explosion_event_drops 写入（EventType={gameEvent.EventType}，BombId={eventArgs.BombId}）。",
                LogLevel.Warn
            );
            return false;
        }

        BombExplosionEventDetail detail = new()
        {
            GameEventId = gameEventId,
            BombId = eventArgs.BombId,
            BombName = eventArgs.BombName,
            Radius = eventArgs.Radius,
        };
        if (BombExplosionEventDetailRepository.Insert(detail, Monitor) == 0)
        {
            Monitor.Log(
                $"GameEventService：bomb_explosion_event_details 写入失败，跳过被摧毁物与掉落写入（GameEventId={gameEventId}，BombId={eventArgs.BombId}）。",
                LogLevel.Warn
            );
            return false;
        }

        bool allDestroyedSaved = true;
        foreach (BombDestroyedObjectEventArgs destroyedArgs in eventArgs.DestroyedObjects)
        {
            BombExplosionEventDestroyedObject destroyedObject = new()
            {
                GameEventId = gameEventId,
                TargetType = destroyedArgs.TargetType,
                TargetId = destroyedArgs.TargetId,
                TargetName = destroyedArgs.TargetName,
                Quantity = destroyedArgs.Quantity,
            };
            if (BombExplosionEventDestroyedObjectRepository.Insert(destroyedObject, Monitor) == 0)
            {
                allDestroyedSaved = false;
            }
        }

        bool allDropsSaved = true;
        foreach (BombDropEventArgs dropArgs in eventArgs.Drops)
        {
            BombExplosionEventDrop drop = new()
            {
                GameEventId = gameEventId,
                ItemId = dropArgs.ItemId,
                ItemName = dropArgs.ItemName,
                Quantity = dropArgs.Quantity,
            };
            if (BombExplosionEventDropRepository.Insert(drop, Monitor) == 0)
            {
                allDropsSaved = false;
            }
        }

        return allDestroyedSaved && allDropsSaved;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SaveNpcGiftEvent(GameEvent gameEvent, NpcGiftEventArgs eventArgs)
    {
        return EnqueueWrite(gameEvent.EventType, () => WriteNpcGiftEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条 NPC 送礼事件及其详情。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">NPC 送礼事件数据。</param>
    /// <returns>通用事件与送礼详情均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WriteNpcGiftEvent(GameEvent gameEvent, NpcGiftEventArgs eventArgs)
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 npc_gift_event_details 写入（EventType={gameEvent.EventType}，NpcId={eventArgs.NpcId}，ItemId={eventArgs.ItemId}）。",
                LogLevel.Warn
            );
            return false;
        }

        NpcGiftEventDetail detail = new()
        {
            GameEventId = gameEventId,
            NpcId = eventArgs.NpcId,
            NpcName = eventArgs.NpcName,
            ItemId = eventArgs.ItemId,
            ItemName = eventArgs.ItemName,
            Quality = eventArgs.Quality,
            Reaction = eventArgs.Reaction,
            ResponseText = eventArgs.ResponseText,
        };
        return NpcGiftEventDetailRepository.Insert(detail, Monitor) != 0;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SaveNpcFriendshipChangedEvent(
        GameEvent gameEvent,
        NpcFriendshipChangedEventArgs eventArgs
    )
    {
        return EnqueueWrite(gameEvent.EventType, () => WriteNpcFriendshipChangedEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条 NPC 好感度变化事件及其详情。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">NPC 好感度变化事件数据。</param>
    /// <returns>通用事件与好感度变化详情均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WriteNpcFriendshipChangedEvent(
        GameEvent gameEvent,
        NpcFriendshipChangedEventArgs eventArgs
    )
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 npc_friendship_changed_event_details 写入（EventType={gameEvent.EventType}，NpcId={eventArgs.NpcId}，ChangeReason={eventArgs.ChangeReason}）。",
                LogLevel.Warn
            );
            return false;
        }

        NpcFriendshipChangedEventDetail detail = new()
        {
            GameEventId = gameEventId,
            NpcId = eventArgs.NpcId,
            NpcName = eventArgs.NpcName,
            FriendshipBefore = eventArgs.FriendshipBefore,
            FriendshipAfter = eventArgs.FriendshipAfter,
            FriendshipChange = eventArgs.FriendshipChange,
            ChangeReason = eventArgs.ChangeReason,
        };
        return NpcFriendshipChangedEventDetailRepository.Insert(detail, Monitor) != 0;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SaveCropWateringEvent(GameEvent gameEvent, CropWateringEventArgs eventArgs)
    {
        return EnqueueWrite(gameEvent.EventType, () => WriteCropWateringEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条农作物浇水事件及其详情。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">农作物浇水事件数据。</param>
    /// <returns>通用事件与浇水详情均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WriteCropWateringEvent(GameEvent gameEvent, CropWateringEventArgs eventArgs)
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 crop_watering_event_details 写入（EventType={gameEvent.EventType}，CropItemId={eventArgs.CropItemId ?? "(null)"}）。",
                LogLevel.Warn
            );
            return false;
        }

        CropWateringEventDetail detail = new()
        {
            GameEventId = gameEventId,
            CropItemId = eventArgs.CropItemId,
            CropItemName = eventArgs.CropItemName,
            CanLevel = eventArgs.CanLevel,
            IsCharged = eventArgs.IsCharged,
            StaminaCost = eventArgs.StaminaCost,
            IsGardenPot = eventArgs.IsGardenPot,
        };
        return CropWateringEventDetailRepository.Insert(detail, Monitor) != 0;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SaveCropFertilizingEvent(
        GameEvent gameEvent,
        CropFertilizingEventArgs eventArgs
    )
    {
        return EnqueueWrite(gameEvent.EventType, () => WriteCropFertilizingEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条农作物施肥事件及其详情。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">农作物施肥事件数据。</param>
    /// <returns>通用事件与施肥详情均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WriteCropFertilizingEvent(
        GameEvent gameEvent,
        CropFertilizingEventArgs eventArgs
    )
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 crop_fertilizing_event_details 写入（EventType={gameEvent.EventType}，FertilizerId={eventArgs.FertilizerId}）。",
                LogLevel.Warn
            );
            return false;
        }

        CropFertilizingEventDetail detail = new()
        {
            GameEventId = gameEventId,
            FertilizerId = eventArgs.FertilizerId,
            FertilizerName = eventArgs.FertilizerName,
            CropItemId = eventArgs.CropItemId,
            CropItemName = eventArgs.CropItemName,
            IsGardenPot = eventArgs.IsGardenPot,
        };
        return CropFertilizingEventDetailRepository.Insert(detail, Monitor) != 0;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SaveNpcHeartEvent(GameEvent gameEvent, NpcHeartEventEventArgs eventArgs)
    {
        return EnqueueWrite(gameEvent.EventType, () => WriteNpcHeartEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条 NPC 红心事件及其所有参与 NPC 的详情。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">NPC 红心事件数据。</param>
    /// <returns>通用事件与全部 NPC 详情均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WriteNpcHeartEvent(GameEvent gameEvent, NpcHeartEventEventArgs eventArgs)
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 npc_heart_event_details 写入（EventType={gameEvent.EventType}，EventId={eventArgs.EventId}）。",
                LogLevel.Warn
            );
            return false;
        }

        bool allNpcsSaved = true;
        foreach (NpcHeartEventNpcEventArgs npcArgs in eventArgs.Npcs)
        {
            NpcHeartEventDetail detail = new()
            {
                GameEventId = gameEventId,
                NpcId = npcArgs.NpcId,
                NpcName = npcArgs.NpcName,
                HeartPoints = npcArgs.HeartPoints,
                HeartLevelEvent = npcArgs.HeartLevelEvent,
            };
            if (NpcHeartEventDetailRepository.Insert(detail, Monitor) == 0)
            {
                allNpcsSaved = false;
            }
        }

        return allNpcsSaved;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SavePlayerOutfitChangedEvent(
        GameEvent gameEvent,
        PlayerOutfitChangedEventArgs eventArgs
    )
    {
        return EnqueueWrite(gameEvent.EventType, () => WritePlayerOutfitChangedEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条玩家穿搭事件及其详情。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">玩家穿搭事件数据。</param>
    /// <returns>通用事件与穿搭详情均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WritePlayerOutfitChangedEvent(
        GameEvent gameEvent,
        PlayerOutfitChangedEventArgs eventArgs
    )
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 player_outfit_changed_event_details 写入（EventType={gameEvent.EventType}，Category={gameEvent.Category}，ItemId={eventArgs.ItemId ?? "(null)"}，PreviousItemId={eventArgs.PreviousItemId ?? "(null)"}）。",
                LogLevel.Warn
            );
            return false;
        }

        PlayerOutfitChangedEventDetail detail = new()
        {
            GameEventId = gameEventId,
            ItemId = eventArgs.ItemId,
            ItemName = eventArgs.ItemName,
            PreviousItemId = eventArgs.PreviousItemId,
            PreviousItemName = eventArgs.PreviousItemName,
        };
        return PlayerOutfitChangedEventDetailRepository.Insert(detail, Monitor) != 0;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SaveTvWatchedEvent(GameEvent gameEvent, TvWatchedEventArgs eventArgs)
    {
        return EnqueueWrite(gameEvent.EventType, () => WriteTvWatchedEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条看电视事件及其详情。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">看电视事件数据。</param>
    /// <returns>通用事件与看电视详情均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WriteTvWatchedEvent(GameEvent gameEvent, TvWatchedEventArgs eventArgs)
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 tv_watched_event_details 写入（EventType={gameEvent.EventType}，ProgramId={eventArgs.ProgramId}）。",
                LogLevel.Warn
            );
            return false;
        }

        TvWatchedEventDetail detail = new()
        {
            GameEventId = gameEventId,
            ProgramId = eventArgs.ProgramId,
            ProgramName = eventArgs.ProgramName,
        };
        return TvWatchedEventDetailRepository.Insert(detail, Monitor) != 0;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SaveHomeDecorationEvent(GameEvent gameEvent, HomeDecorationEventArgs eventArgs)
    {
        return EnqueueWrite(gameEvent.EventType, () => WriteHomeDecorationEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条装修事件及其详情。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">装修事件数据。</param>
    /// <returns>通用事件与装修详情均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WriteHomeDecorationEvent(GameEvent gameEvent, HomeDecorationEventArgs eventArgs)
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 home_decoration_event_details 写入（EventType={gameEvent.EventType}，Category={gameEvent.Category}，ItemId={eventArgs.ItemId}）。",
                LogLevel.Warn
            );
            return false;
        }

        HomeDecorationEventDetail detail = new()
        {
            GameEventId = gameEventId,
            ItemId = eventArgs.ItemId,
            ItemName = eventArgs.ItemName,
        };
        return HomeDecorationEventDetailRepository.Insert(detail, Monitor) != 0;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">事件明细数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SavePhoneCallEvent(GameEvent gameEvent, PhoneCallEventArgs eventArgs)
    {
        return EnqueueWrite(gameEvent.EventType, () => WritePhoneCallEvent(gameEvent, eventArgs));
    }

    /// <summary>保存一条通电话事件及其详情。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <param name="eventArgs">通电话事件数据。</param>
    /// <returns>通用事件与通电话详情均写入成功返回 <c>true</c>；任一写入失败返回 <c>false</c>。</returns>
    private bool WritePhoneCallEvent(GameEvent gameEvent, PhoneCallEventArgs eventArgs)
    {
        int gameEventId = GameEventRepository.Insert(gameEvent, Monitor);
        if (gameEventId == 0)
        {
            Monitor.Log(
                $"GameEventService：game_events 写入失败，跳过 phone_call_event_details 写入（EventType={gameEvent.EventType}，Category={gameEvent.Category}，ActionId={eventArgs.ActionId}）。",
                LogLevel.Warn
            );
            return false;
        }

        PhoneCallEventDetail detail = new()
        {
            GameEventId = gameEventId,
            NpcId = eventArgs.NpcId,
            NpcName = eventArgs.NpcName,
            ActionId = eventArgs.ActionId,
            ActionName = eventArgs.ActionName,
        };
        return PhoneCallEventDetailRepository.Insert(detail, Monitor) != 0;
    }

    /// <summary>将事件数据加入异步写入队列，由后台写入线程写入数据库。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <returns>入队成功返回 <c>true</c>；队列已满或已关闭导致事件丢弃时返回 <c>false</c>。</returns>
    public bool SaveCalendarViewedEvent(GameEvent gameEvent)
    {
        return EnqueueWrite(gameEvent.EventType, () => WriteCalendarViewedEvent(gameEvent));
    }

    /// <summary>保存一条看日历事件（仅写入通用事件表，无详情表）。</summary>
    /// <param name="gameEvent">通用事件数据。</param>
    /// <returns>通用事件写入成功返回 <c>true</c>；写入失败返回 <c>false</c>。</returns>
    private bool WriteCalendarViewedEvent(GameEvent gameEvent)
    {
        return GameEventRepository.Insert(gameEvent, Monitor) != 0;
    }
}
