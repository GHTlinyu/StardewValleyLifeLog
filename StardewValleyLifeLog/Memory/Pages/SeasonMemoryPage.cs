using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewModdingAPI;
using StardewValley;
using StardewValleyLifeLog.Memory.Copy;
using StardewValleyLifeLog.Memory.Models;
using StardewValleyLifeLog.Memory.Repositories;
using StardewValleyLifeLog.Memory.Rules;
using StardewValleyLifeLog.Memory.Utils;
using StardewValleyLifeLog.UI;

namespace StardewValleyLifeLog.Memory.Pages;

/// <summary>
/// 日志查看界面中的季节回忆页签：负责季节选择、季节数据总览、生活领域卡片、季节重要时刻与 NPC 关系回顾的绘制与交互。
/// </summary>
internal sealed class SeasonMemoryPage
{
    private const int SeasonBarHeight = 52;
    private const int ScrollBarWidth = 10;
    private const int ScrollStep = 48;
    private const int SeasonListRowHeight = 34;
    private const int SeasonListMaxRows = 8;
    private const int SectionIconSize = 24;
    private const int LabelIconSize = 16;
    private const int IconTextGap = 6;
    private const int CardPaddingX = 18;
    private const int CardPaddingY = 14;
    private const int CardGap = 14;
    private const int CardRadius = 14;
    private const int DomainColumnGap = 12;
    private const int DomainRowGap = 12;
    private const int DomainCardPaddingX = 14;
    private const int DomainCardPaddingY = 12;
    private const int DomainTitleIconSize = 18;
    private const int NpcAvatarSize = 28;
    private const int NpcTextGap = 8;
    private const string EmptyStateAsset = "assets/images/ui/empty_state.png";

    private readonly string _saveId;
    private readonly List<LayoutItem> _layout = new();
    private readonly List<CardRegion> _cards = new();

    private List<SeasonKey> _seasons = new();
    private int _selectedSeasonIndex = -1;
    private SeasonMemoryReport _report = SeasonMemoryReportBuilder.Empty();
    private DailyMemoryError _error = DailyMemoryError.None;
    private int _contentHeight;
    private int _layoutWidth = -1;
    private int _scrollOffset;
    private bool _seasonListOpen;
    private int _seasonListOffset;
    private bool _draggingScrollBar;
    private int _scrollDragOffset;
    private Rectangle _scrollBarTrackRect;
    private Rectangle _scrollBarThumbRect;
    private Rectangle _scrollBarHitRect;

    private Rectangle _contentArea;
    private Rectangle _prevRect;
    private Rectangle _seasonRect;
    private Rectangle _nextRect;
    private Rectangle _viewportRect;
    private Rectangle _seasonListRect;

    public SeasonMemoryPage(string saveId)
    {
        _saveId = saveId;
        LoadSeasonsAndReport();
    }

    /// <summary>绘制季节选择条与当前季节回忆内容。</summary>
    public void Draw(SpriteBatch b, Rectangle area)
    {
        _contentArea = area;
        DrawSeasonBar(b, area);
        Rectangle viewport = new(
            area.X,
            area.Y + SeasonBarHeight + 4,
            area.Width,
            Math.Max(0, area.Height - SeasonBarHeight - 4)
        );
        _viewportRect = viewport;

        int layoutWidth = Math.Max(120, viewport.Width - 20 - ScrollBarWidth);
        EnsureLayout(layoutWidth);
        int maxScroll = Math.Max(0, _contentHeight - viewport.Height);
        _scrollOffset = Math.Clamp(_scrollOffset, 0, maxScroll);

        int contentX = viewport.X + 10;
        int contentY = viewport.Y;
        int visibleTop = contentY;
        int visibleBottom = contentY + viewport.Height;

        foreach (CardRegion card in _cards)
        {
            Rectangle cardBounds = new(
                contentX + card.X,
                contentY + card.Y - _scrollOffset,
                card.Width,
                card.Height
            );
            UiDrawing.DrawRoundedFillClipped(
                b,
                cardBounds,
                card.Color,
                CardRadius,
                visibleTop,
                visibleBottom
            );
        }

        foreach (LayoutItem item in _layout)
        {
            int drawY = contentY + item.Y - _scrollOffset;
            if (drawY < visibleTop || drawY + item.Height > visibleBottom)
            {
                continue;
            }
            DrawLayoutItem(b, item, contentX, drawY);
        }

        _scrollBarTrackRect = default;
        _scrollBarThumbRect = default;
        _scrollBarHitRect = default;
        if (_contentHeight > viewport.Height)
        {
            DrawScrollBar(b, viewport, maxScroll);
        }
        else
        {
            _draggingScrollBar = false;
        }

        if (_seasonListOpen && _seasons.Count > 0)
        {
            DrawSeasonList(b, viewport);
        }
    }

