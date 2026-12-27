namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 看电视事件数据：保存电视节目英文标识与固定中文显示名称。
/// </summary>
internal sealed class TvWatchedEventArgs : EventArgs
{
    /// <summary>创建看电视事件数据。</summary>
    /// <param name="programId">节目英文标识。</param>
    /// <param name="programName">节目固定中文显示名称。</param>
    public TvWatchedEventArgs(string programId, string programName)
    {
        ProgramId = programId;
        ProgramName = programName;
    }

    /// <summary>节目英文标识。</summary>
    public string ProgramId { get; }

    /// <summary>节目固定中文显示名称。</summary>
    public string ProgramName { get; }
}
