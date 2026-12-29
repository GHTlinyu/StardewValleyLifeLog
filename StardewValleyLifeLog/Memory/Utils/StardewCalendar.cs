using System.Globalization;
using System.Text.RegularExpressions;

namespace StardewValleyLifeLog.Memory.Utils;

/// <summary>星露谷季节。</summary>
internal enum StardewSeason
{
    Spring,
    Summer,
    Fall,
    Winter,
}

/// <summary>解析后的星露谷日期（年份、季节与季节内第 1~28 天）。</summary>
internal readonly record struct StardewGameDate(int Year, StardewSeason Season, int Day);

/// <summary>
/// 星露谷游戏日期文本解析工具：兼容中英文的 game_day 文本。每日记忆与季节回忆共用。
/// </summary>
internal static class StardewCalendar
{
    private static readonly Regex EnglishSeasonRegex = new(
        @"\b(spring|summer|fall|autumn|winter)\b",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant
    );
    private static readonly Regex EnglishYearRegex = new(
        @"\byear\s*(\d+)\b|\bY(\d+)\b|(\d+)\s*year\b",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant
    );
    private static readonly Regex EnglishDayOfSeasonRegex = new(
        @"(\d{1,2})\s*(?:of\s+)?(spring|summer|fall|autumn|winter)\b|\b(spring|summer|fall|autumn|winter)\s*,?\s*(\d{1,2})\b",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant
    );
    private static readonly Regex ChineseYearRegex = new(
        @"第?\s*(\d+)\s*年",
        RegexOptions.CultureInvariant
    );
    private static readonly Regex ChineseDayRegex = new(
        @"第?\s*(\d+)\s*[天日]",
        RegexOptions.CultureInvariant
    );
    private static readonly Regex NumberRegex = new(@"(\d+)", RegexOptions.CultureInvariant);

    /// <summary>解析 game_day 文本为年份、季节与季节内第几天。</summary>
    public static bool TryParseGameDay(string? gameDay, out StardewGameDate date)
    {
        date = default;
        if (string.IsNullOrWhiteSpace(gameDay))
        {
            return false;
        }

        string text = gameDay.Trim();
        StardewSeason? season = ParseSeason(text);
        if (season is null)
        {
            return false;
        }

        int? year = null;
        int? day = null;
        Match chineseYear = ChineseYearRegex.Match(text);
        Match chineseDay = ChineseDayRegex.Match(text);
        if (chineseYear.Success)
        {
            year = ParsePositiveInt(chineseYear.Groups[1].Value);
        }
        if (chineseDay.Success)
        {
            day = ParsePositiveInt(chineseDay.Groups[1].Value);
        }

        if (year is null)
        {
            Match englishYear = EnglishYearRegex.Match(text);
            if (englishYear.Success)
            {
                year = ParsePositiveInt(
                    englishYear.Groups[1].Success
                        ? englishYear.Groups[1].Value
                        : (
                            englishYear.Groups[2].Success
                                ? englishYear.Groups[2].Value
                                : englishYear.Groups[3].Value
                        )
                );
            }
        }

        if (day is null)
        {
            Match englishDay = EnglishDayOfSeasonRegex.Match(text);
            if (englishDay.Success)
            {
                day = ParsePositiveInt(
                    englishDay.Groups[1].Success
                        ? englishDay.Groups[1].Value
                        : englishDay.Groups[4].Value
                );
            }
        }

        if (day is null)
        {
            day = FindFallbackDay(text, year);
        }

        if (year is null || year <= 0 || day is null || day < 1 || day > 28)
        {
            return false;
        }

        date = new StardewGameDate(year.Value, season.Value, day.Value);
        return true;
    }

    private static StardewSeason? ParseSeason(string text)
    {
        if (text.Contains('春'))
        {
            return StardewSeason.Spring;
        }
        if (text.Contains('夏'))
        {
            return StardewSeason.Summer;
        }
        if (text.Contains('秋'))
        {
            return StardewSeason.Fall;
        }
        if (text.Contains('冬'))
        {
            return StardewSeason.Winter;
        }

        Match match = EnglishSeasonRegex.Match(text);
        if (!match.Success)
        {
            return null;
        }

        return match.Groups[1].Value.ToLowerInvariant() switch
        {
            "spring" => StardewSeason.Spring,
            "summer" => StardewSeason.Summer,
            "fall" or "autumn" => StardewSeason.Fall,
            "winter" => StardewSeason.Winter,
            _ => null,
        };
    }

    private static int? ParsePositiveInt(string value)
    {
        return int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out int parsed)
            ? parsed
            : null;
    }

    private static int? FindFallbackDay(string text, int? year)
    {
        foreach (Match match in NumberRegex.Matches(text))
        {
            int? value = ParsePositiveInt(match.Value);
            if (value is null)
            {
                continue;
            }
            if (year is not null && !ChineseYearRegex.IsMatch(text) && value == year)
            {
                continue;
            }
            if (value >= 1 && value <= 28)
            {
                return value;
            }
        }

        return null;
    }
}
