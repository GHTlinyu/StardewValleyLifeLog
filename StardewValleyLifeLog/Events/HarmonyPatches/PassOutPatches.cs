using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 玩家晕倒事件补丁（疲劳累晕与熬夜晕倒）。SMAPI 未提供玩家晕倒事件，因此通过 Harmony 在 <see cref="Farmer.startToPassOut"/> 执行前记录晕倒发生时的分类、地点、体力与生命值快照。
/// </summary>
[HarmonyPatch(typeof(Farmer), nameof(Farmer.startToPassOut))]
internal static class PassOutPatches
{
    /// <summary>单人游戏中本地玩家开始晕倒时触发。</summary>
    public static event EventHandler<PlayerFaintedTriggerEventArgs>? PlayerPassedOut;

    /// <summary>在晕倒动画开始前记录晕倒快照。</summary>
    [HarmonyPrefix]
    private static void Prefix(Farmer __instance)
    {
        if (
            Context.IsMultiplayer
            || Game1.player is null
            || !ReferenceEquals(__instance, Game1.player)
        )
        {
            return;
        }

        string category =
            Game1.timeOfDay >= 2600
                ? PlayerFaintedTriggerEventArgs.CategoryLateNight
                : PlayerFaintedTriggerEventArgs.CategoryExhausted;
        int? floorLevel = MonsterDefeatedPatches.GetFloorLevel(Game1.currentLocation);
        PlayerPassedOut?.Invoke(
            null,
            new PlayerFaintedTriggerEventArgs(
                category,
                floorLevel,
                null,
                null,
                __instance.stamina,
                __instance.health,
                false
            )
        );
    }
}
