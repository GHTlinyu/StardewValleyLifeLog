using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewValley;
using StardewValley.Menus;
using StardewValleyLifeLog.Memory.Pages;

namespace StardewValleyLifeLog.UI;

/// <summary>
/// 日志查看界面：从加载页面存档入口打开，包含每日记忆与季节回忆两个页签。
/// </summary>
internal sealed class LogViewerMenu : IClickableMenu
{
    private const int MenuWidth = 1080;
    private const int MenuHeight = 680;

    private readonly LoadGameMenu _loadGameMenu;
    private readonly string _saveId;
    private readonly string _saveName;
    private readonly DailyMemoryPage _dailyPage;
    private SeasonMemoryPage? _seasonPage;

    private ViewerTab _selectedTab = ViewerTab.DailyMemory;
    private Rectangle _dailyTabRect;
    private Rectangle _seasonTabRect;
    private Rectangle _contentRect;
    private int _layoutViewportWidth = -1;
    private int _layoutViewportHeight = -1;

    public LogViewerMenu(LoadGameMenu parentMenu, string saveId, string saveName)
        : base(
            Math.Max(40, (Game1.uiViewport.Width - MenuWidth) / 2),
            Math.Max(20, (Game1.uiViewport.Height - MenuHeight) / 2),
            MenuWidth,
            MenuHeight,
            true
        )
    {
        _loadGameMenu = parentMenu;
        _saveId = saveId;
        _saveName = saveName;
        _dailyPage = new DailyMemoryPage(saveId);
        _loadGameMenu.AddDependency();
        EnsureViewportLayout(force: true);
    }

    public override void gameWindowSizeChanged(Rectangle oldBounds, Rectangle newBounds)
    {
        EnsureViewportLayout(force: true);
        _loadGameMenu.gameWindowSizeChanged(oldBounds, newBounds);
    }

    public override void draw(SpriteBatch b)
    {
        EnsureViewportLayout();
        Rectangle screen = new(0, 0, Game1.uiViewport.Width, Game1.uiViewport.Height);
        b.Draw(Game1.staminaRect, screen, Color.Black * 0.55f);
        UiDrawing.DrawPanel(
            b,
            new Rectangle(xPositionOnScreen, yPositionOnScreen, width, height)
        );

        int headerX = xPositionOnScreen + 40;
        int headerY = yPositionOnScreen + 24;
        int titleIconSize = 30;
        UiIcons.TryDraw(
            b,
            UiIcon.BookOpen,
            new Rectangle(
                headerX,
                headerY + Math.Max(0, (Game1.dialogueFont.LineSpacing - titleIconSize) / 2),
                titleIconSize,
                titleIconSize
            ),
            UiDrawing.HeadingColor
        );
        string titleText = UiRuntime.Text("log_viewer.title");
        UiDrawing.DrawText(
            b,
            Game1.dialogueFont,
            titleText,
            new Vector2(headerX + 42, headerY),
            UiDrawing.HeadingColor
        );
        if (!string.IsNullOrWhiteSpace(_saveName))
        {
            Vector2 saveSize = Game1.smallFont.MeasureString(_saveName);
            float titleRight =
                headerX + 42 + Game1.dialogueFont.MeasureString(titleText).X + 24;
            float saveX = Math.Max(
                titleRight,
                xPositionOnScreen + width - 100 - saveSize.X
            );
            UiDrawing.DrawText(
                b,
                Game1.smallFont,
                _saveName,
                new Vector2(saveX, headerY + 16),
                UiDrawing.MutedColor
            );
        }

        int tabY = yPositionOnScreen + 92;
        int tabWidth = 220;
        int tabHeight = 44;
        _dailyTabRect = new Rectangle(headerX, tabY, tabWidth, tabHeight);
        _seasonTabRect = new Rectangle(headerX + tabWidth + 12, tabY, tabWidth, tabHeight);
        DrawTabButton(
            b,
            _dailyTabRect,
            UiRuntime.Text("log_viewer.tab.daily_memory"),
            _selectedTab == ViewerTab.DailyMemory
        );
        DrawTabButton(
            b,
            _seasonTabRect,
            UiRuntime.Text("log_viewer.tab.season_memory"),
            _selectedTab == ViewerTab.SeasonMemory
        );

        int contentX = xPositionOnScreen + 32;
        int contentY = tabY + tabHeight + 14;
        _contentRect = new Rectangle(
            contentX,
            contentY,
            width - 64,
            Math.Max(80, yPositionOnScreen + height - contentY - 20)
        );

        if (_selectedTab == ViewerTab.DailyMemory)
        {
            _dailyPage.Draw(b, _contentRect);
        }
        else
        {
            EnsureSeasonPage().Draw(b, _contentRect);
        }

        upperRightCloseButton?.draw(b);
    }

