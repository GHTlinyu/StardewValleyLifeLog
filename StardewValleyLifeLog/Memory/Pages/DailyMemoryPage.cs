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
/// 日志查看界面中的每日记忆页签：负责日期选择、每日概览、生活时间轴、当日收获的绘制与交互。
/// </summary>
internal sealed class DailyMemoryPage
{
    private const int DateBarHeight = 52;
    private const int ScrollBarWidth = 10;
    private const int ScrollStep = 48;
    private const int AvatarSize = 32;
    private const int AvatarGap = 4;
    private const int MaxHighlightAvatars = 4;
    private const int DateListRowHeight = 34;
    private const int DateListMaxRows = 8;
    private const int SectionIconSize = 24;
    private const int LabelIconSize = 16;
    private const int TimelineIconSize = 16;
    private const int IconTextGap = 6;
    private const int CardPaddingX = 18;
    private const int CardPaddingY = 14;
    private const int CardGap = 14;
    private const int CardRadius = 14;
    private const int BadgeHeight = 24;
    private const int RightIconSize = 18;
    private const int RightIconGap = 6;
    private const int RightBadgePaddingX = 8;
    private const int TimelineLineX = 10;
    private const int TimelineContentX = 28;
    private const int TimelineNodeGap = 12;
    private const int ChipPaddingX = 10;
    private const int ChipHeightPadding = 10;
    private const int ChipGapX = 6;
    private const int ChipGapY = 6;
    private const string EmptyStateAsset = "assets/images/ui/empty_state.png";

    private readonly string _saveId;
    private readonly List<LayoutItem> _layout = new();
    private readonly List<CardRegion> _cards = new();

    private List<string> _dates = new();
    private int _selectedDateIndex = -1;
    private DailyMemoryReport _report = DailyMemoryReportBuilder.Empty();
    private DailyMemoryError _error = DailyMemoryError.None;
    private int _contentHeight;
    private int _layoutWidth = -1;
    private int _scrollOffset;
    private bool _dateListOpen;
    private int _dateListOffset;
    private bool _draggingScrollBar;
    private int _scrollDragOffset;
    private Rectangle _scrollBarTrackRect;
    private Rectangle _scrollBarThumbRect;
    private Rectangle _scrollBarHitRect;

    private Rectangle _contentArea;
    private Rectangle _prevRect;
    private Rectangle _dateRect;
    private Rectangle _nextRect;
    private Rectangle _viewportRect;
    private Rectangle _dateListRect;

    public DailyMemoryPage(string saveId)
    {
        _saveId = saveId;
        LoadDatesAndDay();
    }

