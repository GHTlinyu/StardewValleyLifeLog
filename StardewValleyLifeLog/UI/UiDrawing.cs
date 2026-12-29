using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;

namespace StardewValleyLifeLog.UI;

/// <summary>
/// 界面绘制辅助方法：圆角按钮、面板、占位素材、图片适配与文本换行绘制。
/// </summary>
internal static class UiDrawing
{
    public static readonly Color PanelColor = new(248, 236, 210);
    public static readonly Color HeadingColor = new(102, 58, 24);
    public static readonly Color MutedColor = new(118, 96, 72);
    public static readonly Color AccentColor = new(150, 82, 28);
    public static readonly Color ButtonColor = new(245, 222, 179);
    public static readonly Color ButtonActiveColor = new(255, 238, 190);
    public static readonly Color ButtonDisabledColor = new(210, 196, 168);
    public static readonly Color ButtonBorderColor = new(120, 72, 32);
    public static readonly Color PlaceholderFill = new(224, 208, 174, 220);
    public static readonly Color PlaceholderBorder = new(150, 110, 70, 255);
    public static readonly Color CardOverviewColor = new(255, 246, 226);
    public static readonly Color CardTimelineColor = new(240, 245, 227);
    public static readonly Color CardGainsColor = new(253, 237, 221);
    public static readonly Color BadgeColor = new(239, 219, 186);
    public static readonly Color ChipColor = new(255, 250, 241);
    public static readonly Color TimelineLineColor = new(205, 178, 142);

    /// <summary>绘制带边框的圆角按钮。</summary>
    public static void DrawButton(
        SpriteBatch b,
        Rectangle bounds,
        string text,
        bool active,
        bool hovered,
        bool enabled = true
    )
    {
        DrawButtonSurface(b, bounds, active, hovered, enabled);
        Color textColor = enabled ? Game1.textColor : MutedColor;
        DrawCenteredText(b, Game1.smallFont, text, bounds, textColor);
    }

    /// <summary>绘制圆角按钮背景与边框，不绘制文字或图标。</summary>
    public static void DrawButtonSurface(
        SpriteBatch b,
        Rectangle bounds,
        bool active,
        bool hovered,
        bool enabled = true
    )
    {
        Color fill =
            !enabled
                ? ButtonDisabledColor
                : active
                    ? ButtonActiveColor
                    : hovered
                        ? Color.Wheat
                        : ButtonColor;
        DrawRoundedBox(b, bounds, fill, ButtonBorderColor, 8);
    }

    /// <summary>绘制图标按钮；图标字体不可用时显示兜底文字。</summary>
    public static void DrawIconButton(
        SpriteBatch b,
        Rectangle bounds,
        UiIcon icon,
        string fallbackText,
        bool active,
        bool hovered,
        bool enabled = true
    )
    {
        DrawButtonSurface(b, bounds, active, hovered, enabled);
        Color contentColor = enabled ? Game1.textColor : MutedColor;
        int inset = Math.Max(6, Math.Min(bounds.Width, bounds.Height) / 4);
        Rectangle iconBounds = new(
            bounds.X + inset,
            bounds.Y + inset,
            Math.Max(1, bounds.Width - inset * 2),
            Math.Max(1, bounds.Height - inset * 2)
        );
        if (!UiIcons.TryDraw(b, icon, iconBounds, contentColor))
        {
            DrawCenteredText(b, Game1.smallFont, fallbackText, bounds, contentColor);
        }
    }

    /// <summary>绘制圆角实心矩形与边框。</summary>
    public static void DrawRoundedBox(
        SpriteBatch b,
        Rectangle bounds,
        Color fill,
        Color border,
        int radius = 8,
        int borderThickness = 2
    )
    {
        if (bounds.Width <= 0 || bounds.Height <= 0)
        {
            return;
        }

        int clampedRadius = Math.Clamp(radius, 0, Math.Min(bounds.Width, bounds.Height) / 2);
        DrawRoundedFill(b, bounds, border, clampedRadius);
        int innerWidth = bounds.Width - borderThickness * 2;
        int innerHeight = bounds.Height - borderThickness * 2;
        if (innerWidth <= 0 || innerHeight <= 0)
        {
            return;
        }

        int innerRadius = Math.Max(0, clampedRadius - borderThickness);
        DrawRoundedFill(
            b,
            new Rectangle(
                bounds.X + borderThickness,
                bounds.Y + borderThickness,
                innerWidth,
                innerHeight
            ),
            fill,
            innerRadius
        );
    }

