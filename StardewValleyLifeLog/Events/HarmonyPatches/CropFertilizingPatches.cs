using HarmonyLib;
using Microsoft.Xna.Framework;
using StardewValley;
using StardewValley.Objects;
using StardewValley.TerrainFeatures;
using StardewValleyLifeLog.Events.Models;
using SObject = StardewValley.Object;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 农作物施肥事件补丁。SMAPI 未提供农作物施肥事件，因此通过 Harmony 在 <see cref="HoeDirt.plant"/> 执行前后获取施肥结果、实际使用的肥料、是否花盆施肥与施肥瓦片坐标。
/// </summary>
[HarmonyPatch(typeof(HoeDirt), nameof(HoeDirt.plant))]
internal static class CropFertilizingPatches
{
    private const int FertilizerCategory = -19;

    /// <summary>本地玩家对地面耕地或花盆成功施加肥料后触发。</summary>
    public static event EventHandler<CropFertilizingEventArgs>? CropFertilized;

    /// <summary>在施肥前记录实际使用的肥料、原肥料值、是否花盆与施肥瓦片坐标。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        HoeDirt __instance,
        string itemId,
        Farmer who,
        bool isFertilizer,
        out CropFertilizingState? __state
    )
    {
        __state = null;
        if (!isFertilizer || !ReferenceEquals(who, Game1.player))
        {
            return;
        }

        string? fertilizerId = null;
        string? fertilizerName = null;
        SObject? activeObject = who.ActiveObject;
        if (activeObject != null && activeObject.Category == FertilizerCategory)
        {
            fertilizerId = activeObject.QualifiedItemId;
            fertilizerName = activeObject.DisplayName;
        }
        else
        {
            Item fertilizerItem = ItemRegistry.Create(itemId);
            fertilizerId = fertilizerItem.QualifiedItemId;
            fertilizerName = fertilizerItem.DisplayName;
        }

        if (string.IsNullOrEmpty(fertilizerId))
        {
            return;
        }

        if (string.IsNullOrEmpty(fertilizerName))
        {
            fertilizerName = fertilizerId;
        }

        __state = new CropFertilizingState(
            fertilizerId,
            fertilizerName,
            __instance.fertilizer.Value ?? string.Empty,
            IsGardenPot(__instance),
            __instance.Tile
        );
    }

    /// <summary>在施肥成功后检测肥料实际写入并触发 <see cref="CropFertilized"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(
        HoeDirt __instance,
        bool __result,
        CropFertilizingState? __state
    )
    {
        if (__state is null || !__result)
        {
            return;
        }

        string currentFertilizer = __instance.fertilizer.Value ?? string.Empty;
        if (
            string.Equals(
                currentFertilizer,
                __state.PreviousFertilizer,
                StringComparison.Ordinal
            )
        )
        {
            return;
        }

        string? cropItemId = null;
        string? cropItemName = null;
        if (__instance.crop != null)
        {
            (cropItemId, cropItemName) = GetCropIdentity(__instance.crop);
        }

        CropFertilized?.Invoke(
            null,
            new CropFertilizingEventArgs(
                __state.FertilizerId,
                __state.FertilizerName,
                cropItemId,
                cropItemName,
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

    /// <summary>一次施肥执行前的快照数据。</summary>
    private sealed class CropFertilizingState
    {
        public CropFertilizingState(
            string fertilizerId,
            string fertilizerName,
            string previousFertilizer,
            bool isGardenPot,
            Vector2 tile
        )
        {
            FertilizerId = fertilizerId;
            FertilizerName = fertilizerName;
            PreviousFertilizer = previousFertilizer;
            IsGardenPot = isGardenPot;
            Tile = tile;
        }

        public string FertilizerId { get; }

        public string FertilizerName { get; }

        public string PreviousFertilizer { get; }

        public bool IsGardenPot { get; }

        public Vector2 Tile { get; }
    }
}