    /// <summary>处理左键点击；返回是否消费本次点击。</summary>
    public bool HandleLeftClick(int x, int y, bool playSound)
    {
        if (_seasons.Count > 0)
        {
            if (_prevRect.Contains(x, y) && _selectedSeasonIndex + 1 < _seasons.Count)
            {
                SelectSeason(_selectedSeasonIndex + 1, playSound);
                return true;
            }
            if (_nextRect.Contains(x, y) && _selectedSeasonIndex > 0)
            {
                SelectSeason(_selectedSeasonIndex - 1, playSound);
                return true;
            }
            if (_seasonRect.Contains(x, y))
            {
                _seasonListOpen = !_seasonListOpen;
                _seasonListOffset = 0;
                PlaySound(playSound, "drumkit6");
                return true;
            }
        }

        if (_seasonListOpen)
        {
            if (_seasonListRect.Contains(x, y))
            {
                int row = (y - (_seasonListRect.Y + 36)) / SeasonListRowHeight;
                int index = _seasonListOffset + row;
                if (row >= 0 && index >= 0 && index < _seasons.Count)
                {
                    SelectSeason(index, playSound);
                }
                return true;
            }

            _seasonListOpen = false;
            return true;
        }

        if (TryBeginScrollBarDrag(x, y))
        {
            return true;
        }

        return false;
    }

    /// <summary>处理按住左键拖动：正在拖拽滚动条时按鼠标位置更新滚动偏移。</summary>
    public bool HandleLeftClickHeld(int x, int y)
    {
        if (!_draggingScrollBar)
        {
            return false;
        }

        UpdateScrollFromScrollBarDrag(y);
        return true;
    }

    /// <summary>处理左键释放：结束滚动条拖拽状态。</summary>
    public bool HandleReleaseLeftClick()
    {
        if (!_draggingScrollBar)
        {
            return false;
        }

        _draggingScrollBar = false;
        return true;
    }

    /// <summary>处理鼠标滚轮：季节列表打开时滚动列表，否则滚动内容。</summary>
    public void ReceiveScrollWheelAction(int direction)
    {
        int steps = Math.Sign(direction);
        if (steps == 0)
        {
            return;
        }

        if (_seasonListOpen)
        {
            int maxOffset = Math.Max(0, _seasons.Count - SeasonListMaxRows);
            _seasonListOffset = Math.Clamp(_seasonListOffset - steps, 0, maxOffset);
            return;
        }

        int maxScroll = GetMaxScroll();
        _scrollOffset = Math.Clamp(_scrollOffset - steps * ScrollStep, 0, maxScroll);
    }

    /// <summary>处理键盘按键：方向键 / PageUp / PageDown 滚动内容或切换季节。</summary>
    public bool HandleKeyPress(Keys key)
    {
        if (_seasonListOpen)
        {
            int maxOffset = Math.Max(0, _seasons.Count - SeasonListMaxRows);
            if (key == Keys.Up)
            {
                _seasonListOffset = Math.Clamp(_seasonListOffset - 1, 0, maxOffset);
                return true;
            }
            if (key == Keys.Down)
            {
                _seasonListOffset = Math.Clamp(_seasonListOffset + 1, 0, maxOffset);
                return true;
            }
            if (key == Keys.Escape)
            {
                _seasonListOpen = false;
                return true;
            }
        }

        int maxScroll = GetMaxScroll();
        switch (key)
        {
            case Keys.Up:
                _scrollOffset = Math.Clamp(_scrollOffset - ScrollStep, 0, maxScroll);
                return true;
            case Keys.Down:
                _scrollOffset = Math.Clamp(_scrollOffset + ScrollStep, 0, maxScroll);
                return true;
            case Keys.PageUp:
                _scrollOffset = Math.Clamp(
                    _scrollOffset - Math.Max(ScrollStep, _viewportRect.Height - 60),
                    0,
                    maxScroll
                );
                return true;
            case Keys.PageDown:
                _scrollOffset = Math.Clamp(
                    _scrollOffset + Math.Max(ScrollStep, _viewportRect.Height - 60),
                    0,
                    maxScroll
                );
                return true;
            case Keys.Left:
                if (_seasons.Count > 0 && _selectedSeasonIndex + 1 < _seasons.Count)
                {
                    SelectSeason(_selectedSeasonIndex + 1, playSound: true);
                    return true;
                }
                break;
            case Keys.Right:
                if (_seasons.Count > 0 && _selectedSeasonIndex > 0)
                {
                    SelectSeason(_selectedSeasonIndex - 1, playSound: true);
                    return true;
                }
                break;
        }

        return false;
    }