    /// <summary>绘制无边框圆角实心矩形。</summary>
    public static void DrawRoundedFill(SpriteBatch b, Rectangle bounds, Color color, int radius)
    {
        DrawRoundedFillClipped(b, bounds, color, radius, bounds.Y, bounds.Bottom);
    }

    /// <summary>绘制按纵向区间裁剪的无边框圆角实心矩形。</summary>
    public static void DrawRoundedFillClipped(
        SpriteBatch b,
        Rectangle bounds,
        Color color,
        int radius,
        int clipTop,
        int clipBottom
    )
    {
        int visibleTop = Math.Max(bounds.Y, clipTop);
        int visibleBottom = Math.Min(bounds.Bottom, clipBottom);
        if (bounds.Width <= 0 || visibleBottom <= visibleTop)
        {
            return;
        }

        int clampedRadius = Math.Clamp(radius, 0, Math.Min(bounds.Width, bounds.Height) / 2);
        if (clampedRadius <= 0)
        {
            b.Draw(
                Game1.staminaRect,
                new Rectangle(bounds.X, visibleTop, bounds.Width, visibleBottom - visibleTop),
                color
            );
            return;
        }

        for (int row = 0; row < clampedRadius; row++)
        {
            float dy = clampedRadius - row - 0.5f;
            float halfChord = MathF.Sqrt(Math.Max(0, clampedRadius * clampedRadius - dy * dy));
            int inset = (int)MathF.Ceiling(clampedRadius - halfChord);
            int width = bounds.Width - inset * 2;
            if (width <= 0)
            {
                continue;
            }

            int topRowY = bounds.Y + row;
            if (topRowY >= visibleTop && topRowY < visibleBottom)
            {
                b.Draw(
                    Game1.staminaRect,
                    new Rectangle(bounds.X + inset, topRowY, width, 1),
                    color
                );
            }

            int bottomRowY = bounds.Bottom - 1 - row;
            if (bottomRowY >= visibleTop && bottomRowY < visibleBottom)
            {
                b.Draw(
                    Game1.staminaRect,
                    new Rectangle(bounds.X + inset, bottomRowY, width, 1),
                    color
                );
            }
        }

        int centerTop = Math.Max(bounds.Y + clampedRadius, visibleTop);
        int centerBottom = Math.Min(bounds.Bottom - clampedRadius, visibleBottom);
        if (centerBottom > centerTop)
        {
            b.Draw(
                Game1.staminaRect,
                new Rectangle(bounds.X, centerTop, bounds.Width, centerBottom - centerTop),
                color
            );
        }
    }

    /// <summary>绘制主菜单面板背景。</summary>
    public static void DrawPanel(SpriteBatch b, Rectangle bounds)
    {
        DrawRoundedBox(b, bounds, PanelColor, ButtonBorderColor, 14);
    }

    /// <summary>绘制图片素材；素材不存在时绘制圆角底框与兜底图标。</summary>
    public static void DrawImageOrIcon(
        SpriteBatch b,
        string relativePath,
        Rectangle bounds,
        UiIcon fallbackIcon,
        Color iconColor,
        int radius = 12
    )
    {
        Texture2D? texture = UiAssets.TryGetTexture(relativePath);
        if (texture is not null)
        {
            DrawTextureFitted(b, texture, bounds);
            return;
        }

        DrawRoundedBox(b, bounds, PlaceholderFill, PlaceholderBorder, radius);
        Rectangle iconBounds = new(
            bounds.X + bounds.Width / 4,
            bounds.Y + bounds.Height / 4,
            Math.Max(1, bounds.Width / 2),
            Math.Max(1, bounds.Height / 2)
        );
        UiIcons.TryDraw(b, fallbackIcon, iconBounds, iconColor, drawShadow: false);
    }

