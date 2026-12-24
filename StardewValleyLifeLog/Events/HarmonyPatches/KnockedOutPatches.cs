using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Monsters;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 玩家被击倒事件补丁。SMAPI 未提供玩家生命值归零或被复活事件，因此通过 Harmony 在 <see cref="Farmer.takeDamage"/> 执行前后检测生命值归零，并区分普通击倒与复活效果救回。
/// </summary>
[HarmonyPatch(typeof(Farmer), nameof(Farmer.takeDamage))]
internal static class KnockedOutPatches
{
    /// <summary>单人游戏中本地玩家生命值归零时触发。</summary>
    public static event EventHandler<PlayerFaintedTriggerEventArgs>? PlayerKnockedOut;

    /// <summary>在受伤处理前记录生命值与当日复活状态。</summary>
    [HarmonyPrefix]
    private static void Prefix(Farmer __instance, out KnockoutState? __state)
    {
        __state = null;
        if (
            Context.IsMultiplayer
            || Game1.player is null
            || !ReferenceEquals(__instance, Game1.player)
        )
        {
            return;
        }

        __state = new KnockoutState(
            __instance.health,
            __instance.hasUsedDailyRevive.Value
        );
    }

    /// <summary>在受伤处理后检测生命值归零或复活救回并触发 <see cref="PlayerKnockedOut"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(
        Farmer __instance,
        Monster? damager,
        KnockoutState? __state
    )
    {
        if (
            __state is null
            || Context.IsMultiplayer
            || Game1.player is null
            || __state.HealthBefore <= 0
        )
        {
            return;
        }

        bool revived =
            !__state.HasUsedDailyReviveBefore
            && __instance.hasUsedDailyRevive.Value;
        bool reachedZero = __instance.health <= 0;
        if (!revived && !reachedZero)
        {
            return;
        }

        if (Game1.timeOfDay >= 2600)
        {
            return;
        }

        string? monsterId = null;
        string? monsterName = null;
        if (damager is not null)
        {
            monsterId = damager.Name;
            monsterName = damager.displayName;
            if (string.IsNullOrEmpty(monsterName))
            {
                monsterName = Monster.GetDisplayName(monsterId);
            }

            if (string.IsNullOrEmpty(monsterName))
            {
                monsterName = monsterId;
            }
        }

        int? floorLevel = MonsterDefeatedPatches.GetFloorLevel(Game1.currentLocation);
        PlayerKnockedOut?.Invoke(
            null,
            new PlayerFaintedTriggerEventArgs(
                PlayerFaintedTriggerEventArgs.CategoryKnockedOut,
                floorLevel,
                monsterId,
                monsterName,
                __instance.stamina,
                0,
                revived
            )
        );
    }

    /// <summary>一次受伤处理前的玩家生命值与复活状态快照。</summary>
    private sealed class KnockoutState
    {
        public KnockoutState(int healthBefore, bool hasUsedDailyReviveBefore)
        {
            HealthBefore = healthBefore;
            HasUsedDailyReviveBefore = hasUsedDailyReviveBefore;
        }

        public int HealthBefore { get; }

        public bool HasUsedDailyReviveBefore { get; }
    }
}
