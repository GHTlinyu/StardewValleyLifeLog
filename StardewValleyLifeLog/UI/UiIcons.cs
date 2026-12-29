using FontStashSharp;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewValleyLifeLog.Memory.Models;

namespace StardewValleyLifeLog.UI;

/// <summary>
/// 界面图标：使用 Font Awesome Free Solid 字体渲染，图标名称与枚举一一对应。
/// </summary>
internal enum UiIcon
{
    None,
    BookOpen,
    ChevronLeft,
    ChevronRight,
    ChevronDown,
    ChevronUp,
    CalendarDays,
    Star,
    ClockRotateLeft,
    BoxOpen,
    Coins,
    SackDollar,
    CartShopping,
    ClipboardList,
    ListUl,
    FileLines,
    TriangleExclamation,
    Inbox,
    HourglassHalf,
    BasketShopping,
    Droplet,
    Seedling,
    WheatAwn,
    Tree,
    Paw,
    Jar,
    Gem,
    Comments,
    Heart,
    Shirt,
    Tv,
    House,
    Couch,
    Phone,
    Compass,
    Hammer,
    Utensils,
    Landmark,
    ListCheck,
    Flag,
    ArrowUp,
    Bed,
    Leaf,
    Sun,
    CloudRain,
    CloudBolt,
    Snowflake,
    Wind,
    CloudShowersHeavy,
    Cloud,
    Fish,
    ClipboardCheck,
    Gift,
    HeartCrack,
    ArrowDown,
}

/// <summary>
/// 图标渲染器：懒加载图标字体，按目标矩形缩放并居中绘制图标。
/// </summary>
internal static class UiIcons
{
    private const string FontAssetRelativePath = "assets/fonts/fa-solid-900.ttf";

    private static readonly Dictionary<UiIcon, int> GlyphCodes = new()
    {
        [UiIcon.BookOpen] = 0xF518,
        [UiIcon.ChevronLeft] = 0xF053,
        [UiIcon.ChevronRight] = 0xF054,
        [UiIcon.ChevronDown] = 0xF078,
        [UiIcon.ChevronUp] = 0xF077,
        [UiIcon.CalendarDays] = 0xF073,
        [UiIcon.Star] = 0xF005,
        [UiIcon.ClockRotateLeft] = 0xF1DA,
        [UiIcon.BoxOpen] = 0xF49E,
        [UiIcon.Coins] = 0xF51E,
        [UiIcon.SackDollar] = 0xF81D,
        [UiIcon.CartShopping] = 0xF07A,
        [UiIcon.ClipboardList] = 0xF46D,
        [UiIcon.ListUl] = 0xF0CA,
        [UiIcon.FileLines] = 0xF15C,
        [UiIcon.TriangleExclamation] = 0xF071,
        [UiIcon.Inbox] = 0xF01C,
        [UiIcon.HourglassHalf] = 0xF252,
        [UiIcon.BasketShopping] = 0xF291,
        [UiIcon.Droplet] = 0xF043,
        [UiIcon.Seedling] = 0xF4D8,
        [UiIcon.WheatAwn] = 0xE2CD,
        [UiIcon.Tree] = 0xF1BB,
        [UiIcon.Paw] = 0xF1B0,
        [UiIcon.Jar] = 0xE516,
        [UiIcon.Gem] = 0xF3A5,
        [UiIcon.Comments] = 0xF086,
        [UiIcon.Heart] = 0xF004,
        [UiIcon.Shirt] = 0xF553,
        [UiIcon.Tv] = 0xF26C,
        [UiIcon.House] = 0xF015,
        [UiIcon.Couch] = 0xF4B8,
        [UiIcon.Phone] = 0xF095,
        [UiIcon.Compass] = 0xF14E,
        [UiIcon.Hammer] = 0xF6E3,
        [UiIcon.Utensils] = 0xF2E7,
        [UiIcon.Landmark] = 0xF66F,
        [UiIcon.ListCheck] = 0xF0AE,
        [UiIcon.Flag] = 0xF024,
        [UiIcon.ArrowUp] = 0xF062,
        [UiIcon.Bed] = 0xF236,
        [UiIcon.Leaf] = 0xF06C,
        [UiIcon.Sun] = 0xF185,
        [UiIcon.CloudRain] = 0xF73D,
        [UiIcon.CloudBolt] = 0xF76C,
        [UiIcon.Snowflake] = 0xF2DC,
        [UiIcon.Wind] = 0xF72E,
        [UiIcon.CloudShowersHeavy] = 0xF740,
        [UiIcon.Cloud] = 0xF0C2,
        [UiIcon.Fish] = 0xF578,
        [UiIcon.ClipboardCheck] = 0xF46C,
        [UiIcon.Gift] = 0xF06B,
        [UiIcon.HeartCrack] = 0xF7A9,
        [UiIcon.ArrowDown] = 0xF063,
    };

    private static readonly Dictionary<int, SpriteFontBase> FontCache = new();
    private static FontSystem? _fontSystem;
    private static bool _fontLoadAttempted;

