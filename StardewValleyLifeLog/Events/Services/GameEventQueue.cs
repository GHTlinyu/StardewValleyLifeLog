using System.Threading.Channels;

namespace StardewValleyLifeLog.Events.Services;

/// <summary>
/// 游戏事件异步队列：事件在游戏主线程触发时只入队，由后台消费者异步取出并写入数据库，
/// 避免在主线程直接执行数据库操作导致卡顿。
/// </summary>
/// <typeparam name="T">队列中的事件类型。</typeparam>
internal sealed class GameEventQueue<T>
{
    private readonly Channel<T> _channel = Channel.CreateUnbounded<T>(
        new UnboundedChannelOptions
        {
            SingleReader = true,
            SingleWriter = false,
            AllowSynchronousContinuations = false,
        }
    );

    /// <summary>将事件加入队列。该方法不会阻塞，可在游戏主线程调用。</summary>
    /// <returns>入队成功返回 <c>true</c>；队列已关闭时返回 <c>false</c>。</returns>
    public bool Enqueue(T item) => _channel.Writer.TryWrite(item);

    /// <summary>异步逐个读取队列中的事件，供后台写入数据库的消费者使用。</summary>
    public IAsyncEnumerable<T> ReadAllAsync(CancellationToken cancellationToken = default) =>
        _channel.Reader.ReadAllAsync(cancellationToken);

    /// <summary>关闭队列，不再接收新事件；消费者读完剩余事件后结束。</summary>
    public void Complete() => _channel.Writer.TryComplete();
}
