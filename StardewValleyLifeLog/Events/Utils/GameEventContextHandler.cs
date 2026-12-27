using StardewModdingAPI;
using StardewValley;
using StardewValley.Network;

namespace StardewValleyLifeLog.Events.Utils;

/// <summary>
/// 事件上下文处理方法：提供创建事件时读取存档、时间、地点、天气、运势与坐标等固定字段的方法。
/// </summary>
internal static class GameEventContextHandler
{
    /// <summary>获取当前存档目录名；无法获取时返回空字符串。</summary>
    public static string GetSaveId()
    {
        return Constants.SaveFolderName ?? string.Empty;
    }

    /// <summary>获取当前游戏日期文本。</summary>
    public static string GetGameDay()
    {
        return Game1.Date.ToString();
    }

    /// <summary>获取当前游戏内时间文本。</summary>
    public static string GetGameTime()
    {
        return Game1.getTimeOfDayString(Game1.timeOfDay);
    }

    /// <summary>获取当前现实时间。</summary>
    public static DateTime GetOccurredAt()
    {
        return DateTime.Now;
    }

    /// <summary>获取当前农场类型标识。</summary>
    public static string GetWhichFarm()
    {
        return Game1.GetFarmTypeKey();
    }

    /// <summary>获取当前地图名称；无法获取时返回 <c>null</c>。</summary>
    public static string? GetLocationName()
    {
        return Game1.currentLocation?.Name;
    }

    /// <summary>获取事件发生时当前地点上下文的天气代码。</summary>
    /// <param name="location">事件发生时的地点；为 <c>null</c> 时返回 <c>null</c>。</param>
    /// <returns>天气代码：sunny、rainy、stormy、snowy、windy、green_rain；无法获取时为 <c>null</c>。</returns>
    public static string? GetWeather(GameLocation? location)
    {
        LocationWeather? weather = location?.GetWeather();
        if (weather is null)
        {
            return null;
        }

        if (weather.IsGreenRain)
        {
            return "green_rain";
        }

        if (weather.IsLightning)
        {
            return "stormy";
        }

        if (weather.IsRaining)
        {
            return "rainy";
        }

        if (weather.IsSnowing)
        {
            return "snowy";
        }

        if (weather.IsDebrisWeather)
        {
            return "windy";
        }

        return "sunny";
    }

    /// <summary>获取玩家当天运势值。</summary>
    /// <returns>玩家当天运势值（<see cref="Farmer.DailyLuck"/>）；玩家不存在时为 <c>null</c>。</returns>
    public static double? GetDailyLuck()
    {
        return Game1.player?.DailyLuck;
    }

    /// <summary>获取事件瓦片 X 坐标；未指定时回退为玩家当前瓦片 X 坐标。</summary>
    /// <param name="tileX">事件指定的目标瓦片 X 坐标；为 <c>null</c> 时使用玩家当前瓦片。</param>
    public static int? GetTileX(int? tileX = null)
    {
        return tileX ?? Game1.player?.TilePoint.X;
    }

    /// <summary>获取事件瓦片 Y 坐标；未指定时回退为玩家当前瓦片 Y 坐标。</summary>
    /// <param name="tileY">事件指定的目标瓦片 Y 坐标；为 <c>null</c> 时使用玩家当前瓦片。</param>
    public static int? GetTileY(int? tileY = null)
    {
        return tileY ?? Game1.player?.TilePoint.Y;
    }
}
