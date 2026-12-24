using HarmonyLib;
using StardewValley.Menus;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 烹饪事件补丁（右键点击）。SMAPI 未提供烹饪事件，因此通过 Harmony 在 <see cref="CraftingPage.receiveRightClick"/> 执行前后对比烹饪次数、手持物品与背包变化，检测本地玩家一次点击中实际烹饪成功的物品。
/// </summary>
[HarmonyPatch(typeof(CraftingPage), nameof(CraftingPage.receiveRightClick))]
internal static class CookingPageRightClickPatches
{
    /// <summary>单人游戏中本地玩家通过厨房或便携炊具成功烹饪后触发。</summary>
    public static event EventHandler<ItemCookedEventArgs>? ItemCooked;

    /// <summary>在右键点击处理前记录烹饪次数、手持物品与背包快照。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        CraftingPage __instance,
        out CookingPageLeftClickPatches.CookingState? __state
    )
    {
        __state = CookingPageLeftClickPatches.CreateState(__instance);
    }

    /// <summary>在右键点击处理后收集本次点击实际烹饪的物品并触发 <see cref="ItemCooked"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(
        CraftingPage __instance,
        CookingPageLeftClickPatches.CookingState? __state
    )
    {
        foreach (
            ItemCookedEventArgs eventArgs in CookingPageLeftClickPatches.CollectCookedProducts(
                __instance,
                __state
            )
        )
        {
            ItemCooked?.Invoke(null, eventArgs);
        }
    }
}