    private void DrawSeasonBar(SpriteBatch b, Rectangle area)
    {
        Rectangle bar = new(area.X, area.Y, area.Width, SeasonBarHeight);
        UiDrawing.DrawRoundedBox(b, bar, UiDrawing.PanelColor, UiDrawing.ButtonBorderColor, 10);

        int midY = area.Y + (SeasonBarHeight - 36) / 2;
        _prevRect = new Rectangle(area.X + 8, midY, 42, 36);
        _nextRect = new Rectangle(area.Right - 50, midY, 42, 36);
        int reserved = 42 + 42 + 36;
        int seasonWidth = Math.Min(360, Math.Max(220, area.Width - reserved));
        int seasonX = area.X + (area.Width - seasonWidth) / 2;
        _seasonRect = new Rectangle(seasonX, midY, seasonWidth, 36);

        bool hasSeasons = _seasons.Count > 0;
        bool canPrev = hasSeasons && _selectedSeasonIndex + 1 < _seasons.Count;
        bool canNext = hasSeasons && _selectedSeasonIndex > 0;

        UiDrawing.DrawIconButton(
            b,
            _prevRect,
            UiIcon.ChevronLeft,
            "<",
            active: false,
            hovered: _prevRect.Contains(Game1.getMouseX(), Game1.getMouseY()),
            enabled: canPrev
        );
        UiDrawing.DrawIconButton(
            b,
            _nextRect,
            UiIcon.ChevronRight,
            ">",
            active: false,
            hovered: _nextRect.Contains(Game1.getMouseX(), Game1.getMouseY()),
            enabled: canNext
        );

        string seasonText =
            hasSeasons && _selectedSeasonIndex >= 0
                ? SeasonMemoryCopy.FormatSeason(_seasons[_selectedSeasonIndex])
                : UiRuntime.Text("season_memory.empty");
        UiDrawing.DrawButtonSurface(
            b,
            _seasonRect,
            active: _seasonListOpen,
            hovered: _seasonRect.Contains(Game1.getMouseX(), Game1.getMouseY()),
            enabled: hasSeasons
        );
        Color contentColor = hasSeasons ? Game1.textColor : UiDrawing.MutedColor;
        const int seasonIconSize = 18;
        UiIcons.TryDraw(
            b,
            UiIcon.Leaf,
            new Rectangle(
                _seasonRect.X + 12,
                _seasonRect.Y + (_seasonRect.Height - seasonIconSize) / 2,
                seasonIconSize,
                seasonIconSize
            ),
            contentColor
        );
        const int chevronSize = 12;
        UiIcons.TryDraw(
            b,
            _seasonListOpen ? UiIcon.ChevronUp : UiIcon.ChevronDown,
            new Rectangle(
                _seasonRect.Right - 12 - chevronSize,
                _seasonRect.Y + (_seasonRect.Height - chevronSize) / 2,
                chevronSize,
                chevronSize
            ),
            contentColor
        );
        Rectangle textBounds = new(
            _seasonRect.X + 34,
            _seasonRect.Y,
            Math.Max(20, _seasonRect.Width - 34 - 28),
            _seasonRect.Height
        );
        UiDrawing.DrawCenteredText(b, Game1.smallFont, seasonText, textBounds, contentColor);
    }

    private void DrawSeasonList(SpriteBatch b, Rectangle viewport)
    {
        int visibleRows = Math.Min(SeasonListMaxRows, _seasons.Count);
        int width = Math.Max(320, _seasonRect.Width);
        int height = 36 + visibleRows * SeasonListRowHeight + 10;
        int x = Math.Clamp(_seasonRect.X, viewport.X, Math.Max(viewport.X, _seasonRect.Right - width));
        int y = _seasonRect.Bottom + 6;
        _seasonListRect = new Rectangle(x, y, width, height);
        UiDrawing.DrawPanel(b, _seasonListRect);
        int titleY = _seasonListRect.Y + 10;
        const int titleIconSize = 16;
        UiIcons.TryDraw(
            b,
            UiIcon.Leaf,
            new Rectangle(
                _seasonListRect.X + 16,
                titleY + Math.Max(0, (Game1.smallFont.LineSpacing - titleIconSize) / 2),
                titleIconSize,
                titleIconSize
            ),
            UiDrawing.HeadingColor
        );
        UiDrawing.DrawText(
            b,
            Game1.smallFont,
            UiRuntime.Text("season_memory.date.list_title"),
            new Vector2(_seasonListRect.X + 16 + titleIconSize + 8, titleY),
            UiDrawing.HeadingColor
        );

        int maxOffset = Math.Max(0, _seasons.Count - SeasonListMaxRows);
        _seasonListOffset = Math.Clamp(_seasonListOffset, 0, maxOffset);
        int mouseX = Game1.getMouseX();
        int mouseY = Game1.getMouseY();
        for (int row = 0; row < visibleRows; row++)
        {
            int index = _seasonListOffset + row;
            if (index >= _seasons.Count)
            {
                break;
            }

            Rectangle rowRect = new(
                _seasonListRect.X + 8,
                _seasonListRect.Y + 36 + row * SeasonListRowHeight,
                _seasonListRect.Width - 16,
                SeasonListRowHeight - 2
            );
            bool selected = index == _selectedSeasonIndex;
            bool hovered = rowRect.Contains(mouseX, mouseY);
            UiDrawing.DrawButton(
                b,
                rowRect,
                SeasonMemoryCopy.FormatSeason(_seasons[index]),
                selected,
                hovered
            );
        }

        if (_seasons.Count > SeasonListMaxRows)
        {
            UiDrawing.DrawText(
                b,
                Game1.smallFont,
                $"{_seasonListOffset + 1}-{Math.Min(_seasons.Count, _seasonListOffset + SeasonListMaxRows)} / {_seasons.Count}",
                new Vector2(_seasonListRect.Right - 80, _seasonListRect.Bottom - 22),
                UiDrawing.MutedColor
            );
        }
    }

