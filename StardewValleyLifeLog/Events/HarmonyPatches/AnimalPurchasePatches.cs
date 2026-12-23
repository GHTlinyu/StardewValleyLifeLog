using HarmonyLib;
using StardewValley;
using StardewValley.Menus;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 动物购买事件补丁。SMAPI 未提供动物购买成交事件，因此通过 Harmony 在 <see cref="PurchaseAnimalsMenu.textBoxEnter(TextBox)"/> 执行前后根据金币变化获取购买结果。
/// </summary>
[HarmonyPatch(typeof(PurchaseAnimalsMenu), nameof(PurchaseAnimalsMenu.textBoxEnter))]
internal static class AnimalPurchasePatches
{
    private const string AnimalShopId = "AnimalShop";

    /// <summary>本地玩家在动物商店成功购买动物后触发。</summary>
    public static event EventHandler<ItemPurchasedEventArgs>? ItemPurchased;

    /// <summary>在动物购买确认前记录金币与动物类型信息。</summary>
    [HarmonyPrefix]
    private static void Prefix(PurchaseAnimalsMenu __instance, out AnimalPurchaseState? __state)
    {
        __state = null;
        if (
            !__instance.namingAnimal
            || __instance.animalBeingPurchased is not { } animal
            || __instance.priceOfAnimal <= 0
        )
        {
            return;
        }

        string typeId = animal.type.Value;
        if (string.IsNullOrEmpty(typeId))
        {
            return;
        }

        string displayName = animal.displayType;
        if (string.IsNullOrEmpty(displayName))
        {
            displayName = typeId;
        }

        __state = new AnimalPurchaseState(Game1.player.Money, typeId, displayName);
    }

    /// <summary>在动物购买确认后根据实际金币支出触发 <see cref="ItemPurchased"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(AnimalPurchaseState? __state)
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
                __state.AnimalTypeId,
                __state.AnimalTypeName,
                1,
                0,
                moneySpent,
                moneySpent,
                AnimalShopId,
                GetNpcDisplayName("Marnie")
            )
        );
    }

    /// <summary>获取 NPC 显示名称，找不到时回退为内部名称。</summary>
    private static string GetNpcDisplayName(string npcName)
    {
        NPC? npc = Game1.getCharacterFromName(npcName);
        return npc != null && !string.IsNullOrEmpty(npc.displayName) ? npc.displayName : npcName;
    }

    /// <summary>一次动物购买执行前的快照数据。</summary>
    private sealed class AnimalPurchaseState
    {
        public AnimalPurchaseState(int moneyBefore, string animalTypeId, string animalTypeName)
        {
            MoneyBefore = moneyBefore;
            AnimalTypeId = animalTypeId;
            AnimalTypeName = animalTypeName;
        }

        public int MoneyBefore { get; }

        public string AnimalTypeId { get; }

        public string AnimalTypeName { get; }
    }
}
