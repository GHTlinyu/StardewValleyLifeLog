using System.Threading;
using System.Threading.Channels;

namespace StardewValleyLifeLog.Events.Services;

/// <summary>
/// 游戏事件异步队列：事件在游戏主线程触发时只入队，由后台消费者异步取出并写入数据库，
/// 避免在主线程直接执行数据库操作导致卡顿。
/// </summary>
/// <remarks>
/// 队列容量有界（默认 <see cref="DefaultCapacity"/>，可在构造函数中指定）。队列写满后进入“丢弃”状态，
/// 期间新事件直接丢弃，直到队列被取空后才恢复接收。
/// </remarks>
/// <typeparam name="T">队列中的事件类型。</typeparam>
internal sealed class GameEventQueue<T>
{
    /// <summary>队列默认容量。</summary>
    public const int DefaultCapacity = 10000;

    /// <summary>丢弃状态标记：为 <c>true</c> 时表示队列已写满，新事件直接丢弃，直到队列被取空。</summary>
    private bool _discarding;

    private readonly Channel<T> _channel;

    /// <summary>创建有界队列。</summary>
    /// <param name="capacity">队列容量，默认为 <see cref="DefaultCapacity"/>。</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="capacity"/> 小于 1 时抛出。</exception>
    public GameEventQueue(int capacity = DefaultCapacity)
    {
        if (capacity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), capacity, "队列容量必须为正数。");
        }

        _channel = Channel.CreateBounded<T>(
            new BoundedChannelOptions(capacity)
            {
                SingleReader = true,
                SingleWriter = false,
                AllowSynchronousContinuations = false,
            }
        );
    }

    /// <summary>将事件加入队列。该方法不会阻塞，可在游戏主线程调用。</summary>
    /// <returns>
    /// 入队成功返回 <c>true</c>；事件被丢弃（队列已写满进入丢弃状态，或队列已关闭）时返回 <c>false</c>。
    /// </returns>
    public bool Enqueue(T item)
    {
        // 处于丢弃状态：只有队列已被消费者取空时才恢复接收，否则新事件直接丢弃。
        if (Volatile.Read(ref _discarding))
        {
            if (_channel.Reader.TryPeek(out _))
            {
                return false;
            }

            Volatile.Write(ref _discarding, false);
        }

        if (_channel.Writer.TryWrite(item))
        {
            return true;
        }

        // 写入失败（队列已写满或已关闭）：进入丢弃状态，后续事件直接丢弃直到队列被取空。
        Volatile.Write(ref _discarding, true);
        return false;
    }

    /// <summary>异步逐个读取队列中的事件，供后台写入数据库的消费者使用。</summary>
    public IAsyncEnumerable<T> ReadAllAsync(CancellationToken cancellationToken = default) =>
        _channel.Reader.ReadAllAsync(cancellationToken);

    /// <summary>关闭队列，不再接收新事件；消费者读完剩余事件后结束。</summary>
    public void Complete() => _channel.Writer.TryComplete();
}