    private void DrawScrollBar(SpriteBatch b, Rectangle viewport, int maxScroll)
    {
        Rectangle track = new(
            viewport.Right - ScrollBarWidth,
            viewport.Y,
            ScrollBarWidth,
            viewport.Height
        );
        _scrollBarTrackRect = track;
        _scrollBarHitRect = new Rectangle(track.X - 8, track.Y, track.Width + 8, track.Height);
        float ratio = (float)viewport.Height / _contentHeight;
        int thumbHeight = Math.Max(28, (int)(viewport.Height * ratio));
        int travel = Math.Max(0, viewport.Height - thumbHeight);
        int thumbY =
            track.Y + (maxScroll > 0 ? (int)((float)_scrollOffset / maxScroll * travel) : 0);
        _scrollBarThumbRect = new Rectangle(track.X + 1, thumbY, track.Width - 2, thumbHeight);
        Color trackColor = _draggingScrollBar
            ? new Color(210, 190, 150) * 0.9f
            : new Color(210, 190, 150) * 0.7f;
        UiDrawing.DrawRoundedFill(b, track, trackColor, ScrollBarWidth / 2);
        Color thumbColor = _draggingScrollBar
            ? UiDrawing.ButtonBorderColor
            : UiDrawing.ButtonBorderColor * 0.85f;
        UiDrawing.DrawRoundedFill(
            b,
            _scrollBarThumbRect,
            thumbColor,
            (track.Width - 2) / 2
        );
    }

    private bool TryBeginScrollBarDrag(int x, int y)
    {
        if (
            _scrollBarTrackRect.Width <= 0
            || _scrollBarThumbRect.Width <= 0
            || !_scrollBarHitRect.Contains(x, y)
            || GetMaxScroll() <= 0
        )
        {
            return false;
        }

        _draggingScrollBar = true;
        if (_scrollBarThumbRect.Contains(x, y))
        {
            _scrollDragOffset = y - _scrollBarThumbRect.Y;
        }
        else
        {
            _scrollDragOffset = _scrollBarThumbRect.Height / 2;
            UpdateScrollFromScrollBarDrag(y);
        }

        return true;
    }

    private void UpdateScrollFromScrollBarDrag(int mouseY)
    {
        int maxScroll = GetMaxScroll();
        int travel = _scrollBarTrackRect.Height - _scrollBarThumbRect.Height;
        if (maxScroll <= 0 || travel <= 0)
        {
            _scrollOffset = 0;
            return;
        }

        int thumbY = Math.Clamp(
            mouseY - _scrollDragOffset,
            _scrollBarTrackRect.Y,
            _scrollBarTrackRect.Bottom - _scrollBarThumbRect.Height
        );
        float ratio = (float)(thumbY - _scrollBarTrackRect.Y) / travel;
        _scrollOffset = Math.Clamp((int)MathF.Round(ratio * maxScroll), 0, maxScroll);
    }

    private int GetMaxScroll()
    {
        return Math.Max(0, _contentHeight - _viewportRect.Height);
    }

    private void DrawLayoutItem(SpriteBatch b, LayoutItem item, int baseX, int drawY)
    {
        switch (item)
        {
            case TextLayoutItem textItem:
                int textHeight = UiDrawing.MeasureLinesHeight(textItem.Font, textItem.Lines);
                int textTop = drawY + Math.Max(0, (textItem.Height - textHeight) / 2);
                if (textItem.Icon != UiIcon.None)
                {
                    int iconY =
                        textTop + Math.Max(0, (textItem.Font.LineSpacing - textItem.IconSize) / 2);
                    UiIcons.TryDraw(
                        b,
                        textItem.Icon,
                        new Rectangle(
                            baseX + textItem.X,
                            iconY,
                            textItem.IconSize,
                            textItem.IconSize
                        ),
                        textItem.Color
                    );
                }
                DrawLines(
                    b,
                    textItem.Font,
                    textItem.Lines,
                    new Vector2(baseX + textItem.TextX, textTop),
                    textItem.Color
                );
                break;
            case NpcChangeLayoutItem npcItem:
                int npcTextHeight = UiDrawing.MeasureLinesHeight(npcItem.Font, npcItem.Lines);
                int npcTextTop = drawY + Math.Max(0, (npcItem.Height - npcTextHeight) / 2);
                UiDrawing.DrawNpcAvatar(
                    b,
                    npcItem.NpcId,
                    npcItem.NpcName,
                    new Rectangle(
                        baseX + npcItem.X,
                        drawY + Math.Max(0, (npcItem.Height - NpcAvatarSize) / 2),
                        NpcAvatarSize,
                        NpcAvatarSize
                    )
                );
                DrawLines(
                    b,
                    npcItem.Font,
                    npcItem.Lines,
                    new Vector2(baseX + npcItem.TextX, npcTextTop),
                    npcItem.Color
                );
                break;
            case PlaceholderLayoutItem placeholderItem:
                Rectangle bounds = new(
                    baseX + placeholderItem.X,
                    drawY,
                    placeholderItem.Width,
                    placeholderItem.Height
                );
                UiDrawing.DrawImageOrIcon(
                    b,
                    placeholderItem.AssetPath,
                    bounds,
                    placeholderItem.FallbackIcon,
                    placeholderItem.IconColor
                );
                break;
        }
    }

