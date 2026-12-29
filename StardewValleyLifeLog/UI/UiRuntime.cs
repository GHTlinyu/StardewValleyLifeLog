using StardewModdingAPI;

namespace StardewValleyLifeLog.UI;

/// <summary>
/// 界面运行时上下文：保存 Mod 辅助接口与日志接口，供界面与补丁读取多语言与图片素材。
/// </summary>
internal static class UiRuntime
{
    private static IModHelper? _helper;
    private static IMonitor? _monitor;

    /// <summary>初始化界面运行时上下文；应在 Mod 入口最先调用。</summary>
    public static void Initialize(IModHelper helper, IMonitor monitor)
    {
        _helper = helper;
        _monitor = monitor;
    }

    /// <summary>SMAPI 的 Mod 辅助接口。</summary>
    public static IModHelper Helper =>
        _helper ?? throw new InvalidOperationException("界面运行时上下文尚未初始化。");

    /// <summary>日志输出接口。</summary>
    public static IMonitor Monitor =>
        _monitor ?? throw new InvalidOperationException("界面运行时上下文尚未初始化。");

    /// <summary>读取当前游戏语言对应的多语言文本。</summary>
    public static string Text(string key, object? tokens = null)
    {
        Translation translation = tokens is null
            ? Helper.Translation.Get(key)
            : Helper.Translation.Get(key, tokens);
        return translation.ToString();
    }
}
