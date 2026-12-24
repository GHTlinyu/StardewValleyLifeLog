using HarmonyLib;
using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Monsters;
using StardewValley.TerrainFeatures;
using StardewValleyLifeLog.Events.Models;
using SObject = StardewValley.Object;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 炸弹爆炸事件补丁。SMAPI 未提供玩家炸弹爆炸事件，因此通过 Harmony 在 <see cref="GameLocation.explode"/> 执行前后对比地点物体、地形、怪物与掉落快照，记录本地玩家放置的炸弹实际爆炸结果。
/// </summary>
[HarmonyPatch(typeof(GameLocation), nameof(GameLocation.explode))]
internal static class BombExplosionPatches
{
    /// <summary>单人游戏中本地玩家放置的炸弹实际爆炸后触发。</summary>
    public static event EventHandler<BombExplodedEventArgs>? BombExploded;

    /// <summary>在爆炸处理前识别炸弹类型并记录物体、地形、怪物与掉落快照。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        GameLocation __instance,
        int radius,
        Farmer? who,
        out BombExplosionState? __state
    )
    {
        __state = null;
        if (
            Context.IsMultiplayer
            || Game1.player is null
            || who is null
            || !ReferenceEquals(who, Game1.player)
        )
        {
            return;
        }

        if (
            !TryGetBombInfo(radius, out string category, out string bombId, out string bombName)
        )
        {
            return;
        }

        List<ObjectSnapshot> objectsBefore = new();
        foreach (KeyValuePair<Vector2, SObject> pair in __instance.objects.Pairs)
        {
            SObject obj = pair.Value;
            if (obj is null)
            {
                continue;
            }

            (string targetId, string targetName) = GetObjectIdentity(obj);
            objectsBefore.Add(
                new ObjectSnapshot(pair.Key, obj, targetId, targetName)
            );
        }

        List<TerrainSnapshot> terrainBefore = new();
        foreach (
            KeyValuePair<Vector2, TerrainFeature> pair in __instance.terrainFeatures.Pairs
        )
        {
            TerrainFeature feature = pair.Value;
            if (feature is null)
            {
                continue;
            }

            if (feature is HoeDirt hoeDirt && hoeDirt.crop is not null)
            {
                (string? cropId, string? cropName) = GetCropIdentity(hoeDirt.crop);
                if (!string.IsNullOrEmpty(cropId))
                {
                    terrainBefore.Add(
                        new TerrainSnapshot(
                            pair.Key,
                            TerrainKind.Crop,
                            feature,
                            hoeDirt.crop,
                            cropId,
                            string.IsNullOrEmpty(cropName) ? cropId : cropName
                        )
                    );
                }
            }
            else if (feature is Tree tree)
            {
                string treeTypeName = TreeChopPatches.GetWildTreeTypeName(tree.treeType.Value);
                terrainBefore.Add(
                    new TerrainSnapshot(
                        pair.Key,
                        TerrainKind.Tree,
                        feature,
                        null,
                        treeTypeName,
                        treeTypeName
                    )
                );
            }
            else if (feature is FruitTree fruitTree)
            {
                string treeTypeName = TreeChopPatches.GetFruitTreeTypeName(fruitTree);
                terrainBefore.Add(
                    new TerrainSnapshot(
                        pair.Key,
                        TerrainKind.FruitTree,
                        feature,
                        null,
                        treeTypeName,
                        treeTypeName
                    )
                );
            }
            else if (feature is Grass)
            {
                terrainBefore.Add(
                    new TerrainSnapshot(
                        pair.Key,
                        TerrainKind.Grass,
                        feature,
                        null,
                        "Grass",
                        "草"
                    )
                );
            }
        }

        List<MonsterSnapshot> monstersBefore = new();
        foreach (NPC npc in __instance.characters)
        {
            if (npc is not Monster monster || monster.Health <= 0)
            {
                continue;
            }

            string monsterId = monster.Name;
            string monsterName = monster.displayName;
            if (string.IsNullOrEmpty(monsterName))
            {
                monsterName = Monster.GetDisplayName(monsterId);
            }

            if (string.IsNullOrEmpty(monsterName))
            {
                monsterName = monsterId;
            }

            monstersBefore.Add(new MonsterSnapshot(monster, monsterId, monsterName));
        }

        List<DebrisSnapshotEntry> debrisSnapshots = new();
        AddDebrisSnapshot(debrisSnapshots, __instance);
        AddDebrisSnapshot(debrisSnapshots, Game1.currentLocation);
        AddDebrisSnapshot(debrisSnapshots, Game1.player.currentLocation);

        __state = new BombExplosionState(
            category,
            bombId,
            bombName,
            radius,
            objectsBefore,
            terrainBefore,
            monstersBefore,
            debrisSnapshots
        );
    }

    /// <summary>在爆炸处理后对比快照，收集被摧毁物与实际掉落并触发事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(GameLocation __instance, BombExplosionState? __state)
    {
        if (__state is null || Context.IsMultiplayer)
        {
            return;
        }

        Dictionary<(string TargetType, string TargetId), DestroyedProduct> destroyed = new();
        foreach (ObjectSnapshot snapshot in __state.ObjectsBefore)
        {
            if (
                __instance.objects.TryGetValue(snapshot.Tile, out SObject? current)
                && ReferenceEquals(current, snapshot.Object)
            )
            {
                continue;
            }

            AddDestroyedProduct(
                destroyed,
                "object",
                snapshot.TargetId,
                snapshot.TargetName,
                1
            );
        }

        foreach (TerrainSnapshot snapshot in __state.TerrainBefore)
        {
            bool stillPresent = __instance.terrainFeatures.TryGetValue(
                snapshot.Tile,
                out TerrainFeature? currentFeature
            );
            if (snapshot.Kind == TerrainKind.Crop)
            {
                if (
                    stillPresent
                    && currentFeature is HoeDirt currentHoeDirt
                    && ReferenceEquals(currentHoeDirt.crop, snapshot.Crop)
                )
                {
                    continue;
                }

                AddDestroyedProduct(destroyed, "crop", snapshot.TargetId, snapshot.TargetName, 1);
                continue;
            }

            if (stillPresent && ReferenceEquals(currentFeature, snapshot.Feature))
            {
                continue;
            }

            string targetType = snapshot.Kind switch
            {
                TerrainKind.Tree => "tree",
                TerrainKind.FruitTree => "fruit_tree",
                TerrainKind.Grass => "grass",
                _ => string.Empty,
            };
            if (string.IsNullOrEmpty(targetType))
            {
                continue;
            }

            AddDestroyedProduct(
                destroyed,
                targetType,
                snapshot.TargetId,
                snapshot.TargetName,
                1
            );
        }

        foreach (MonsterSnapshot snapshot in __state.MonstersBefore)
        {
            bool removed = !__instance.characters.Contains(snapshot.Monster);
            bool dead = snapshot.Monster.Health <= 0;
            if (!removed && !dead)
            {
                continue;
            }

            AddDestroyedProduct(
                destroyed,
                "monster",
                snapshot.MonsterId,
                snapshot.MonsterName,
                1
            );
        }

        Dictionary<string, BombDropProduct> drops = new(StringComparer.Ordinal);
        foreach (DebrisSnapshotEntry snapshot in __state.DebrisSnapshots)
        {
            AddDebrisDrops(snapshot, drops);
        }

        List<BombDestroyedObjectEventArgs> destroyedArgs = new();
        foreach (DestroyedProduct product in destroyed.Values)
        {
            destroyedArgs.Add(
                new BombDestroyedObjectEventArgs(
                    product.TargetType,
                    product.TargetId,
                    product.TargetName,
                    product.Quantity
                )
            );
        }

        List<BombDropEventArgs> dropArgs = new();
        foreach (BombDropProduct product in drops.Values)
        {
            dropArgs.Add(
                new BombDropEventArgs(product.ItemId, product.ItemName, product.Quantity)
            );
        }

        BombExploded?.Invoke(
            null,
            new BombExplodedEventArgs(
                __state.Category,
                __state.BombId,
                __state.BombName,
                __state.Radius,
                destroyedArgs,
                dropArgs
            )
        );
    }

    /// <summary>按爆炸半径识别玩家放置的炸弹类型与物品信息。</summary>
    private static bool TryGetBombInfo(
        int radius,
        out string category,
        out string bombId,
        out string bombName
    )
    {
        switch (radius)
        {
            case 3:
                category = "cherry_bomb";
                bombId = "(O)286";
                break;
            case 5:
                category = "bomb";
                bombId = "(O)287";
                break;
            case 7:
                category = "mega_bomb";
                bombId = "(O)288";
                break;
            default:
                category = string.Empty;
                bombId = string.Empty;
                bombName = string.Empty;
                return false;
        }

        Item bombItem = ItemRegistry.Create(bombId, 1);
        bombName = string.IsNullOrEmpty(bombItem.DisplayName)
            ? bombId
            : bombItem.DisplayName;
        return true;
    }

    /// <summary>获取地面物体的标识与显示名称。</summary>
    private static (string TargetId, string TargetName) GetObjectIdentity(SObject obj)
    {
        string targetId = obj.QualifiedItemId;
        if (string.IsNullOrEmpty(targetId))
        {
            targetId = obj.ItemId;
        }

        if (string.IsNullOrEmpty(targetId))
        {
            targetId = obj.Name ?? string.Empty;
        }

        string targetName = obj.DisplayName;
        if (string.IsNullOrWhiteSpace(targetName))
        {
            targetName = obj.Name ?? targetId;
        }

        if (string.IsNullOrWhiteSpace(targetName))
        {
            targetName = targetId;
        }

        return (targetId, targetName);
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

    /// <summary>按类型与标识合并被摧毁物数量。</summary>
    private static void AddDestroyedProduct(
        Dictionary<(string TargetType, string TargetId), DestroyedProduct> destroyed,
        string targetType,
        string targetId,
        string targetName,
        int quantity
    )
    {
        if (string.IsNullOrWhiteSpace(targetId) || quantity <= 0)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(targetName))
        {
            targetName = targetId;
        }

        (string TargetType, string TargetId) key = (targetType, targetId);
        if (destroyed.TryGetValue(key, out DestroyedProduct? existing))
        {
            existing.Quantity += quantity;
        }
        else
        {
            destroyed[key] = new DestroyedProduct(
                targetType,
                targetId,
                targetName,
                quantity
            );
        }
    }

    /// <summary>记录指定地点的当前掉落数量；同一地点只记录一次。</summary>
    private static void AddDebrisSnapshot(
        List<DebrisSnapshotEntry> snapshots,
        GameLocation? location
    )
    {
        if (location is null)
        {
            return;
        }

        if (snapshots.Any(snapshot => ReferenceEquals(snapshot.Location, location)))
        {
            return;
        }

        snapshots.Add(new DebrisSnapshotEntry(location, location.debris.Count));
    }

    /// <summary>收集爆炸期间新增的实际物品掉落，并按物品 ID 合并数量。</summary>
    private static void AddDebrisDrops(
        DebrisSnapshotEntry snapshot,
        Dictionary<string, BombDropProduct> drops
    )
    {
        GameLocation location = snapshot.Location;
        for (int index = snapshot.DebrisCountBefore; index < location.debris.Count; index++)
        {
            Debris debris = location.debris[index];
            Item? item = debris.item;
            string rawItemId = item?.QualifiedItemId ?? debris.itemId.Value;
            if (string.IsNullOrEmpty(rawItemId))
            {
                continue;
            }

            string qualifiedItemId = rawItemId;
            if (item is null && !ItemRegistry.IsQualifiedItemId(rawItemId))
            {
                qualifiedItemId =
                    ItemRegistry.QualifyItemId(rawItemId) ?? ("(O)" + rawItemId);
            }

            Item resolvedItem = item ?? ItemRegistry.Create(qualifiedItemId, 1);
            string itemId = resolvedItem.QualifiedItemId;
            if (string.IsNullOrEmpty(itemId))
            {
                itemId = qualifiedItemId;
            }

            if (string.IsNullOrEmpty(itemId))
            {
                continue;
            }

            int quantity = item?.Stack ?? debris.Chunks.Count;
            if (quantity <= 0)
            {
                continue;
            }

            string itemName = item?.DisplayName ?? string.Empty;
            if (string.IsNullOrEmpty(itemName))
            {
                itemName = resolvedItem.DisplayName;
            }

            if (string.IsNullOrEmpty(itemName))
            {
                itemName = itemId;
            }

            if (drops.TryGetValue(itemId, out BombDropProduct? existing))
            {
                existing.Quantity += quantity;
            }
            else
            {
                drops[itemId] = new BombDropProduct(itemId, itemName, quantity);
            }
        }
    }

    private enum TerrainKind
    {
        Crop,
        Tree,
        FruitTree,
        Grass,
    }

    private sealed class ObjectSnapshot
    {
        public ObjectSnapshot(
            Vector2 tile,
            SObject obj,
            string targetId,
            string targetName
        )
        {
            Tile = tile;
            Object = obj;
            TargetId = targetId;
            TargetName = targetName;
        }

        public Vector2 Tile { get; }

        public SObject Object { get; }

        public string TargetId { get; }

        public string TargetName { get; }
    }

    private sealed class TerrainSnapshot
    {
        public TerrainSnapshot(
            Vector2 tile,
            TerrainKind kind,
            TerrainFeature feature,
            Crop? crop,
            string targetId,
            string targetName
        )
        {
            Tile = tile;
            Kind = kind;
            Feature = feature;
            Crop = crop;
            TargetId = targetId;
            TargetName = targetName;
        }

        public Vector2 Tile { get; }

        public TerrainKind Kind { get; }

        public TerrainFeature Feature { get; }

        public Crop? Crop { get; }

        public string TargetId { get; }

        public string TargetName { get; }
    }

    private sealed class MonsterSnapshot
    {
        public MonsterSnapshot(Monster monster, string monsterId, string monsterName)
        {
            Monster = monster;
            MonsterId = monsterId;
            MonsterName = monsterName;
        }

        public Monster Monster { get; }

        public string MonsterId { get; }

        public string MonsterName { get; }
    }

    private sealed class DebrisSnapshotEntry
    {
        public DebrisSnapshotEntry(GameLocation location, int debrisCountBefore)
        {
            Location = location;
            DebrisCountBefore = debrisCountBefore;
        }

        public GameLocation Location { get; }

        public int DebrisCountBefore { get; }
    }

    private sealed class DestroyedProduct
    {
        public DestroyedProduct(
            string targetType,
            string targetId,
            string targetName,
            int quantity
        )
        {
            TargetType = targetType;
            TargetId = targetId;
            TargetName = targetName;
            Quantity = quantity;
        }

        public string TargetType { get; }

        public string TargetId { get; }

        public string TargetName { get; }

        public int Quantity { get; set; }
    }

    private sealed class BombDropProduct
    {
        public BombDropProduct(string itemId, string itemName, int quantity)
        {
            ItemId = itemId;
            ItemName = itemName;
            Quantity = quantity;
        }

        public string ItemId { get; }

        public string ItemName { get; }

        public int Quantity { get; set; }
    }

    private sealed class BombExplosionState
    {
        public BombExplosionState(
            string category,
            string bombId,
            string bombName,
            int radius,
            List<ObjectSnapshot> objectsBefore,
            List<TerrainSnapshot> terrainBefore,
            List<MonsterSnapshot> monstersBefore,
            List<DebrisSnapshotEntry> debrisSnapshots
        )
        {
            Category = category;
            BombId = bombId;
            BombName = bombName;
            Radius = radius;
            ObjectsBefore = objectsBefore;
            TerrainBefore = terrainBefore;
            MonstersBefore = monstersBefore;
            DebrisSnapshots = debrisSnapshots;
        }

        public string Category { get; }

        public string BombId { get; }

        public string BombName { get; }

        public int Radius { get; }

        public List<ObjectSnapshot> ObjectsBefore { get; }

        public List<TerrainSnapshot> TerrainBefore { get; }

        public List<MonsterSnapshot> MonstersBefore { get; }

        public List<DebrisSnapshotEntry> DebrisSnapshots { get; }
    }
}