    public override void receiveLeftClick(int x, int y, bool playSound)
    {
        EnsureViewportLayout();
        if (upperRightCloseButton is not null && upperRightCloseButton.containsPoint(x, y))
        {
            CloseMenu();
            return;
        }

        if (_dailyTabRect.Contains(x, y))
        {
            if (_selectedTab != ViewerTab.DailyMemory)
            {
                _selectedTab = ViewerTab.DailyMemory;
                Game1.playSound("drumkit6");
            }
            return;
        }

        if (_seasonTabRect.Contains(x, y))
        {
            if (_selectedTab != ViewerTab.SeasonMemory)
            {
                _selectedTab = ViewerTab.SeasonMemory;
                Game1.playSound("drumkit6");
            }
            return;
        }

        if (
            _selectedTab == ViewerTab.DailyMemory
            && _contentRect.Contains(x, y)
            && _dailyPage.HandleLeftClick(x, y, playSound)
        )
        {
            return;
        }

        if (
            _selectedTab == ViewerTab.SeasonMemory
            && _contentRect.Contains(x, y)
            && EnsureSeasonPage().HandleLeftClick(x, y, playSound)
        )
        {
            return;
        }
    }

    public override void leftClickHeld(int x, int y)
    {
        if (_selectedTab == ViewerTab.DailyMemory)
        {
            _dailyPage.HandleLeftClickHeld(x, y);
        }
        else
        {
            _seasonPage?.HandleLeftClickHeld(x, y);
        }
    }

    public override void releaseLeftClick(int x, int y)
    {
        if (_selectedTab == ViewerTab.DailyMemory)
        {
            _dailyPage.HandleReleaseLeftClick();
        }
        else
        {
            _seasonPage?.HandleReleaseLeftClick();
        }
    }

    public override void receiveScrollWheelAction(int direction)
    {
        if (_selectedTab == ViewerTab.DailyMemory)
        {
            _dailyPage.ReceiveScrollWheelAction(direction);
        }
        else
        {
            EnsureSeasonPage().ReceiveScrollWheelAction(direction);
        }
    }

    public override void receiveKeyPress(Keys key)
    {
        if (
            _selectedTab == ViewerTab.DailyMemory
            && _dailyPage.HandleKeyPress(key)
        )
        {
            return;
        }

        if (
            _selectedTab == ViewerTab.SeasonMemory
            && EnsureSeasonPage().HandleKeyPress(key)
        )
        {
            return;
        }

        if (Game1.options.doesInputListContain(Game1.options.menuButton, key))
        {
            CloseMenu();
            return;
        }

        base.receiveKeyPress(key);
    }

    private void CloseMenu()
    {
        Game1.playSound("bigDeSelect");
        TitleMenu.subMenu = _loadGameMenu;
        _loadGameMenu.RemoveDependency();
    }

    private void EnsureViewportLayout(bool force = false)
    {
        int viewportWidth = Game1.uiViewport.Width;
        int viewportHeight = Game1.uiViewport.Height;
        if (
            !force
            && viewportWidth == _layoutViewportWidth
            && viewportHeight == _layoutViewportHeight
        )
        {
            return;
        }

        _layoutViewportWidth = viewportWidth;
        _layoutViewportHeight = viewportHeight;
        width = Math.Min(MenuWidth, Math.Max(360, viewportWidth - 40));
        height = Math.Min(MenuHeight, Math.Max(260, viewportHeight - 40));
        xPositionOnScreen = Math.Max(0, (viewportWidth - width) / 2);
        yPositionOnScreen = Math.Max(0, (viewportHeight - height) / 2);
        if (upperRightCloseButton is not null)
        {
            upperRightCloseButton.bounds = new Rectangle(
                xPositionOnScreen + width - 36,
                yPositionOnScreen - 8,
                48,
                48
            );
        }
    }

    private void DrawTabButton(SpriteBatch b, Rectangle bounds, string label, bool active)
    {
        bool hovered = bounds.Contains(Game1.getMouseX(), Game1.getMouseY());
        UiDrawing.DrawButton(
            b,
            bounds,
            label,
            active,
            hovered
        );
    }

    private SeasonMemoryPage EnsureSeasonPage()
    {
        return _seasonPage ??= new SeasonMemoryPage(_saveId);
    }

    private enum ViewerTab
    {
        DailyMemory,
        SeasonMemory,
    }
}
