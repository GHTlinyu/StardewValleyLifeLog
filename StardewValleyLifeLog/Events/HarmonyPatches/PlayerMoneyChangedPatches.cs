using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 玩家金币变化补丁。SMAPI 未提供金币变化事件，因此通过 Harmony 在 <see cref="Farmer.Money"/> 属性设置前后检测本地玩家金币减少，用于记录晕倒扣除的金币损失。
/// </summary>
[HarmonyPatch(typeof(Farmer), nameof(Farmer.Money), MethodType.Setter)]
internal static class PlayerMoneyChangedPatches
{
    /// <summary>单人游戏中本地玩家金币减少时触发。</summary>
    public static event EventHandler<PlayerMoneyChangedEventArgs>? MoneyChanged;

    /// <summary>在金币属性设置前记录变化前金币数量。</summary>
    [HarmonyPrefix]
    private static void Prefix(Farmer __instance, out int __state)
    {
        __state = __instance.Money;
    }

    /// <summary>在金币属性设置后检测金币减少并触发 <see cref="MoneyChanged"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(Farmer __instance, int __state)
    {
        if (
            Context.IsMultiplayer
            || Game1.player is null
            || !ReferenceEquals(__instance, Game1.player)
        )
        {
            return;
        }

        int newMoney = __instance.Money;
        if (newMoney < __state)
        {
            MoneyChanged?.Invoke(
                null,
                new PlayerMoneyChangedEventArgs(__state, newMoney)
            );
        }
    }
}