    /// <summary>绘制日期条与当前页内容。</summary>
    public void Draw(SpriteBatch b, Rectangle area)
    {
        _contentArea = area;
        DrawDateBar(b, area);
        Rectangle viewport = new(
            area.X,
            area.Y + DateBarHeight + 4,
            area.Width,
            Math.Max(0, area.Height - DateBarHeight - 4)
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

        if (_dateListOpen && _dates.Count > 0)
        {
            DrawDateList(b, viewport);
        }
    }

    /// <summary>处理左键点击；返回是否消费本次点击。</summary>
    public bool HandleLeftClick(int x, int y, bool playSound)
    {
        if (_dates.Count > 0)
        {
            if (_prevRect.Contains(x, y) && _selectedDateIndex + 1 < _dates.Count)
            {
                SelectDate(_selectedDateIndex + 1, playSound);
                return true;
            }
            if (_nextRect.Contains(x, y) && _selectedDateIndex > 0)
            {
                SelectDate(_selectedDateIndex - 1, playSound);
                return true;
            }
            if (_dateRect.Contains(x, y))
            {
                _dateListOpen = !_dateListOpen;
                _dateListOffset = 0;
                PlaySound(playSound, "drumkit6");
                return true;
            }
        }

        if (_dateListOpen)
        {
            if (_dateListRect.Contains(x, y))
            {
                int row = (y - (_dateListRect.Y + 36)) / DateListRowHeight;
                int index = _dateListOffset + row;
                if (row >= 0 && index >= 0 && index < _dates.Count)
                {
                    SelectDate(index, playSound);
                }
                return true;
            }

            _dateListOpen = false;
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

    /// <summary>处理鼠标滚轮：日期列表打开时滚动列表，否则滚动内容。</summary>
    public void ReceiveScrollWheelAction(int direction)
    {
        int steps = Math.Sign(direction);
        if (steps == 0)
        {
            return;
        }

        if (_dateListOpen)
        {
            int maxOffset = Math.Max(0, _dates.Count - DateListMaxRows);
            _dateListOffset = Math.Clamp(_dateListOffset - steps, 0, maxOffset);
            return;
        }

        int viewportHeight = _viewportRect.Height;
        int maxScroll = Math.Max(0, _contentHeight - viewportHeight);
        _scrollOffset = Math.Clamp(_scrollOffset - steps * ScrollStep, 0, maxScroll);
    }

    /// <summary>处理键盘按键：方向键 / PageUp / PageDown 滚动内容或切换日期。</summary>
    public bool HandleKeyPress(Keys key)
    {
        if (_dateListOpen)
        {
            int maxOffset = Math.Max(0, _dates.Count - DateListMaxRows);
            if (key == Keys.Up)
            {
                _dateListOffset = Math.Clamp(_dateListOffset - 1, 0, maxOffset);
                return true;
            }
            if (key == Keys.Down)
            {
                _dateListOffset = Math.Clamp(_dateListOffset + 1, 0, maxOffset);
                return true;
            }
            if (key == Keys.Escape)
            {
                _dateListOpen = false;
                return true;
            }
        }

        int maxScroll = Math.Max(0, _contentHeight - _viewportRect.Height);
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
                if (_dates.Count > 0 && _selectedDateIndex + 1 < _dates.Count)
                {
                    SelectDate(_selectedDateIndex + 1, playSound: true);
                    return true;
                }
                break;
            case Keys.Right:
                if (_dates.Count > 0 && _selectedDateIndex > 0)
                {
                    SelectDate(_selectedDateIndex - 1, playSound: true);
                    return true;
                }
                break;
        }

        return false;
    }

    private void DrawDateBar(SpriteBatch b, Rectangle area)
    {
        Rectangle bar = new(area.X, area.Y, area.Width, DateBarHeight);
        UiDrawing.DrawRoundedBox(b, bar, UiDrawing.PanelColor, UiDrawing.ButtonBorderColor, 10);

        int midY = area.Y + (DateBarHeight - 36) / 2;
        _prevRect = new Rectangle(area.X + 8, midY, 42, 36);
        _nextRect = new Rectangle(area.Right - 50, midY, 42, 36);
        int reserved = 42 + 42 + 36;
        int dateWidth = Math.Min(360, Math.Max(220, area.Width - reserved));
        int dateX = area.X + (area.Width - dateWidth) / 2;
        _dateRect = new Rectangle(dateX, midY, dateWidth, 36);

        bool hasDates = _dates.Count > 0;
        bool canPrev = hasDates && _selectedDateIndex + 1 < _dates.Count;
        bool canNext = hasDates && _selectedDateIndex > 0;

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

        string dateText =
            hasDates && _selectedDateIndex >= 0
                ? DailyMemoryCopy.FormatGameDay(_dates[_selectedDateIndex])
                : UiRuntime.Text("daily_memory.empty");
        UiDrawing.DrawButtonSurface(
            b,
            _dateRect,
            active: _dateListOpen,
            hovered: _dateRect.Contains(Game1.getMouseX(), Game1.getMouseY()),
            enabled: hasDates
        );
        Color dateColor = hasDates ? Game1.textColor : UiDrawing.MutedColor;
        const int dateIconSize = 18;
        UiIcons.TryDraw(
            b,
            UiIcon.CalendarDays,
            new Rectangle(
                _dateRect.X + 12,
                _dateRect.Y + (_dateRect.Height - dateIconSize) / 2,
                dateIconSize,
                dateIconSize
            ),
            dateColor
        );
        const int chevronSize = 12;
        UiIcons.TryDraw(
            b,
            _dateListOpen ? UiIcon.ChevronUp : UiIcon.ChevronDown,
            new Rectangle(
                _dateRect.Right - 12 - chevronSize,
                _dateRect.Y + (_dateRect.Height - chevronSize) / 2,
                chevronSize,
                chevronSize
            ),
            dateColor
        );
        Rectangle dateTextBounds = new(
            _dateRect.X + 34,
            _dateRect.Y,
            Math.Max(20, _dateRect.Width - 34 - 28),
            _dateRect.Height
        );
        UiDrawing.DrawCenteredText(b, Game1.smallFont, dateText, dateTextBounds, dateColor);
    }

    private void DrawDateList(SpriteBatch b, Rectangle viewport)
    {
        int visibleRows = Math.Min(DateListMaxRows, _dates.Count);
        int width = Math.Max(320, _dateRect.Width);
        int height = 36 + visibleRows * DateListRowHeight + 10;
        int x = Math.Clamp(_dateRect.X, viewport.X, Math.Max(viewport.X, _dateRect.Right - width));
        int y = _dateRect.Bottom + 6;
        _dateListRect = new Rectangle(x, y, width, height);
        UiDrawing.DrawPanel(b, _dateListRect);
        int titleY = _dateListRect.Y + 10;
        const int titleIconSize = 16;
        UiIcons.TryDraw(
            b,
            UiIcon.CalendarDays,
            new Rectangle(
                _dateListRect.X + 16,
                titleY + Math.Max(0, (Game1.smallFont.LineSpacing - titleIconSize) / 2),
                titleIconSize,
                titleIconSize
            ),
            UiDrawing.HeadingColor
        );
        UiDrawing.DrawText(
            b,
            Game1.smallFont,
            UiRuntime.Text("daily_memory.date.list_title"),
            new Vector2(_dateListRect.X + 16 + titleIconSize + 8, titleY),
            UiDrawing.HeadingColor
        );

        int maxOffset = Math.Max(0, _dates.Count - DateListMaxRows);
        _dateListOffset = Math.Clamp(_dateListOffset, 0, maxOffset);
        int mouseX = Game1.getMouseX();
        int mouseY = Game1.getMouseY();
        for (int row = 0; row < visibleRows; row++)
        {
            int index = _dateListOffset + row;
            if (index >= _dates.Count)
            {
                break;
            }

            Rectangle rowRect = new(
                _dateListRect.X + 8,
                _dateListRect.Y + 36 + row * DateListRowHeight,
                _dateListRect.Width - 16,
                DateListRowHeight - 2
            );
            bool selected = index == _selectedDateIndex;
            bool hovered = rowRect.Contains(mouseX, mouseY);
            UiDrawing.DrawButton(
                b,
                rowRect,
                DailyMemoryCopy.FormatGameDay(_dates[index]),
                selected,
                hovered
            );
        }

        if (_dates.Count > DateListMaxRows)
        {
            UiDrawing.DrawText(
                b,
                Game1.smallFont,
                $"{_dateListOffset + 1}-{Math.Min(_dates.Count, _dateListOffset + DateListMaxRows)} / {_dates.Count}",
                new Vector2(_dateListRect.Right - 80, _dateListRect.Bottom - 22),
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
                DrawTextRightAccessory(b, textItem, baseX, drawY);
                break;
            case AvatarTextLayoutItem avatarItem:
                int visibleAvatars = Math.Min(MaxHighlightAvatars, avatarItem.Avatars.Count);
                int avatarArea = visibleAvatars * (AvatarSize + AvatarGap);
                for (int i = 0; i < visibleAvatars; i++)
                {
                    (string? npcId, string? npcName) = avatarItem.Avatars[i];
                    UiDrawing.DrawNpcAvatar(
                        b,
                        npcId,
                        npcName,
                        new Rectangle(
                            baseX + avatarItem.X + i * (AvatarSize + AvatarGap),
                            drawY + Math.Max(0, (avatarItem.Height - AvatarSize) / 2),
                            AvatarSize,
                            AvatarSize
                        )
                    );
                }
                DrawLines(
                    b,
                    avatarItem.Font,
                    avatarItem.Lines,
                    new Vector2(baseX + avatarItem.X + avatarArea, drawY),
                    avatarItem.Color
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
            case TimelineNodeLayoutItem timelineItem:
                DrawTimelineNode(b, timelineItem, baseX, drawY);
                break;
            case ChipLayoutItem chipItem:
                foreach (ChipEntry chip in chipItem.Chips)
                {
                    Rectangle chipBounds = new(
                        baseX + chipItem.X + chip.X,
                        drawY + chip.Y,
                        chip.Width,
                        chip.Height
                    );
                    UiDrawing.DrawRoundedFill(b, chipBounds, UiDrawing.ChipColor, 10);
                    UiDrawing.DrawCenteredText(
                        b,
                        chipItem.Font,
                        chip.Text,
                        chipBounds,
                        chipItem.TextColor
                    );
                }
                break;
        }
    }

    private static void DrawTextRightAccessory(
        SpriteBatch b,
        TextLayoutItem item,
        int baseX,
        int drawY
    )
    {
        string? rightText = item.RightText;
        if (string.IsNullOrEmpty(rightText) || item.RightWidth <= 0)
        {
            return;
        }

        int accessoryHeight = item.RightIsBadge
            ? BadgeHeight
            : Math.Max(RightIconSize, Game1.smallFont.LineSpacing);
        int accessoryY = drawY + Math.Max(0, (item.Height - accessoryHeight) / 2);
        int rightX = baseX + item.RightX;
        if (item.RightIsBadge)
        {
            UiDrawing.DrawRoundedFill(
                b,
                new Rectangle(rightX, accessoryY, item.RightWidth, accessoryHeight),
                UiDrawing.BadgeColor,
                accessoryHeight / 2
            );
        }

        int contentLeft = rightX + (item.RightIsBadge ? RightBadgePaddingX : 0);
        int contentRight =
            rightX + item.RightWidth - (item.RightIsBadge ? RightBadgePaddingX : 0);
        int iconSize = item.RightIcon != UiIcon.None ? RightIconSize : 0;
        if (iconSize > 0)
        {
            UiIcons.TryDraw(
                b,
                item.RightIcon,
                new Rectangle(
                    contentLeft,
                    accessoryY + Math.Max(0, (accessoryHeight - iconSize) / 2),
                    iconSize,
                    iconSize
                ),
                item.RightColor
            );
            contentLeft += iconSize + RightIconGap;
        }

        if (contentRight > contentLeft)
        {
            UiDrawing.DrawCenteredText(
                b,
                Game1.smallFont,
                rightText,
                new Rectangle(
                    contentLeft,
                    accessoryY,
                    contentRight - contentLeft,
                    accessoryHeight
                ),
                item.RightColor
            );
        }
    }

    private static void DrawTimelineNode(
        SpriteBatch b,
        TimelineNodeLayoutItem item,
        int baseX,
        int drawY
    )
    {
        int lineCenterX = baseX + item.X + TimelineLineX;
        int markerCenterY = drawY + item.Font.LineSpacing / 2;
        int lineTop = item.IsFirst ? markerCenterY : drawY;
        int lineBottom = item.IsLast ? markerCenterY : drawY + item.Height;
        if (lineBottom > lineTop)
        {
            b.Draw(
                Game1.staminaRect,
                new Rectangle(lineCenterX - 1, lineTop, 2, lineBottom - lineTop),
                UiDrawing.TimelineLineColor
            );
        }

        UiDrawing.DrawRoundedFill(
            b,
            new Rectangle(lineCenterX - 6, markerCenterY - 6, 12, 12),
            UiDrawing.AccentColor,
            6
        );
        UiDrawing.DrawRoundedFill(
            b,
            new Rectangle(lineCenterX - 4, markerCenterY - 4, 8, 8),
            UiDrawing.CardTimelineColor,
            4
        );

        int contentX = baseX + item.X + TimelineContentX;
        int iconY = drawY + Math.Max(0, (item.Font.LineSpacing - item.IconSize) / 2);
        UiIcons.TryDraw(
            b,
            item.Icon,
            new Rectangle(contentX, iconY, item.IconSize, item.IconSize),
            item.HeaderColor
        );
        int textX = contentX + item.IconSize + IconTextGap;
        DrawLines(b, item.Font, item.HeaderLines, new Vector2(textX, drawY), item.HeaderColor);
        if (item.DescriptionLines.Count > 0)
        {
            int descriptionY =
                drawY + UiDrawing.MeasureLinesHeight(item.Font, item.HeaderLines) + 4;
            DrawLines(
                b,
                item.Font,
                item.DescriptionLines,
                new Vector2(textX, descriptionY),
                item.DescriptionColor
            );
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
            int iconSize = 0,
            string? rightText = null,
            UiIcon rightIcon = UiIcon.None,
            bool rightBadge = false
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
            int rightWidth = 0;
            if (!string.IsNullOrEmpty(rightText))
            {
                int rightTextWidth = (int)
                    MathF.Ceiling(Game1.smallFont.MeasureString(rightText).X);
                if (rightBadge)
                {
                    rightTextWidth += RightBadgePaddingX * 2;
                }
                rightWidth = rightTextWidth;
                if (rightIcon != UiIcon.None)
                {
                    rightWidth += RightIconSize + RightIconGap;
                }
            }
            int rightReserve = rightWidth > 0 ? rightWidth + 12 : 0;
            int lineWidth = Math.Max(80, contentWidth - cardRightInset - textX - rightReserve);
            List<string> lines = UiDrawing.WrapLines(font, text, lineWidth);
            int textHeight = UiDrawing.MeasureLinesHeight(font, lines);
            int rightHeight = 0;
            if (rightWidth > 0)
            {
                rightHeight = rightBadge
                    ? BadgeHeight
                    : Math.Max(RightIconSize, Game1.smallFont.LineSpacing);
            }
            int height = Math.Max(Math.Max(textHeight, resolvedIconSize), rightHeight);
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
                    RightX = rightWidth > 0 ? contentWidth - cardRightInset - rightWidth : 0,
                    RightWidth = rightWidth,
                    RightText = rightText,
                    RightIcon = rightIcon,
                    RightIsBadge = rightBadge,
                    RightColor = UiDrawing.HeadingColor,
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

        void AddChips(IReadOnlyList<DailyGainItem> items, int indent, int bottomGap)
        {
            int actualIndent = cardLeftInset + indent;
            int availableWidth = Math.Max(80, contentWidth - cardRightInset - actualIndent);
            int chipHeight = bodyFont.LineSpacing + ChipHeightPadding;
            List<ChipEntry> chips = new();
            int cursorX = 0;
            int cursorY = 0;
            foreach (DailyGainItem item in items)
            {
                string text = DailyMemoryCopy.DirectItemText(item);
                int textWidth = (int)MathF.Ceiling(bodyFont.MeasureString(text).X);
                int chipWidth = Math.Min(availableWidth, textWidth + ChipPaddingX * 2);
                if (cursorX > 0 && cursorX + chipWidth > availableWidth)
                {
                    cursorX = 0;
                    cursorY += chipHeight + ChipGapY;
                }
                chips.Add(
                    new ChipEntry
                    {
                        Text = text,
                        X = cursorX,
                        Y = cursorY,
                        Width = chipWidth,
                        Height = chipHeight,
                    }
                );
                cursorX += chipWidth + ChipGapX;
            }
            int flowHeight = chips.Count > 0 ? cursorY + chipHeight : 0;
            _layout.Add(
                new ChipLayoutItem
                {
                    X = actualIndent,
                    Y = y,
                    Width = availableWidth,
                    Height = flowHeight,
                    Chips = chips,
                    Font = bodyFont,
                    TextColor = Game1.textColor,
                }
            );
            y += flowHeight + bottomGap;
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
            AddText(DailyMemoryCopy.ErrorMessage(_error), bodyFont, UiDrawing.HeadingColor, 0, 8);
            EndCard(topY, UiDrawing.CardOverviewColor);
            _contentHeight = Math.Max(120, y + 2);
            return;
        }

        if (_dates.Count == 0 || !_report.HasEvents)
        {
            int topY = y;
            BeginCard();
            AddIconImage(EmptyStateAsset, UiIcon.Inbox, UiDrawing.MutedColor, 96, 12);
            AddText(
                UiRuntime.Text("daily_memory.empty"),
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
            UiRuntime.Text("daily_memory.section.overview"),
            headingFont,
            UiDrawing.HeadingColor,
            0,
            4,
            UiIcon.ClipboardList,
            SectionIconSize,
            rightText: DailyMemoryCopy.WeatherHeader(_report.Weather),
            rightIcon: UiIcons.GetWeatherIcon(_report.Weather)
        );

        AddText(
            UiRuntime.Text("daily_memory.overview.activity_summary_label"),
            bodyFont,
            UiDrawing.AccentColor,
            0,
            2,
            UiIcon.FileLines,
            LabelIconSize
        );
        AddText(DailyMemoryCopy.ActivitySummary(_report), bodyFont, Game1.textColor, 8, 8);

        AddText(
            UiRuntime.Text("daily_memory.overview.activity_details_label"),
            bodyFont,
            UiDrawing.AccentColor,
            0,
            2,
            UiIcon.ListUl,
            LabelIconSize
        );
        foreach (string detailLine in DailyMemoryCopy.ActivityDetailLines(_report))
        {
            AddText(detailLine, bodyFont, Game1.textColor, 8, 2);
        }
        y += 6;

        AddText(
            UiRuntime.Text("daily_memory.overview.highlights_label"),
            bodyFont,
            UiDrawing.AccentColor,
            0,
            2,
            UiIcon.Star,
            LabelIconSize
        );
        if (_report.Highlights.Count == 0)
        {
            AddText(
                UiRuntime.Text("daily_memory.fallback.no_highlights"),
                bodyFont,
                Game1.textColor,
                8,
                4
            );
        }
        else
        {
            foreach (DailyHighlight highlight in _report.Highlights)
            {
                string text = "- " + DailyMemoryCopy.HighlightText(highlight);
                List<(string? NpcId, string? NpcName)> avatars = GetHighlightAvatars(highlight);
                if (avatars.Count == 0)
                {
                    AddText(text, bodyFont, Game1.textColor, 8, 4);
                    continue;
                }

                int visibleAvatars = Math.Min(MaxHighlightAvatars, avatars.Count);
                int avatarArea = visibleAvatars * (AvatarSize + AvatarGap);
                int highlightX = cardLeftInset + 8;
                int highlightWidth = Math.Max(80, contentWidth - cardRightInset - highlightX);
                int textWidth = Math.Max(80, highlightWidth - avatarArea);
                List<string> lines = UiDrawing.WrapLines(bodyFont, text, textWidth);
                int textHeight = UiDrawing.MeasureLinesHeight(bodyFont, lines);
                int rowHeight = Math.Max(AvatarSize, textHeight);
                _layout.Add(
                    new AvatarTextLayoutItem
                    {
                        X = highlightX,
                        Y = y,
                        Width = highlightWidth,
                        Height = rowHeight,
                        Avatars = avatars.GetRange(0, visibleAvatars),
                        Lines = lines,
                        Font = bodyFont,
                        Color = Game1.textColor,
                    }
                );
                y += rowHeight + 6;
            }
        }
        EndCard(overviewTop, UiDrawing.CardOverviewColor);

        int timelineTop = y;
        BeginCard();
        AddText(
            UiRuntime.Text("daily_memory.section.timeline"),
            headingFont,
            UiDrawing.HeadingColor,
            0,
            4,
            UiIcon.ClockRotateLeft,
            SectionIconSize
        );
        if (_report.Timeline.Count == 0)
        {
            AddText(
                UiRuntime.Text("daily_memory.timeline.empty"),
                bodyFont,
                Game1.textColor,
                8,
                4
            );
        }
        else
        {
            int timelineTextOffset = TimelineContentX + TimelineIconSize + IconTextGap;
            int timelineTextWidth = Math.Max(
                80,
                contentWidth - cardLeftInset - cardRightInset - timelineTextOffset
            );
            for (int i = 0; i < _report.Timeline.Count; i++)
            {
                DailyTimelineNode node = _report.Timeline[i];
                string header = UiRuntime.Text(
                    "tl.node.header",
                    new
                    {
                        time = DailyMemoryCopy.TimelineNodeTimeText(node),
                        group = DailyMemoryCopy.TimelineGroupName(node.Group),
                    }
                );
                List<string> headerLines = UiDrawing.WrapLines(
                    bodyFont,
                    header,
                    timelineTextWidth
                );
                string description = DailyMemoryCopy.TimelineNodeDescription(node);
                List<string> descriptionLines = string.IsNullOrWhiteSpace(description)
                    ? new List<string>()
                    : UiDrawing.WrapLines(bodyFont, description, timelineTextWidth);
                int headerHeight = UiDrawing.MeasureLinesHeight(bodyFont, headerLines);
                int descriptionHeight =
                    descriptionLines.Count > 0
                        ? 4 + UiDrawing.MeasureLinesHeight(bodyFont, descriptionLines)
                        : 0;
                int nodeHeight =
                    headerHeight
                    + descriptionHeight
                    + (i == _report.Timeline.Count - 1 ? 0 : TimelineNodeGap);
                _layout.Add(
                    new TimelineNodeLayoutItem
                    {
                        X = cardLeftInset,
                        Y = y,
                        Width = contentWidth - cardLeftInset - cardRightInset,
                        Height = nodeHeight,
                        HeaderLines = headerLines,
                        DescriptionLines = descriptionLines,
                        Icon = UiIcons.GetTimelineGroupIcon(node.Group),
                        IconSize = TimelineIconSize,
                        IsFirst = i == 0,
                        IsLast = i == _report.Timeline.Count - 1,
                        Font = bodyFont,
                        HeaderColor = UiDrawing.AccentColor,
                        DescriptionColor = Game1.textColor,
                    }
                );
                y += nodeHeight;
            }
        }
        EndCard(timelineTop, UiDrawing.CardTimelineColor);

        int gainsTop = y;
        BeginCard();
        AddText(
            UiRuntime.Text("daily_memory.section.gains"),
            headingFont,
            UiDrawing.HeadingColor,
            0,
            4,
            UiIcon.BasketShopping,
            SectionIconSize
        );

        int totalItems = 0;
        foreach (DailyGainItem item in _report.Gains.DirectItems)
        {
            totalItems += item.Quantity;
        }
        AddText(
            UiRuntime.Text("daily_memory.gains.items"),
            bodyFont,
            UiDrawing.AccentColor,
            0,
            2,
            UiIcon.BoxOpen,
            LabelIconSize,
            rightText: UiRuntime.Text(
                "daily_memory.gains.items_total",
                new { count = totalItems }
            ),
            rightBadge: true
        );
        if (_report.Gains.DirectItems.Count == 0)
        {
            AddText(UiRuntime.Text("daily_memory.gains.none"), bodyFont, Game1.textColor, 8, 6);
        }
        else
        {
            AddChips(_report.Gains.DirectItems, 0, 8);
        }

        AddText(
            UiRuntime.Text("daily_memory.gains.sold_gold"),
            bodyFont,
            UiDrawing.AccentColor,
            0,
            2,
            UiIcon.Coins,
            LabelIconSize
        );
        AddText(DailyMemoryCopy.SoldSummary(_report.Gains), bodyFont, Game1.textColor, 8, 6);

        AddText(
            UiRuntime.Text("daily_memory.gains.other_gold"),
            bodyFont,
            UiDrawing.AccentColor,
            0,
            2,
            UiIcon.SackDollar,
            LabelIconSize
        );
        AddText(DailyMemoryCopy.OtherGoldText(_report.Gains), bodyFont, Game1.textColor, 8, 6);

        AddText(
            UiRuntime.Text("daily_memory.gains.spending"),
            bodyFont,
            UiDrawing.AccentColor,
            0,
            2,
            UiIcon.CartShopping,
            LabelIconSize
        );
        AddText(DailyMemoryCopy.SpendingSummary(_report.Gains), bodyFont, Game1.textColor, 8, 4);

        EndCard(gainsTop, UiDrawing.CardGainsColor);
        _contentHeight = Math.Max(120, y + 2);
    }

    private static List<(string? NpcId, string? NpcName)> GetHighlightAvatars(
        DailyHighlight highlight
    )
    {
        List<(string? NpcId, string? NpcName)> avatars = new();
        if (highlight.Kind == DailyHighlightKind.HeartEvent)
        {
            foreach (DailyMemoryHeartNpc npc in highlight.HeartNpcs)
            {
                avatars.Add((npc.NpcId, npc.NpcName));
            }
        }
        else if (highlight.Kind == DailyHighlightKind.FriendshipLevelUp)
        {
            avatars.Add((highlight.NpcId, highlight.NpcName));
        }

        return avatars;
    }

    private void LoadDatesAndDay()
    {
        try
        {
            _dates = DailyMemoryRepository.LoadDates(_saveId);
        }
        catch (DailyMemoryException ex)
        {
            _error = ex.Error;
            UiRuntime.Monitor.Log(
                $"DailyMemoryPage：读取存档日志日期失败（SaveId={_saveId}）：{ex}",
                LogLevel.Error
            );
            return;
        }

        if (_dates.Count == 0)
        {
            _selectedDateIndex = -1;
            _report = DailyMemoryReportBuilder.Empty();
            return;
        }

        _selectedDateIndex = 0;
        LoadSelectedDay();
    }

    private void LoadSelectedDay()
    {
        if (_selectedDateIndex < 0 || _selectedDateIndex >= _dates.Count)
        {
            _report = DailyMemoryReportBuilder.Empty();
            return;
        }

        try
        {
            List<DailyMemoryEvent> events = DailyMemoryRepository.LoadDay(
                _saveId,
                _dates[_selectedDateIndex]
            );
            _report = DailyMemoryReportBuilder.Build(events);
            _error = DailyMemoryError.None;
        }
        catch (DailyMemoryException ex)
        {
            _error = ex.Error;
            _report = DailyMemoryReportBuilder.Empty();
            UiRuntime.Monitor.Log(
                $"DailyMemoryPage：读取每日记忆失败（SaveId={_saveId}，GameDay={_dates[_selectedDateIndex]}）：{ex}",
                LogLevel.Error
            );
        }
    }

    private void SelectDate(int index, bool playSound)
    {
        if (index < 0 || index >= _dates.Count)
        {
            return;
        }

        _selectedDateIndex = index;
        _dateListOpen = false;
        _draggingScrollBar = false;
        _scrollOffset = 0;
        _layoutWidth = -1;
        LoadSelectedDay();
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

        public int RightX { get; init; }

        public int RightWidth { get; init; }

        public string? RightText { get; init; }

        public UiIcon RightIcon { get; init; }

        public bool RightIsBadge { get; init; }

        public Color RightColor { get; init; } = UiDrawing.HeadingColor;
    }

    private sealed class CardRegion
    {
        public int X { get; init; }

        public int Y { get; init; }

        public int Width { get; init; }

        public int Height { get; init; }

        public Color Color { get; init; }
    }

    private sealed class TimelineNodeLayoutItem : LayoutItem
    {
        public List<string> HeaderLines { get; init; } = new();

        public List<string> DescriptionLines { get; init; } = new();

        public UiIcon Icon { get; init; }

        public int IconSize { get; init; }

        public bool IsFirst { get; init; }

        public bool IsLast { get; init; }

        public SpriteFont Font { get; init; } = Game1.smallFont;

        public Color HeaderColor { get; init; } = Game1.textColor;

        public Color DescriptionColor { get; init; } = Game1.textColor;
    }

    private sealed class ChipLayoutItem : LayoutItem
    {
        public List<ChipEntry> Chips { get; init; } = new();

        public SpriteFont Font { get; init; } = Game1.smallFont;

        public Color TextColor { get; init; } = Game1.textColor;
    }

    private sealed class ChipEntry
    {
        public string Text { get; init; } = string.Empty;

        public int X { get; init; }

        public int Y { get; init; }

        public int Width { get; init; }

        public int Height { get; init; }
    }

    private sealed class AvatarTextLayoutItem : LayoutItem
    {
        public List<(string? NpcId, string? NpcName)> Avatars { get; init; } = new();

        public List<string> Lines { get; init; } = new();

        public SpriteFont Font { get; init; } = Game1.smallFont;

        public Color Color { get; init; } = Game1.textColor;
    }

    private sealed class PlaceholderLayoutItem : LayoutItem
    {
        public string AssetPath { get; init; } = string.Empty;

        public UiIcon FallbackIcon { get; init; }

        public Color IconColor { get; init; } = Game1.textColor;
    }
}
