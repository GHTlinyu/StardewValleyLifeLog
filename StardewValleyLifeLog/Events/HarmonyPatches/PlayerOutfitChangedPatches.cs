using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Locations;
using StardewValley.Menus;
using StardewValley.Objects;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 玩家穿搭事件补丁。SMAPI 未提供玩家装备槽变化事件，因此通过 Harmony 在会修改玩家装备槽的界面与操作入口执行前后对比装备槽快照并触发事件。
/// </summary>
[HarmonyPatch(
    typeof(InventoryPage),
    nameof(InventoryPage.receiveLeftClick),
    new[] { typeof(int), typeof(int), typeof(bool) }
)]
internal static class PlayerOutfitChangedPatches
{
    private const string CategoryHat = "hat";
    private const string CategoryRing = "ring";
    private const string CategoryClothes = "clothes";
    private const string CategoryShoes = "shoes";

    /// <summary>单人游戏中本地玩家装备槽物品发生变化后触发。</summary>
    public static event EventHandler<PlayerOutfitChangedEventArgs>? PlayerOutfitChanged;

    /// <summary>在背包界面左键点击前记录本地玩家装备槽快照。</summary>
    [HarmonyPrefix]
    private static void Prefix(out OutfitSnapshot? __state)
    {
        __state = CaptureSnapshotIfNeeded();
    }

    /// <summary>在背包界面左键点击后对比装备槽快照并触发事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(OutfitSnapshot? __state)
    {
        RaiseChangedSlots(__state);
    }

    /// <summary>裁缝菜单左键点击换装补丁。</summary>
    [HarmonyPatch(
        typeof(TailoringMenu),
        nameof(TailoringMenu.receiveLeftClick),
        new[] { typeof(int), typeof(int), typeof(bool) }
    )]
    private static class TailoringMenuLeftClickPatch
    {
        [HarmonyPrefix]
        private static void Prefix(out OutfitSnapshot? __state)
        {
            __state = CaptureSnapshotIfNeeded();
        }

        [HarmonyPostfix]
        private static void Postfix(OutfitSnapshot? __state)
        {
            RaiseChangedSlots(__state);
        }
    }

    /// <summary>锻造菜单左键点击换装补丁。</summary>
    [HarmonyPatch(
        typeof(ForgeMenu),
        nameof(ForgeMenu.receiveLeftClick),
        new[] { typeof(int), typeof(int), typeof(bool) }
    )]
    private static class ForgeMenuLeftClickPatch
    {
        [HarmonyPrefix]
        private static void Prefix(out OutfitSnapshot? __state)
        {
            __state = CaptureSnapshotIfNeeded();
        }

        [HarmonyPostfix]
        private static void Postfix(OutfitSnapshot? __state)
        {
            RaiseChangedSlots(__state);
        }
    }

    /// <summary>沙漠节化妆换装补丁。</summary>
    [HarmonyPatch(
        typeof(DesertFestival),
        nameof(DesertFestival.ReceiveMakeOver),
        new[] { typeof(int) }
    )]
    private static class DesertFestivalMakeOverPatch
    {
        [HarmonyPrefix]
        private static void Prefix(out OutfitSnapshot? __state)
        {
            __state = CaptureSnapshotIfNeeded();
        }

        [HarmonyPostfix]
        private static void Postfix(OutfitSnapshot? __state)
        {
            RaiseChangedSlots(__state);
        }
    }

    /// <summary>玩家每日更新期间被诅咒假人互换衣物补丁。</summary>
    [HarmonyPatch(typeof(Farmer), nameof(Farmer.dayupdate))]
    private static class FarmerDayUpdatePatch
    {
        [HarmonyPrefix]
        private static void Prefix(Farmer __instance, out OutfitSnapshot? __state)
        {
            __state = ReferenceEquals(__instance, Game1.player)
                ? CaptureSnapshotIfNeeded()
                : null;
        }

        [HarmonyPostfix]
        private static void Postfix(Farmer __instance, OutfitSnapshot? __state)
        {
            if (!ReferenceEquals(__instance, Game1.player))
            {
                return;
            }

            RaiseChangedSlots(__state);
        }
    }

    /// <summary>玩家更换帽子方法补丁。</summary>
    [HarmonyPatch(typeof(Farmer), nameof(Farmer.changeHat))]
    private static class FarmerChangeHatPatch
    {
        [HarmonyPrefix]
        private static void Prefix(Farmer __instance, out OutfitSnapshot? __state)
        {
            __state = ReferenceEquals(__instance, Game1.player)
                ? CaptureSnapshotIfNeeded()
                : null;
        }

        [HarmonyPostfix]
        private static void Postfix(Farmer __instance, OutfitSnapshot? __state)
        {
            if (!ReferenceEquals(__instance, Game1.player))
            {
                return;
            }

            RaiseChangedSlots(__state);
        }
    }