    /// <summary>绘制 NPC 头像；没有对应素材时绘制占位头像。</summary>
    public static void DrawNpcAvatar(
        SpriteBatch b,
        string? npcId,
        string? npcName,
        Rectangle bounds
    )
    {
        Texture2D? texture = UiAssets.GetNpcAvatar(npcId, npcName);
        if (texture is not null)
        {
            DrawTextureFitted(b, texture, bounds);
            return;
        }

        DrawRoundedBox(b, bounds, PlaceholderFill, PlaceholderBorder, 6);
        string initial = !string.IsNullOrWhiteSpace(npcName)
            ? npcName.Trim()[..1]
            : "?";
        DrawCenteredText(b, Game1.smallFont, initial, bounds, MutedColor);
    }

    /// <summary>按比例把纹理绘制到目标矩形内。</summary>
    public static void DrawTextureFitted(SpriteBatch b, Texture2D texture, Rectangle bounds)
    {
        if (texture.Width <= 0 || texture.Height <= 0 || bounds.Width <= 0 || bounds.Height <= 0)
        {
            return;
        }

        float scale = Math.Min(
            (float)bounds.Width / texture.Width,
            (float)bounds.Height / texture.Height
        );
        int drawWidth = Math.Max(1, (int)(texture.Width * scale));
        int drawHeight = Math.Max(1, (int)(texture.Height * scale));
        Rectangle destination = new(
            bounds.X + (bounds.Width - drawWidth) / 2,
            bounds.Y + (bounds.Height - drawHeight) / 2,
            drawWidth,
            drawHeight
        );
        b.Draw(texture, destination, Color.White);
    }

    /// <summary>绘制水平居中文字。</summary>
    public static void DrawCenteredText(
        SpriteBatch b,
        SpriteFont font,
        string text,
        Rectangle bounds,
        Color color
    )
    {
        Vector2 size = font.MeasureString(text);
        Vector2 position = new(
            bounds.X + (bounds.Width - size.X) / 2f,
            bounds.Y + (bounds.Height - size.Y) / 2f
        );
        DrawText(b, font, text, position, color);
    }

    /// <summary>绘制带轻微阴影的单行文字。</summary>
    public static void DrawText(
        SpriteBatch b,
        SpriteFont font,
        string text,
        Vector2 position,
        Color color
    )
    {
        Color shadow = Color.Black * 0.25f;
        b.DrawString(font, text, position + new Vector2(1, 1), shadow);
        b.DrawString(font, text, position, color);
    }

    /// <summary>把文本按最大宽度换行为多行；保留手动换行。</summary>
    public static List<string> WrapLines(SpriteFont font, string? text, int maxWidth)
    {
        List<string> lines = new();
        if (string.IsNullOrEmpty(text))
        {
            lines.Add(string.Empty);
            return lines;
        }

        string normalized = text.Replace("\r\n", "\n").Replace('\r', '\n');
        foreach (string paragraph in normalized.Split('\n'))
        {
            if (paragraph.Length == 0)
            {
                lines.Add(string.Empty);
                continue;
            }

            string current = string.Empty;
            foreach (char c in paragraph)
            {
                string candidate = current + c;
                if (current.Length > 0 && font.MeasureString(candidate).X > maxWidth)
                {
                    int lastSpace = current.LastIndexOf(' ');
                    if (c != ' ' && lastSpace > 0)
                    {
                        lines.Add(current[..lastSpace].TrimEnd());
                        current = current[(lastSpace + 1)..].TrimStart() + c;
                    }
                    else
                    {
                        lines.Add(current.TrimEnd());
                        current = c == ' ' ? string.Empty : c.ToString();
                    }
                }
                else
                {
                    current = candidate;
                }
            }

            if (current.Length > 0)
            {
                lines.Add(current.TrimEnd());
            }
        }

        if (lines.Count == 0)
        {
            lines.Add(string.Empty);
        }

        return lines;
    }

    /// <summary>计算换行后多行文本的高度。</summary>
    public static int MeasureLinesHeight(SpriteFont font, IReadOnlyList<string> lines, int lineGap = 2)
    {
        if (lines.Count == 0)
        {
            return 0;
        }

        return lines.Count * (font.LineSpacing + lineGap);
    }
}