    private static void DrawLines(
        SpriteBatch b,
        SpriteFont font,
        IReadOnlyList<string> lines,
        Vector2 start,
        Color color
    )
    {
        float y = start.Y;
        foreach (string line in lines)
        {
            UiDrawing.DrawText(b, font, line, new Vector2(start.X, y), color);
            y += font.LineSpacing + 2;
        }
    }

    private void EnsureLayout(int width)
    {
        if (_layoutWidth == width)
        {
            return;
        }

        _layoutWidth = width;
        _draggingScrollBar = false;
        BuildLayout(width);
    }

    private void BuildLayout(int width)
    {
        _layout.Clear();
        _cards.Clear();
        int y = 0;
        int contentWidth = Math.Max(120, width);
        SpriteFont headingFont = Game1.dialogueFont;
        SpriteFont bodyFont = Game1.smallFont;
        int cardLeftInset = 0;
        int cardRightInset = 0;

        void AddText(
            string text,
            SpriteFont font,
            Color color,
            int indent = 0,
            int bottomGap = 4,
            UiIcon icon = UiIcon.None,
            int iconSize = 0
        )
        {
            int resolvedIconSize = 0;
            int iconArea = 0;
            if (icon != UiIcon.None)
            {
                resolvedIconSize = iconSize > 0 ? iconSize : LabelIconSize;
                iconArea = resolvedIconSize + IconTextGap;
            }
            int actualIndent = cardLeftInset + indent;
            int textX = actualIndent + iconArea;
            int lineWidth = Math.Max(80, contentWidth - cardRightInset - textX);
            List<string> lines = UiDrawing.WrapLines(font, text, lineWidth);
            int textHeight = UiDrawing.MeasureLinesHeight(font, lines);
            int height = Math.Max(textHeight, resolvedIconSize);
            _layout.Add(
                new TextLayoutItem
                {
                    X = actualIndent,
                    Y = y,
                    TextX = textX,
                    Width = lineWidth,
                    Height = height,
                    Icon = icon,
                    IconSize = resolvedIconSize,
                    Lines = lines,
                    Font = font,
                    Color = color,
                }
            );
            y += height + bottomGap;
        }

        void AddIconImage(
            string assetPath,
            UiIcon fallbackIcon,
            Color iconColor,
            int size,
            int bottomGap
        )
        {
            int x = Math.Max(0, (contentWidth - size) / 2);
            _layout.Add(
                new PlaceholderLayoutItem
                {
                    X = x,
                    Y = y,
                    Width = size,
                    Height = size,
                    AssetPath = assetPath,
                    FallbackIcon = fallbackIcon,
                    IconColor = iconColor,
                }
            );
            y += size + bottomGap;
        }

        void AddNpcEntry(SeasonNpcChange change, bool isLoss, int indent)
        {
            int actualIndent = cardLeftInset + indent;
            int textX = actualIndent + NpcAvatarSize + NpcTextGap;
            int lineWidth = Math.Max(80, contentWidth - cardRightInset - textX);
            string text = isLoss
                ? SeasonMemoryCopy.NpcLossEntry(change)
                : SeasonMemoryCopy.NpcGainEntry(change);
            List<string> lines = UiDrawing.WrapLines(bodyFont, text, lineWidth);
            int textHeight = UiDrawing.MeasureLinesHeight(bodyFont, lines);
            int rowHeight = Math.Max(NpcAvatarSize, textHeight);
            _layout.Add(
                new NpcChangeLayoutItem
                {
                    X = actualIndent,
                    Y = y,
                    TextX = textX,
                    Width = lineWidth,
                    Height = rowHeight,
                    NpcId = change.NpcId,
                    NpcName = change.NpcName,
                    Lines = lines,
                    Font = bodyFont,
                    Color = Game1.textColor,
                }
            );
            y += rowHeight + 4;
        }

        void BeginCard()
        {
            cardLeftInset = CardPaddingX;
            cardRightInset = CardPaddingX;
            y += CardPaddingY;
        }

        void EndCard(int topY, Color color)
        {
            y += CardPaddingY;
            _cards.Add(
                new CardRegion
                {
                    X = 0,
                    Y = topY,
                    Width = contentWidth,
                    Height = Math.Max(1, y - topY),
                    Color = color,
                }
            );
            cardLeftInset = 0;
            cardRightInset = 0;
            y += CardGap;
        }

        if (_error != DailyMemoryError.None)
        {
            int topY = y;
            BeginCard();
            AddIconImage(
                EmptyStateAsset,
                UiIcon.TriangleExclamation,
                UiDrawing.AccentColor,
                96,
                12
            );
            AddText(
                DailyMemoryCopy.ErrorMessage(_error),
                bodyFont,
                UiDrawing.HeadingColor,
                0,
                8
            );
            EndCard(topY, UiDrawing.CardOverviewColor);
            _contentHeight = Math.Max(120, y + 2);
            return;
        }

        if (_seasons.Count == 0 || !_report.HasEvents)
        {
            int topY = y;
            BeginCard();
            AddIconImage(EmptyStateAsset, UiIcon.Inbox, UiDrawing.MutedColor, 96, 12);
            AddText(
                UiRuntime.Text("season_memory.empty"),
                bodyFont,
                UiDrawing.HeadingColor,
                0,
                8
            );
            EndCard(topY, UiDrawing.CardOverviewColor);
            _contentHeight = Math.Max(120, y + 2);
            return;
        }

        int overviewTop = y;
        BeginCard();
        AddText(
            UiRuntime.Text("season_memory.section.overview"),
            headingFont,
            UiDrawing.HeadingColor,
            0,
            4,
            UiIcon.ClipboardList,
            SectionIconSize
        );

        AddText(
            UiRuntime.Text("season_memory.overview.summary_label"),
            bodyFont,
            UiDrawing.AccentColor,
            0,
            2,
            UiIcon.FileLines,
            LabelIconSize
        );
        AddText(
            SeasonMemoryCopy.OverviewSummary(_report),
            bodyFont,
            Game1.textColor,
            8,
            8
        );

        AddText(
            UiRuntime.Text("season_memory.overview.growth_label"),
            bodyFont,
            UiDrawing.AccentColor,
            0,
            2,
            UiIcon.ArrowUp,
            LabelIconSize
        );
        foreach (string line in SeasonMemoryCopy.GrowthChangeLines(_report))
        {
            AddText(line, bodyFont, Game1.textColor, 8, 4);
        }
        y += 4;

        AddText(
            UiRuntime.Text("season_memory.overview.impression_label"),
            bodyFont,
            UiDrawing.AccentColor,
            0,
            2,
            UiIcon.Star,
            LabelIconSize
        );
        AddText(
            SeasonMemoryCopy.SeasonImpression(_report),
            bodyFont,
            Game1.textColor,
            8,
            4
        );
        EndCard(overviewTop, UiDrawing.CardOverviewColor);

        AddText(
            UiRuntime.Text("season_memory.section.domains"),
            headingFont,
            UiDrawing.HeadingColor,
            0,
            6,
            UiIcon.BasketShopping,
            SectionIconSize
        );

        SeasonMemoryMetrics metrics = SeasonMemoryMetrics.From(_report.Events);
        SeasonDomainKind[] domains =
        {
            SeasonDomainKind.Farming,
            SeasonDomainKind.Mining,
            SeasonDomainKind.Social,
            SeasonDomainKind.Business,
            SeasonDomainKind.Exploration,
            SeasonDomainKind.Growth,
            SeasonDomainKind.Leisure,
        };
        Color[] domainColors =
        {
            UiDrawing.CardOverviewColor,
            UiDrawing.CardTimelineColor,
            UiDrawing.CardGainsColor,
        };

        (
            List<string> TitleLines,
            List<string> StatLines,
            int TitleHeight,
            int StatsHeight,
            int Height
        ) BuildDomainPlan(SeasonDomainKind domain, int cardWidth)
        {
            int innerWidth = Math.Max(80, cardWidth - DomainCardPaddingX * 2);
            int titleLineWidth = Math.Max(80, innerWidth - DomainTitleIconSize - IconTextGap);
            List<string> titleLines = UiDrawing.WrapLines(
                bodyFont,
                SeasonMemoryCopy.DomainName(domain),
                titleLineWidth
            );
            int titleHeight = Math.Max(
                UiDrawing.MeasureLinesHeight(bodyFont, titleLines),
                DomainTitleIconSize
            );
            string statsText = SeasonMemoryCopy.DomainStatsText(domain, metrics);
            if (string.IsNullOrWhiteSpace(statsText))
            {
                statsText = UiRuntime.Text("season_memory.domain.none");
            }
            List<string> statLines = UiDrawing.WrapLines(bodyFont, statsText, innerWidth);
            int statsHeight = UiDrawing.MeasureLinesHeight(bodyFont, statLines);
            int height =
                DomainCardPaddingY + titleHeight + 4 + statsHeight + DomainCardPaddingY;
            return (titleLines, statLines, titleHeight, statsHeight, height);
        }

        int domainIndex = 0;
        while (domainIndex < domains.Length)
        {
            bool hasPair = domainIndex + 1 < domains.Length;
            int leftWidth = hasPair ? (contentWidth - DomainColumnGap) / 2 : contentWidth;
            int rightWidth = hasPair ? contentWidth - leftWidth - DomainColumnGap : 0;
            SeasonDomainKind leftDomain = domains[domainIndex];
            var leftPlan = BuildDomainPlan(leftDomain, leftWidth);
            var rightPlan = hasPair
                ? BuildDomainPlan(domains[domainIndex + 1], rightWidth)
                : default;
            int rowHeight = hasPair
                ? Math.Max(leftPlan.Height, rightPlan.Height)
                : leftPlan.Height;

            void AddDomainCard(
                SeasonDomainKind domain,
                int cardX,
                int cardWidth,
                List<string> titleLines,
                List<string> statLines,
                int titleHeight,
                int statsHeight,
                int colorIndex
            )
            {
                _cards.Add(
                    new CardRegion
                    {
                        X = cardX,
                        Y = y,
                        Width = cardWidth,
                        Height = rowHeight,
                        Color = domainColors[colorIndex % domainColors.Length],
                    }
                );
                int innerX = cardX + DomainCardPaddingX;
                int titleTextX = innerX + DomainTitleIconSize + IconTextGap;
                _layout.Add(
                    new TextLayoutItem
                    {
                        X = innerX,
                        Y = y + DomainCardPaddingY,
                        TextX = titleTextX,
                        Width = Math.Max(80, cardWidth - DomainCardPaddingX * 2),
                        Height = titleHeight,
                        Icon = GetDomainIcon(domain),
                        IconSize = DomainTitleIconSize,
                        Lines = titleLines,
                        Font = bodyFont,
                        Color = UiDrawing.AccentColor,
                    }
                );
                _layout.Add(
                    new TextLayoutItem
                    {
                        X = innerX,
                        Y = y + DomainCardPaddingY + titleHeight + 4,
                        TextX = innerX,
                        Width = Math.Max(80, cardWidth - DomainCardPaddingX * 2),
                        Height = statsHeight,
                        Lines = statLines,
                        Font = bodyFont,
                        Color = Game1.textColor,
                    }
                );
            }

            AddDomainCard(
                leftDomain,
                0,
                leftWidth,
                leftPlan.TitleLines,
                leftPlan.StatLines,
                leftPlan.TitleHeight,
                leftPlan.StatsHeight,
                domainIndex
            );
            if (hasPair)
            {
                AddDomainCard(
                    domains[domainIndex + 1],
                    leftWidth + DomainColumnGap,
                    rightWidth,
                    rightPlan.TitleLines,
                    rightPlan.StatLines,
                    rightPlan.TitleHeight,
                    rightPlan.StatsHeight,
                    domainIndex + 1
                );
            }

            y += rowHeight + DomainRowGap;
            domainIndex += hasPair ? 2 : 1;
        }
        y += 4;

        int highlightsTop = y;
        BeginCard();
        AddText(
            UiRuntime.Text("season_memory.section.highlights"),
            headingFont,
            UiDrawing.HeadingColor,
            0,
            4,
            UiIcon.Star,
            SectionIconSize
        );
        if (_report.Highlights.Count == 0)
        {
            AddText(
                UiRuntime.Text("season_memory.highlights.empty"),
                bodyFont,
                Game1.textColor,
                8,
                4
            );
        }
        else
        {
            foreach (SeasonHighlight highlight in _report.Highlights)
            {
                string line =
                    SeasonMemoryCopy.DayLabel(highlight.Day, _report.Season)
                    + " · "
                    + SeasonMemoryCopy.HighlightText(highlight);
                AddText(
                    line,
                    bodyFont,
                    Game1.textColor,
                    0,
                    4,
                    GetHighlightIcon(highlight.Kind),
                    LabelIconSize
                );
            }
        }
        EndCard(highlightsTop, UiDrawing.CardTimelineColor);

        int npcTop = y;
        BeginCard();
        AddText(
            UiRuntime.Text("season_memory.section.npc"),
            headingFont,
            UiDrawing.HeadingColor,
            0,
            4,
            UiIcon.Comments,
            SectionIconSize
        );
        AddText(
            SeasonMemoryCopy.NpcInteractedLine(_report.NpcReview.InteractedNpcCount),
            bodyFont,
            Game1.textColor,
            0,
            2,
            UiIcon.Comments,
            LabelIconSize
        );
        AddText(
            SeasonMemoryCopy.NpcGiftsLine(_report.NpcReview.GiftCount),
            bodyFont,
            Game1.textColor,
            0,
            8,
            UiIcon.Gift,
            LabelIconSize
        );

        AddText(
            UiRuntime.Text("season_memory.npc.top_gains"),
            bodyFont,
            UiDrawing.AccentColor,
            0,
            2,
            UiIcon.Heart,
            LabelIconSize
        );
        if (_report.NpcReview.TopGains.Count == 0)
        {
            AddText(
                UiRuntime.Text("season_memory.npc.none"),
                bodyFont,
                Game1.textColor,
                8,
                6
            );
        }
        else
        {
            foreach (SeasonNpcChange change in _report.NpcReview.TopGains)
            {
                AddNpcEntry(change, isLoss: false, indent: 8);
            }
            y += 2;
        }

        AddText(
            UiRuntime.Text("season_memory.npc.top_losses"),
            bodyFont,
            UiDrawing.AccentColor,
            0,
            2,
            UiIcon.HeartCrack,
            LabelIconSize
        );
        if (_report.NpcReview.TopLosses.Count == 0)
        {
            AddText(
                UiRuntime.Text("season_memory.npc.none"),
                bodyFont,
                Game1.textColor,
                8,
                4
            );
        }
        else
        {
            foreach (SeasonNpcChange change in _report.NpcReview.TopLosses)
            {
                AddNpcEntry(change, isLoss: true, indent: 8);
            }
        }
        EndCard(npcTop, UiDrawing.CardGainsColor);

        _contentHeight = Math.Max(120, y + 2);
    }