    /// <summary>与普通人体模型互换衣物的装备槽变化补丁。</summary>
    [HarmonyPatch(typeof(Mannequin), nameof(Mannequin.updateWhenCurrentLocation))]
    private static class MannequinSwapPatch
    {
        [HarmonyPrefix]
        private static void Prefix(Mannequin __instance, out OutfitSnapshot? __state)
        {
            __state =
                __instance.changeMutex is not null && __instance.changeMutex.IsLockHeld()
                    ? CaptureSnapshotIfNeeded()
                    : null;
        }

        [HarmonyPostfix]
        private static void Postfix(OutfitSnapshot? __state)
        {
            RaiseChangedSlots(__state);
        }
    }

    /// <summary>调试命令 SkullGear 换装补丁。</summary>
    [HarmonyPatch(typeof(DebugCommands.DefaultHandlers), nameof(DebugCommands.DefaultHandlers.SkullGear))]
    private static class SkullGearCommandPatch
    {
        [HarmonyPrefix]
        private static void Prefix(out OutfitSnapshot? __state)
        {
            __state = CaptureSnapshotIfNeeded();
        }

        [HarmonyPostfix]
        private static void Postfix(OutfitSnapshot? __state)
        {
            RaiseChangedSlots(__state);
        }
    }

    /// <summary>记录本地玩家当前 6 个装备槽快照；非单人游戏或玩家不存在时返回 <c>null</c>。</summary>
    private static OutfitSnapshot? CaptureSnapshotIfNeeded()
    {
        if (Context.IsMultiplayer || Game1.player is null)
        {
            return null;
        }

        return CaptureSnapshot();
    }

    /// <summary>记录本地玩家当前 6 个装备槽的物品引用。</summary>
    private static OutfitSnapshot CaptureSnapshot()
    {
        Farmer player = Game1.player;
        return new OutfitSnapshot(
            player.hat?.Value,
            player.leftRing?.Value,
            player.rightRing?.Value,
            player.shirtItem?.Value,
            player.pantsItem?.Value,
            player.boots?.Value
        );
    }

    /// <summary>对比操作前后的装备槽快照，为每个发生变化的槽位触发事件。</summary>
    private static void RaiseChangedSlots(OutfitSnapshot? before)
    {
        if (before is null || Context.IsMultiplayer || Game1.player is null)
        {
            return;
        }

        OutfitSnapshot after = CaptureSnapshot();
        RaiseChangedSlot(CategoryHat, before.Hat, after.Hat);
        RaiseChangedSlot(CategoryRing, before.LeftRing, after.LeftRing);
        RaiseChangedSlot(CategoryRing, before.RightRing, after.RightRing);
        RaiseChangedSlot(CategoryClothes, before.Shirt, after.Shirt);
        RaiseChangedSlot(CategoryClothes, before.Pants, after.Pants);
        RaiseChangedSlot(CategoryShoes, before.Boots, after.Boots);
    }

    /// <summary>单个装备槽发生变化时读取新旧物品信息并触发事件。</summary>
    private static void RaiseChangedSlot(string category, Item? before, Item? after)
    {
        if (ReferenceEquals(before, after))
        {
            return;
        }

        (string? itemId, string? itemName) = GetItemInfo(after);
        (string? previousItemId, string? previousItemName) = GetItemInfo(before);
        PlayerOutfitChanged?.Invoke(
            null,
            new PlayerOutfitChangedEventArgs(
                category,
                itemId,
                itemName,
                previousItemId,
                previousItemName
            )
        );
    }

    /// <summary>获取物品的 QualifiedItemId 与显示名称；物品为 <c>null</c> 时均返回 <c>null</c>。</summary>
    private static (string? ItemId, string? ItemName) GetItemInfo(Item? item)
    {
        if (item is null)
        {
            return (null, null);
        }

        string qualifiedItemId = item.QualifiedItemId;
        string itemId = string.IsNullOrEmpty(qualifiedItemId) ? item.ItemId : qualifiedItemId;
        if (string.IsNullOrEmpty(itemId))
        {
            return (null, null);
        }

        string itemName = string.IsNullOrEmpty(item.DisplayName) ? itemId : item.DisplayName;
        return (itemId, itemName);
    }

    /// <summary>一次操作前后的本地玩家装备槽物品引用快照。</summary>
    private sealed class OutfitSnapshot
    {
        public OutfitSnapshot(
            Item? hat,
            Item? leftRing,
            Item? rightRing,
            Item? shirt,
            Item? pants,
            Item? boots
        )
        {
            Hat = hat;
            LeftRing = leftRing;
            RightRing = rightRing;
            Shirt = shirt;
            Pants = pants;
            Boots = boots;
        }

        public Item? Hat { get; }

        public Item? LeftRing { get; }

        public Item? RightRing { get; }

        public Item? Shirt { get; }

        public Item? Pants { get; }

        public Item? Boots { get; }
    }
}
