using HarmonyLib;
using StardewValley;
using StardewValley.Menus;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 建筑购买事件补丁。SMAPI 未提供建筑建造/升级成交事件，因此通过 Harmony 在 <see cref="CarpenterMenu.ConsumeResources"/> 执行前后根据金币变化获取购买结果。
/// </summary>
[HarmonyPatch(typeof(CarpenterMenu), nameof(CarpenterMenu.ConsumeResources))]
internal static class CarpenterPurchasePatches
{
    private const string CarpenterShopId = "Carpenter";

    /// <summary>本地玩家在木匠菜单成功建造或升级建筑后触发。</summary>
    public static event EventHandler<ItemPurchasedEventArgs>? ItemPurchased;

    /// <summary>在扣除建筑资源前记录金币与当前建筑蓝图信息。</summary>
    [HarmonyPrefix]
    private static void Prefix(CarpenterMenu __instance, out CarpenterPurchaseState? __state)
    {
        __state = null;
        if (__instance.Blueprint is not { } blueprint || blueprint.BuildCost <= 0)
        {
            return;
        }

        string buildingName = string.IsNullOrEmpty(blueprint.DisplayName)
            ? blueprint.Id
            : blueprint.DisplayName;
        __state = new CarpenterPurchaseState(
            Game1.player.Money,
            blueprint.Id,
            buildingName,
            GetNpcDisplayName(__instance.Builder)
        );
    }

    /// <summary>在扣除建筑资源后根据实际金币支出触发 <see cref="ItemPurchased"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(CarpenterPurchaseState? __state)
    {
        if (__state is null)
        {
            return;
        }

        int moneySpent = __state.MoneyBefore - Game1.player.Money;
        if (moneySpent <= 0)
        {
            return;
        }

        ItemPurchased?.Invoke(
            null,
            new ItemPurchasedEventArgs(
                __state.BuildingId,
                __state.BuildingName,
                1,
                0,
                moneySpent,
                moneySpent,
                CarpenterShopId,
                __state.ShopName
            )
        );
    }

    /// <summary>获取 NPC 显示名称，找不到时回退为内部名称。</summary>
    private static string GetNpcDisplayName(string npcName)
    {
        NPC? npc = Game1.getCharacterFromName(npcName);
        return npc != null && !string.IsNullOrEmpty(npc.displayName) ? npc.displayName : npcName;
    }

    /// <summary>一次建筑建造/升级执行前的快照数据。</summary>
    private sealed class CarpenterPurchaseState
    {
        public CarpenterPurchaseState(
            int moneyBefore,
            string buildingId,
            string buildingName,
            string shopName
        )
        {
            MoneyBefore = moneyBefore;
            BuildingId = buildingId;
            BuildingName = buildingName;
            ShopName = shopName;
        }

        public int MoneyBefore { get; }

        public string BuildingId { get; }

        public string BuildingName { get; }

        public string ShopName { get; }
    }
}
