using HarmonyLib;
using Microsoft.Xna.Framework;
using StardewValley;
using StardewValley.TerrainFeatures;
using StardewValley.Tools;
using StardewValleyLifeLog.Events.Models;
using SObject = StardewValley.Object;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 锄头挖掘事件补丁。SMAPI 未提供锄头挖掘结果与掉落物品的事件，因此通过 Harmony 在 <see cref="Hoe.DoFunction(GameLocation, int, int, int, Farmer)"/> 前后对比地形与掉落。
/// </summary>
[HarmonyPatch(typeof(Hoe), nameof(Hoe.DoFunction))]
internal static class HoeDiggingPatches
{
    private const int SnapshotTileRadius = 6;
    private const string ArtifactSpotCategory = "artifact_spot";
    private const string TillageCategory = "tillage";
    private const string WildDiggingCategory = "wild_digging";
    private const string EmptyDigCategory = "empty_dig";

    /// <summary>本地玩家完成一次锄头挖掘后触发。</summary>
    public static event EventHandler<HoeDiggingEventArgs>? HoeDiggingCompleted;

    /// <summary>在锄头挖掘执行前记录体力、蓄力状态、可能受影响地块的地形与物品及现有掉落数量。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        GameLocation location,
        int x,
        int y,
        Farmer who,
        out HoeDiggingSnapshot? __state
    )
    {
        __state = null;
        if (!ReferenceEquals(who, Game1.player))
        {
            return;
        }

        Vector2 originTile = new(x / 64, y / 64);
        Dictionary<Vector2, SObject> objectsBefore = new();
        Dictionary<Vector2, TerrainFeature> featuresBefore = new();
        foreach (Vector2 tile in EnumerateSnapshotTiles(originTile))
        {
            if (location.objects.TryGetValue(tile, out SObject? obj))
            {
                objectsBefore[tile] = obj;
            }

            if (location.terrainFeatures.TryGetValue(tile, out TerrainFeature? feature))
            {
                featuresBefore[tile] = feature;
            }
        }

        __state = new HoeDiggingSnapshot(
            who.Stamina,
            who.toolPower.Value,
            originTile,
            objectsBefore,
            featuresBefore,
            location.debris.Count
        );
    }

    /// <summary>在锄头挖掘执行后判定行为分类、收集掉落并触发 <see cref="HoeDiggingCompleted"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(
        GameLocation location,
        Farmer who,
        Hoe __instance,
        HoeDiggingSnapshot? __state
    )
    {
        if (__state is null)
        {
            return;
        }

        bool artifactSpotDug = false;
        bool terrainChanged = false;
        foreach (KeyValuePair<Vector2, SObject> pair in __state.ObjectsBefore)
        {
            bool stillSame =
                location.objects.TryGetValue(pair.Key, out SObject? current)
                && ReferenceEquals(current, pair.Value);
            if (stillSame)
            {
                continue;
            }

            terrainChanged = true;
            if (IsArtifactSpot(pair.Value))
            {
                artifactSpotDug = true;
            }
        }

        foreach (KeyValuePair<Vector2, TerrainFeature> pair in __state.FeaturesBefore)
        {
            bool stillSame =
                location.terrainFeatures.TryGetValue(pair.Key, out TerrainFeature? current)
                && ReferenceEquals(current, pair.Value);
            if (!stillSame)
            {
                terrainChanged = true;
            }
        }

        bool newHoeDirt = false;
        foreach (Vector2 tile in EnumerateSnapshotTiles(__state.OriginTile))
        {
            if (
                location.terrainFeatures.TryGetValue(tile, out TerrainFeature? feature)
                && feature is HoeDirt
                && !(
                    __state.FeaturesBefore.TryGetValue(tile, out TerrainFeature? beforeFeature)
                    && beforeFeature is HoeDirt
                )
            )
            {
                newHoeDirt = true;
                break;
            }
        }

        bool canPlantHere = location.GetData()?.CanPlantHere ?? location.IsFarm;
        string category;
        if (artifactSpotDug)
        {
            category = ArtifactSpotCategory;
        }
        else if (newHoeDirt && canPlantHere)
        {
            category = TillageCategory;
        }
        else if (!canPlantHere && (terrainChanged || newHoeDirt))
        {
            category = WildDiggingCategory;
        }
        else
        {
            category = EmptyDigCategory;
        }

        double staminaCost = Math.Round(
            Math.Max(0d, (double)__state.StaminaBefore - who.Stamina),
            2
        );
        List<HoeDiggingDropEventArgs> drops = CollectDrops(location, __state.DebrisCountBefore);
        HoeDiggingCompleted?.Invoke(
            null,
            new HoeDiggingEventArgs(
                category,
                __instance.UpgradeLevel,
                staminaCost,
                __state.ToolPower > 0,
                drops
            )
        );
    }

    /// <summary>枚举锄头蓄力最多可能影响到的地块范围。</summary>
    private static IEnumerable<Vector2> EnumerateSnapshotTiles(Vector2 originTile)
    {
        for (int offsetX = -SnapshotTileRadius; offsetX <= SnapshotTileRadius; offsetX++)
        {
            for (int offsetY = -SnapshotTileRadius; offsetY <= SnapshotTileRadius; offsetY++)
            {
                yield return new Vector2(originTile.X + offsetX, originTile.Y + offsetY);
            }
        }
    }

    /// <summary>判断对象是否为远古斑点或种子点。</summary>
    private static bool IsArtifactSpot(SObject obj)
    {
        return obj.QualifiedItemId is "(O)590" or "(O)SeedSpot";
    }

    /// <summary>收集本次锄头挖掘新增的物品掉落，并按物品与品质合并数量。</summary>
    private static List<HoeDiggingDropEventArgs> CollectDrops(
        GameLocation location,
        int debrisCountBefore
    )
    {
        List<HoeDiggingDropEventArgs> drops = new();
        Dictionary<(string ItemId, int Quality), int> dropIndexes = new();
        foreach (Debris debris in location.debris.Skip(debrisCountBefore))
        {
            Item? item = debris.item;
            string rawItemId = item?.QualifiedItemId ?? debris.itemId.Value;
            if (string.IsNullOrEmpty(rawItemId))
            {
                continue;
            }

            int quality = item?.Quality ?? debris.itemQuality;
            Item resolvedItem = item ?? ItemRegistry.Create(rawItemId, 1, quality);
            string itemId = resolvedItem.QualifiedItemId;
            int quantity = item?.Stack ?? 1;
            string itemName = item?.DisplayName ?? resolvedItem.DisplayName;
            if (string.IsNullOrEmpty(itemName))
            {
                itemName = itemId;
            }

            (string ItemId, int Quality) key = (itemId, quality);
            if (dropIndexes.TryGetValue(key, out int index))
            {
                HoeDiggingDropEventArgs existing = drops[index];
                drops[index] = new HoeDiggingDropEventArgs(
                    existing.ItemId,
                    existing.ItemName,
                    existing.Quantity + quantity,
                    existing.Quality
                );
            }
            else
            {
                dropIndexes[key] = drops.Count;
                drops.Add(new HoeDiggingDropEventArgs(itemId, itemName, quantity, quality));
            }
        }

        return drops;
    }

    /// <summary>一次锄头挖掘执行前的快照数据。</summary>
    private sealed class HoeDiggingSnapshot
    {
        public HoeDiggingSnapshot(
            float staminaBefore,
            int toolPower,
            Vector2 originTile,
            Dictionary<Vector2, SObject> objectsBefore,
            Dictionary<Vector2, TerrainFeature> featuresBefore,
            int debrisCountBefore
        )
        {
            StaminaBefore = staminaBefore;
            ToolPower = toolPower;
            OriginTile = originTile;
            ObjectsBefore = objectsBefore;
            FeaturesBefore = featuresBefore;
            DebrisCountBefore = debrisCountBefore;
        }

        public float StaminaBefore { get; }

        public int ToolPower { get; }

        public Vector2 OriginTile { get; }

        public Dictionary<Vector2, SObject> ObjectsBefore { get; }

        public Dictionary<Vector2, TerrainFeature> FeaturesBefore { get; }

        public int DebrisCountBefore { get; }
    }
}
