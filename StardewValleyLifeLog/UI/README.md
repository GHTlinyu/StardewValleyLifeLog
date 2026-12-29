# UI

界面模块：加载页面存档日志入口、日志查看菜单框架、通用界面绘制工具与素材 / 多语言运行时上下文。

## 文件

- `LoadGameLogEntryPatches.cs`：Harmony 补丁，在 `LoadGameMenu` 每个存在日志数据的存档槽位绘制独立日志按钮；点击按钮打开日志查看界面，不影响原有点击存档加载。
- `LogViewerMenu.cs`：日志查看菜单（`IClickableMenu`），包含「每日记忆」「季节回忆」两个页签；分别调用 Memory 模块 `Pages/` 下的每日记忆页面与季节回忆页面；关闭后返回原加载页面；窗口尺寸或全屏切换时重新居中适配、重定位关闭按钮并同步通知原加载页面更新布局。
- `UiRuntime.cs`：界面运行时上下文，保存 `IModHelper` 与 `IMonitor`，提供当前游戏语言的 SMAPI i18n 文本读取方法。
- `UiAssets.cs`：界面图片素材加载与缓存（`assets/images/...`），缺失时返回 `null` 由绘制层显示占位。
- `UiIcons.cs`：界面图标渲染器（`FontStashSharp.MonoGame` + Font Awesome Free Solid 字体），提供图标枚举、时间轴分组图标映射与按目标矩形缩放居中绘制。
- `UiDrawing.cs`：界面绘制辅助方法（圆角按钮、图标按钮、统一背景色面板、无边框卡片背景与裁剪绘制、图片或兜底图标、NPC 头像、文本换行与阴影绘制）。

## 图标与素材

- 图标字体：`assets/fonts/fa-solid-900.ttf`（Font Awesome Free 6.2.0 Solid），许可证见 `assets/fonts/FontAwesome-LICENSE.txt`；运行时由 `FontStashSharp.MonoGame` 渲染。
- 以下美术素材为可选覆盖项，文件不存在时使用内置图标，补充同名文件后自动生效：
  - `assets/images/ui/load_log_button.png`（48×48，加载页日志按钮图标，显示在圆角按钮内部；缺省显示书页图标与文字）
  - `assets/images/ui/empty_state.png`（96×96，空状态插图；缺省显示内置图标）