    /// <summary>获取天气代码对应的图标；无法识别时返回云朵图标。</summary>
    public static UiIcon GetWeatherIcon(string? weather)
    {
        return (weather ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "sunny" => UiIcon.Sun,
            "rainy" => UiIcon.CloudRain,
            "stormy" => UiIcon.CloudBolt,
            "snowy" => UiIcon.Snowflake,
            "windy" => UiIcon.Wind,
            "green_rain" => UiIcon.CloudShowersHeavy,
            _ => UiIcon.Cloud,
        };
    }

    /// <summary>获取生活时间轴分组对应的图标。</summary>
    public static UiIcon GetTimelineGroupIcon(DailyTimelineGroup group)
    {
        return group switch
        {
            DailyTimelineGroup.FarmCare => UiIcon.Droplet,
            DailyTimelineGroup.Planting => UiIcon.Seedling,
            DailyTimelineGroup.Harvest => UiIcon.WheatAwn,
            DailyTimelineGroup.TreeChopping => UiIcon.Tree,
            DailyTimelineGroup.AnimalCare => UiIcon.Paw,
            DailyTimelineGroup.ArtisanCollect => UiIcon.Jar,
            DailyTimelineGroup.Mining => UiIcon.Gem,
            DailyTimelineGroup.VillagerChat => UiIcon.Comments,
            DailyTimelineGroup.HeartEvent => UiIcon.Heart,
            DailyTimelineGroup.OutfitChange => UiIcon.Shirt,
            DailyTimelineGroup.TvWatching => UiIcon.Tv,
            DailyTimelineGroup.HomeDecoration => UiIcon.Couch,
            DailyTimelineGroup.PhoneCall => UiIcon.Phone,
            DailyTimelineGroup.CalendarView => UiIcon.CalendarDays,
            DailyTimelineGroup.Shopping => UiIcon.CartShopping,
            DailyTimelineGroup.Selling => UiIcon.Coins,
            DailyTimelineGroup.Exploration => UiIcon.Compass,
            DailyTimelineGroup.Crafting => UiIcon.Hammer,
            DailyTimelineGroup.Cooking => UiIcon.Utensils,
            DailyTimelineGroup.MuseumDonation => UiIcon.Landmark,
            DailyTimelineGroup.QuestProgress => UiIcon.ListCheck,
            DailyTimelineGroup.CommunityMilestone => UiIcon.Flag,
            DailyTimelineGroup.SkillUpgrade => UiIcon.ArrowUp,
            DailyTimelineGroup.Fainting => UiIcon.Bed,
            _ => UiIcon.BookOpen,
        };
    }

    /// <summary>在目标矩形内居中绘制图标；字体不可用或图标未登记时返回 false。</summary>
    public static bool TryDraw(
        SpriteBatch b,
        UiIcon icon,
        Rectangle bounds,
        Color color,
        bool drawShadow = true
    )
    {
        if (icon == UiIcon.None || bounds.Width <= 0 || bounds.Height <= 0)
        {
            return false;
        }

        if (!GlyphCodes.TryGetValue(icon, out int code))
        {
            return false;
        }

        SpriteFontBase? font = GetFont(bounds.Height);
        if (font is null)
        {
            return false;
        }

        string glyph = char.ConvertFromUtf32(code);
        Vector2 measured = font.MeasureString(glyph);
        if (measured.X <= 0 || measured.Y <= 0)
        {
            return false;
        }

        float scale = Math.Min(
            (float)bounds.Width / measured.X,
            (float)bounds.Height / measured.Y
        );
        Vector2 drawSize = measured * scale;
        Vector2 position = new(
            bounds.X + (bounds.Width - drawSize.X) / 2f,
            bounds.Y + (bounds.Height - drawSize.Y) / 2f
        );
        Vector2 drawScale = new(scale, scale);
        if (drawShadow)
        {
            b.DrawString(
                font,
                glyph,
                position + new Vector2(1, 1),
                Color.Black * 0.25f,
                0f,
                Vector2.Zero,
                drawScale,
                0f
            );
        }

        b.DrawString(font, glyph, position, color, 0f, Vector2.Zero, drawScale, 0f);
        return true;
    }

    private static SpriteFontBase? GetFont(int pixelSize)
    {
        int size = Math.Clamp(pixelSize, 8, 128);
        if (FontCache.TryGetValue(size, out SpriteFontBase? cached))
        {
            return cached;
        }

        if (!EnsureFontSystem())
        {
            return null;
        }

        SpriteFontBase font = _fontSystem!.GetFont(size);
        FontCache[size] = font;
        return font;
    }

    private static bool EnsureFontSystem()
    {
        if (_fontLoadAttempted)
        {
            return _fontSystem is not null;
        }

        _fontLoadAttempted = true;
        try
        {
            string fontPath = Path.Combine(
                UiRuntime.Helper.DirectoryPath,
                FontAssetRelativePath.Replace('/', Path.DirectorySeparatorChar)
            );
            if (!File.Exists(fontPath))
            {
                UiRuntime.Monitor.Log($"UiIcons：未找到图标字体文件：{fontPath}", LogLevel.Warn);
                return false;
            }

            FontSystem fontSystem = new();
            fontSystem.AddFont(File.ReadAllBytes(fontPath));
            _fontSystem = fontSystem;
            return true;
        }
        catch (Exception ex)
        {
            UiRuntime.Monitor.Log($"UiIcons：加载图标字体失败：{ex}", LogLevel.Warn);
            return false;
        }
    }
}
