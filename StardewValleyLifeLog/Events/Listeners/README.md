# Events/Listeners

事件监听器模块：负责订阅 SMAPI / 游戏事件，并将需要记录的事件交给异步队列处理。

## 文件

- `CropEventListener.cs`：农作物操作事件监听器 `CropEventListener`，持有 `Helper`（`IModHelper`）与 `Monitor`（`IMonitor`）属性，提供 `Register()` / `Unregister()` 方法。

