using HarmonyLib;
using StardewValley;
using StardewValley.TerrainFeatures;
using StardewValley.Tools;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 挖矿事件补丁（大岩石/资源块）。SMAPI 未提供资源块清除结果与掉落事件，因此通过 Harmony 在 <see cref="ResourceClump.performToolAction"/> 执行前后收集本地玩家用镐子清除大岩石、陨石等资源块时的全部掉落。
/// </summary>
[HarmonyPatch(typeof(ResourceClump), nameof(ResourceClump.performToolAction))]
internal static class MiningClumpPatches
{
    /// <summary>本地玩家用镐子清除大岩石/资源块后触发。</summary>
    public static event EventHandler<OreMinedEventArgs>? OreMined;

    /// <summary>在资源块被镐子敲击前记录掉落快照、资源块类型与镐子等级。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        ResourceClump __instance,
        Tool? t,
        out MiningClumpState? __state
    )
    {
        __state = null;
        if (t is not Pickaxe || __instance.health.Value <= 0f)
        {
            return;
        }

        Farmer? farmer = t.getLastFarmerToUse();
        if (!ReferenceEquals(farmer, Game1.player))
        {
            return;
        }

        int parentSheetIndex = __instance.parentSheetIndex.Value;
        if (!TryGetClumpInfo(parentSheetIndex, out string stoneType))
        {
            return;
        }

        GameLocation? location = __instance.Location ?? Game1.currentLocation;
        if (location is null)
        {
            return;
        }

        __state = new MiningClumpState(
            new MiningPickaxePatches.DebrisSnapshot(location),
            parentSheetIndex.ToString(),
            stoneType,
            t.UpgradeLevel
        );
    }

    /// <summary>在资源块被清除成功后收集实际掉落并触发事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(bool __result, MiningClumpState? __state)
    {
        if (__state is null || !__result)
        {
            return;
        }

        Dictionary<(string ItemId, int Quality), MiningPickaxePatches.MiningProduct> products =
            new();
        __state.DebrisBefore.CollectInto(products);
        OreMined?.Invoke(
            null,
            MiningPickaxePatches.CreateEventArgs(
                MiningPickaxePatches.CategoryBoulder,
                __state.StoneId,
                __state.StoneType,
                __state.PickaxeLevel,
                products
            )
        );
    }

    /// <summary>判断资源块是否为可用镐子清除的挖矿资源块，并返回其中文名称。</summary>
    private static bool TryGetClumpInfo(int parentSheetIndex, out string stoneType)
    {
        switch (parentSheetIndex)
        {
            case 148:
                stoneType = "采石场巨石";
                return true;
            case 622:
                stoneType = "陨石";
                return true;
            case 672:
                stoneType = "巨石";
                return true;
            case 752:
            case 754:
            case 756:
            case 758:
                stoneType = "矿井岩石";
                return true;
            default:
                stoneType = string.Empty;
                return false;
        }
    }

    /// <summary>一次资源块镐子敲击执行前的快照数据。</summary>
    private sealed class MiningClumpState
    {
        public MiningClumpState(
            MiningPickaxePatches.DebrisSnapshot debrisBefore,
            string stoneId,
            string stoneType,
            int pickaxeLevel
        )
        {
            DebrisBefore = debrisBefore;
            StoneId = stoneId;
            StoneType = stoneType;
            PickaxeLevel = pickaxeLevel;
        }

        public MiningPickaxePatches.DebrisSnapshot DebrisBefore { get; }

        public string StoneId { get; }

        public string StoneType { get; }

        public int PickaxeLevel { get; }
    }
}
