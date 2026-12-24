using HarmonyLib;
using Microsoft.Xna.Framework;
using StardewValley;
using StardewValley.Objects;
using StardewValley.TerrainFeatures;
using StardewValleyLifeLog.Events.Models;
using SObject = StardewValley.Object;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 种植事件补丁。SMAPI 未提供种植事件，因此通过 Harmony 在 <see cref="HoeDirt.plant"/> 执行前后获取种植结果、实际使用的种子与是否种在花盆中。
/// </summary>
[HarmonyPatch(typeof(HoeDirt), nameof(HoeDirt.plant))]
internal static class CropPlantingPatches
{
    /// <summary>本地玩家成功种下作物种子后触发。</summary>
    public static event EventHandler<CropPlantingEventArgs>? CropPlanted;

    /// <summary>在种植前记录实际使用的种子、是否花盆种植与种植瓦片坐标。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        HoeDirt __instance,
        string itemId,
        Farmer who,
        bool isFertilizer,
        out CropPlantingState? __state
    )
    {
        __state = null;
        if (isFertilizer || !ReferenceEquals(who, Game1.player))
        {
            return;
        }

        string? seedId = null;
        string? seedName = null;
        SObject? activeObject = who.ActiveObject;
        if (activeObject != null && activeObject.Category == -74)
        {
            seedId = activeObject.QualifiedItemId;
            seedName = activeObject.DisplayName;
        }
        else
        {
            Item seedItem = ItemRegistry.Create(itemId);
            seedId = seedItem.QualifiedItemId;
            seedName = seedItem.DisplayName;
        }

        if (string.IsNullOrEmpty(seedId))
        {
            return;
        }

        if (string.IsNullOrEmpty(seedName))
        {
            seedName = seedId;
        }

        Vector2 tile = __instance.Tile;
        bool isGardenPot = IsGardenPot(__instance);
        __state = new CropPlantingState(seedId, seedName, isGardenPot, tile);
    }

    /// <summary>在种植成功后触发 <see cref="CropPlanted"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(bool __result, CropPlantingState? __state)
    {
        if (__state is null || !__result)
        {
            return;
        }

        CropPlanted?.Invoke(
            null,
            new CropPlantingEventArgs(
                __state.SeedId,
                __state.SeedName,
                __state.IsGardenPot,
                (int)__state.Tile.X,
                (int)__state.Tile.Y
            )
        );
    }

    /// <summary>判断当前种植地块是否为花盆。</summary>
    private static bool IsGardenPot(HoeDirt hoeDirt)
    {
        GameLocation? location = hoeDirt.Location;
        return location != null
            && location.objects.TryGetValue(hoeDirt.Tile, out SObject? obj)
            && obj is IndoorPot;
    }

    /// <summary>一次种植执行前的快照数据。</summary>
    private sealed class CropPlantingState
    {
        public CropPlantingState(string seedId, string seedName, bool isGardenPot, Vector2 tile)
        {
            SeedId = seedId;
            SeedName = seedName;
            IsGardenPot = isGardenPot;
            Tile = tile;
        }

        public string SeedId { get; }

        public string SeedName { get; }

        public bool IsGardenPot { get; }

        public Vector2 Tile { get; }
    }
}