    private static UiIcon GetDomainIcon(SeasonDomainKind domain)
    {
        return domain switch
        {
            SeasonDomainKind.Farming => UiIcon.Seedling,
            SeasonDomainKind.Mining => UiIcon.Gem,
            SeasonDomainKind.Social => UiIcon.Comments,
            SeasonDomainKind.Business => UiIcon.Coins,
            SeasonDomainKind.Exploration => UiIcon.Compass,
            SeasonDomainKind.Growth => UiIcon.ArrowUp,
            SeasonDomainKind.Leisure => UiIcon.Star,
            _ => UiIcon.BookOpen,
        };
    }

    private static UiIcon GetHighlightIcon(SeasonHighlightKind kind)
    {
        return kind switch
        {
            SeasonHighlightKind.FirstCropHarvest => UiIcon.WheatAwn,
            SeasonHighlightKind.FirstMining => UiIcon.Gem,
            SeasonHighlightKind.FirstFishCaught => UiIcon.Fish,
            SeasonHighlightKind.FirstMuseumDonation => UiIcon.Landmark,
            SeasonHighlightKind.FirstQuestCompleted => UiIcon.ListCheck,
            SeasonHighlightKind.FirstHeartEvent => UiIcon.Heart,
            SeasonHighlightKind.SkillLevelUp => UiIcon.ArrowUp,
            SeasonHighlightKind.Milestone => UiIcon.Flag,
            SeasonHighlightKind.SpecialOrderCompleted => UiIcon.ClipboardCheck,
            SeasonHighlightKind.HeartEvent => UiIcon.Heart,
            _ => UiIcon.Star,
        };
    }

