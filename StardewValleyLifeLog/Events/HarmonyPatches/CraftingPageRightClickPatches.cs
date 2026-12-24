using HarmonyLib;
using StardewValley.Menus;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 手工制作事件补丁（右键点击）。SMAPI 未提供手工制作事件，因此通过 Harmony 在 <see cref="CraftingPage.receiveRightClick"/> 执行前后对比制作次数、手持物品与背包变化，检测本地玩家一次点击中实际制作成功的物品。
/// </summary>
[HarmonyPatch(typeof(CraftingPage), nameof(CraftingPage.receiveRightClick))]
internal static class CraftingPageRightClickPatches
{
    /// <summary>单人游戏中本地玩家通过背包或工作台成功制作物品后触发。</summary>
    public static event EventHandler<ItemCraftedEventArgs>? ItemCrafted;

    /// <summary>在右键点击处理前记录制作次数、手持物品与背包快照。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        CraftingPage __instance,
        out CraftingPageLeftClickPatches.CraftingState? __state
    )
    {
        __state = CraftingPageLeftClickPatches.CreateState(__instance);
    }

    /// <summary>在右键点击处理后收集本次点击实际制作的物品并触发 <see cref="ItemCrafted"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(
        CraftingPage __instance,
        CraftingPageLeftClickPatches.CraftingState? __state
    )
    {
        foreach (
            ItemCraftedEventArgs eventArgs in CraftingPageLeftClickPatches.CollectCraftedProducts(
                __instance,
                __state
            )
        )
        {
            ItemCrafted?.Invoke(null, eventArgs);
        }
    }
}
