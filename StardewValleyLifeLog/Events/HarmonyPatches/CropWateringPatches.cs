using HarmonyLib;
using Microsoft.Xna.Framework;
using StardewValley;
using StardewValley.Objects;
using StardewValley.TerrainFeatures;
using StardewValley.Tools;
using StardewValleyLifeLog.Events.Models;
using SObject = StardewValley.Object;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 农作物浇水事件补丁。SMAPI 未提供农作物浇水事件，因此通过 Harmony 在 <see cref="HoeDirt.performToolAction"/> 执行前后对比湿润状态获取浇水结果、瓦片上的作物、水壶等级、蓄力状态、体力消耗与是否花盆浇水。
/// </summary>
[HarmonyPatch(typeof(HoeDirt), nameof(HoeDirt.performToolAction))]
internal static class CropWateringPatches
{
    /// <summary>本地玩家手动用水壶使耕地或花盆由未湿润变为湿润后触发。</summary>
    public static event EventHandler<CropWateringEventArgs>? CropWatered;

    /// <summary>在浇水动作前记录原湿润状态、水壶等级、蓄力状态、体力消耗与是否花盆。</summary>
    [HarmonyPrefix]
    private static void Prefix(HoeDirt __instance, Tool? t, out CropWateringState? __state)
    {
        __state = null;
        if (t is not WateringCan can)
        {
            return;
        }

        Farmer? who = can.getLastFarmerToUse();
        if (who is null || !ReferenceEquals(who, Game1.player))
        {
            return;
        }

        int toolPower = who.toolPower.Value;
        double staminaCost = can.isEfficient.Value
            ? 0d
            : 2 * (toolPower + 1) - who.FarmingLevel * 0.1f;
        __state = new CropWateringState(
            __instance.isWatered(),
            can.UpgradeLevel,
            toolPower > 0,
            staminaCost,
            IsGardenPot(__instance),
            __instance.Tile
        );
    }

    /// <summary>在浇水动作后检测湿润状态由未湿润变为湿润并触发 <see cref="CropWatered"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(HoeDirt __instance, CropWateringState? __state)
    {
        if (__state is null || __state.WasWatered || !__instance.isWatered())
        {
            return;
        }

        string? cropItemId = null;
        string? cropItemName = null;
        if (__instance.crop != null)
        {
            (cropItemId, cropItemName) = GetCropIdentity(__instance.crop);
        }

        CropWatered?.Invoke(
            null,
            new CropWateringEventArgs(
                cropItemId,
                cropItemName,
                __state.CanLevel,
                __state.IsCharged,
                __state.StaminaCost,
                __state.IsGardenPot,
                (int)__state.Tile.X,
                (int)__state.Tile.Y
            )
        );
    }

    /// <summary>获取作物收获物品的标识与显示名称。</summary>
    private static (string? ItemId, string? ItemName) GetCropIdentity(Crop crop)
    {
        string rawItemId = crop.indexOfHarvest.Value;
        if (string.IsNullOrWhiteSpace(rawItemId) || rawItemId == "0")
        {
            return (null, null);
        }

        string qualifiedItemId = ItemRegistry.IsQualifiedItemId(rawItemId)
            ? rawItemId
            : ItemRegistry.QualifyItemId(rawItemId) ?? ("(O)" + rawItemId);
        Item item = ItemRegistry.Create(qualifiedItemId, 1);
        string itemId = string.IsNullOrEmpty(item.QualifiedItemId)
            ? qualifiedItemId
            : item.QualifiedItemId;
        string itemName = string.IsNullOrEmpty(item.DisplayName)
            ? itemId
            : item.DisplayName;
        return (itemId, itemName);
    }

    /// <summary>判断当前地块是否为花盆。</summary>
    private static bool IsGardenPot(HoeDirt hoeDirt)
    {
        GameLocation? location = hoeDirt.Location;
        return location != null
            && location.objects.TryGetValue(hoeDirt.Tile, out SObject? obj)
            && obj is IndoorPot;
    }

    /// <summary>一次浇水动作前的快照数据。</summary>
    private sealed class CropWateringState
    {
        public CropWateringState(
            bool wasWatered,
            int canLevel,
            bool isCharged,
            double staminaCost,
            bool isGardenPot,
            Vector2 tile
        )
        {
            WasWatered = wasWatered;
            CanLevel = canLevel;
            IsCharged = isCharged;
            StaminaCost = staminaCost;
            IsGardenPot = isGardenPot;
            Tile = tile;
        }

        public bool WasWatered { get; }

        public int CanLevel { get; }

        public bool IsCharged { get; }

        public double StaminaCost { get; }

        public bool IsGardenPot { get; }

        public Vector2 Tile { get; }
    }
}