    private void LoadSeasonsAndReport()
    {
        try
        {
            _seasons = SeasonMemoryRepository.LoadSeasons(_saveId);
        }
        catch (DailyMemoryException ex)
        {
            _error = ex.Error;
            UiRuntime.Monitor.Log(
                $"SeasonMemoryPage：读取存档季节日志失败（SaveId={_saveId}）：{ex}",
                LogLevel.Error
            );
            return;
        }

        if (_seasons.Count == 0)
        {
            _selectedSeasonIndex = -1;
            _report = SeasonMemoryReportBuilder.Empty();
            return;
        }

        _selectedSeasonIndex = 0;
        LoadSelectedSeason();
    }

    private void LoadSelectedSeason()
    {
        if (_selectedSeasonIndex < 0 || _selectedSeasonIndex >= _seasons.Count)
        {
            _report = SeasonMemoryReportBuilder.Empty();
            return;
        }

        SeasonKey season = _seasons[_selectedSeasonIndex];
        try
        {
            List<DailyMemoryEvent> events = SeasonMemoryRepository.LoadSeasonEvents(
                _saveId,
                season
            );
            List<SeasonFirstEvent> firstEvents = SeasonMemoryRepository.LoadFirstEvents(
                _saveId
            );
            _report = SeasonMemoryReportBuilder.Build(season, events, firstEvents);
            _error = DailyMemoryError.None;
        }
        catch (DailyMemoryException ex)
        {
            _error = ex.Error;
            _report = SeasonMemoryReportBuilder.Empty();
            UiRuntime.Monitor.Log(
                $"SeasonMemoryPage：读取季节回忆失败（SaveId={_saveId}，Year={season.Year}，Season={season.Season}）：{ex}",
                LogLevel.Error
            );
        }
    }

