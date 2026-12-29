namespace StardewValleyLifeLog.Memory.Utils;

/// <summary>每日记忆数据读取错误类型。</summary>
internal enum DailyMemoryError
{
    None,
    DatabaseUnavailable,
    ReadFailed,
}

/// <summary>每日记忆数据读取失败异常。</summary>
internal sealed class DailyMemoryException : Exception
{
    public DailyMemoryException(DailyMemoryError error, Exception? innerException = null)
        : base(error.ToString(), innerException)
    {
        Error = error;
    }

    public DailyMemoryError Error { get; }
}
