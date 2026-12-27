using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Objects;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 看电视事件补丁。SMAPI 未提供电视节目选择事件，因此通过 Harmony 在 <see cref="TV.selectChannel"/> 执行前后获取玩家实际选择并播放的电视节目。
/// </summary>
[HarmonyPatch(typeof(TV), nameof(TV.selectChannel))]
internal static class TvWatchedPatches
{
    /// <summary>单人游戏中本地玩家选择电视节目后触发。</summary>
    public static event EventHandler<TvWatchedEventArgs>? TvWatched;

    /// <summary>在电视频道选择处理前识别实际播放的节目。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        Farmer? who,
        string? answer,
        out TvWatchedState? __state
    )
    {
        __state = null;
        if (
            Context.IsMultiplayer
            || Game1.player is null
            || who is null
            || !ReferenceEquals(who, Game1.player)
            || string.IsNullOrWhiteSpace(answer)
        )
        {
            return;
        }

        string answerKey = ArgUtility.SplitBySpaceAndGet(answer, 0);
        if (string.IsNullOrEmpty(answerKey) || answerKey == "(Leave)")
        {
            return;
        }

        (string ProgramId, string ProgramName)? program = ResolveProgram(
            answerKey,
            Game1.IsGreenRainingHere()
        );
        if (program is null)
        {
            return;
        }

        __state = new TvWatchedState(program.Value.ProgramId, program.Value.ProgramName);
    }

    /// <summary>在电视频道选择处理后触发看电视事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(TvWatchedState? __state)
    {
        if (__state is null || Context.IsMultiplayer)
        {
            return;
        }

        TvWatched?.Invoke(
            null,
            new TvWatchedEventArgs(__state.ProgramId, __state.ProgramName)
        );
    }

    /// <summary>根据电视频道回答与绿雨状态解析节目标识与显示名称。</summary>
    private static (string ProgramId, string ProgramName)? ResolveProgram(
        string answerKey,
        bool isGreenRaining
    )
    {
        if (isGreenRaining)
        {
            return ("green_rain", "绿雨雪花屏");
        }

        return answerKey switch
        {
            "Weather" => ("weather", "天气预报"),
            "Fortune" => ("fortune", "运势占卜"),
            "Livin'" => ("livin_off_the_land", "离地生活"),
            "The" => ("queen_of_sauce", "酱料女皇"),
            "Fishing" => ("fishing", "钓鱼频道"),
            "???" => ("cursed_doll", "???"),
            _ => null,
        };
    }

    /// <summary>一次电视频道选择的状态快照。</summary>
    private sealed class TvWatchedState
    {
        public TvWatchedState(string programId, string programName)
        {
            ProgramId = programId;
            ProgramName = programName;
        }

        public string ProgramId { get; }

        public string ProgramName { get; }
    }
}