    private void SelectSeason(int index, bool playSound)
    {
        if (index < 0 || index >= _seasons.Count)
        {
            return;
        }

        _selectedSeasonIndex = index;
        _seasonListOpen = false;
        _draggingScrollBar = false;
        _scrollOffset = 0;
        _layoutWidth = -1;
        LoadSelectedSeason();
        PlaySound(playSound, "drumkit6");
    }

    private static void PlaySound(bool playSound, string cue)
    {
        if (playSound)
        {
            Game1.playSound(cue);
        }
    }

    private abstract class LayoutItem
    {
        public int X { get; init; }

        public int Y { get; init; }

        public int Width { get; init; }

        public int Height { get; init; }
    }

    private sealed class TextLayoutItem : LayoutItem
    {
        public int TextX { get; init; }

        public UiIcon Icon { get; init; }

        public int IconSize { get; init; }

        public List<string> Lines { get; init; } = new();

        public SpriteFont Font { get; init; } = Game1.smallFont;

        public Color Color { get; init; } = Game1.textColor;
    }

    private sealed class NpcChangeLayoutItem : LayoutItem
    {
        public int TextX { get; init; }

        public string? NpcId { get; init; }

        public string? NpcName { get; init; }

        public List<string> Lines { get; init; } = new();

        public SpriteFont Font { get; init; } = Game1.smallFont;

        public Color Color { get; init; } = Game1.textColor;
    }

    private sealed class CardRegion
    {
        public int X { get; init; }

        public int Y { get; init; }

        public int Width { get; init; }

        public int Height { get; init; }

        public Color Color { get; init; }
    }

    private sealed class PlaceholderLayoutItem : LayoutItem
    {
        public string AssetPath { get; init; } = string.Empty;

        public UiIcon FallbackIcon { get; init; }

        public Color IconColor { get; init; } = Game1.textColor;
    }
}
