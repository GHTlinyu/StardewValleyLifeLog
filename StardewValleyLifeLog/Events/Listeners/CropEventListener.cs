using StardewModdingAPI;
using StardewModdingAPI.Events;

namespace StardewValleyLifeLog.Events.Listeners;

/// <summary>
/// 农作物操作事件监听器。
/// </summary>
internal sealed class CropEventListener
{
    private bool _isRegistered;

    /// <summary>SMAPI 的 Mod 辅助接口。</summary>
    public IModHelper Helper { get; }

    /// <summary>日志输出接口。</summary>
    public IMonitor Monitor { get; }

    /// <summary>创建农作物操作事件监听器。</summary>
    /// <param name="helper">SMAPI 的 Mod 辅助接口。</param>
    /// <param name="monitor">日志输出接口。</param>
    public CropEventListener(IModHelper helper, IMonitor monitor)
    {
        Helper = helper;
        Monitor = monitor;
    }

    /// <summary>注册农作物操作相关事件的监听（当前为测试，订阅 <see cref="IPlayerEvents.InventoryChanged"/>）。</summary>
    public void Register()
    {
        if (_isRegistered)
        {
            return;
        }

        Helper.Events.Player.InventoryChanged += OnInventoryChanged;
        _isRegistered = true;
    }

    /// <summary>取消已注册的农作物操作相关事件监听。</summary>
    public void Unregister()
    {
        if (!_isRegistered)
        {
            return;
        }

        Helper.Events.Player.InventoryChanged -= OnInventoryChanged;
        _isRegistered = false;
    }

    /// <summary>测试用：玩家背包变化时输出日志，验证监听注册是否生效。</summary>
    private void OnInventoryChanged(object? sender, InventoryChangedEventArgs e)
    {
        if (!e.IsLocalPlayer)
        {
            return;
        }

        Monitor.Log(
            $"CropEventListener 测试：InventoryChanged 触发，玩家 {e.Player.Name}，"
                + $"新增 {e.Added.Count()} 项，移除 {e.Removed.Count()} 项，数量变化 {e.QuantityChanged.Count()} 项。",
            LogLevel.Info
        );
    }
}
