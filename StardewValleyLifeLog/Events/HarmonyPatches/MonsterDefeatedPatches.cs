using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Locations;
using StardewValley.Monsters;
using StardewValley.Tools;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 怪物击败事件补丁。SMAPI 未提供怪物击败及掉落事件，因此通过 Harmony 在 <see cref="GameLocation"/> 的 <c>onMonsterKilled</c> 执行前后记录本地玩家击败的怪物、武器、洞穴层数与实际掉落。
/// </summary>
[HarmonyPatch(typeof(GameLocation), "onMonsterKilled")]
internal static class MonsterDefeatedPatches
{
    internal const string CategoryCave = "cave";
    internal const string CategoryDungeon = "dungeon";
    internal const string CategoryOther = "other";

    [ThreadStatic]
    private static int _killCallDepth;

    [ThreadStatic]
    private static Stack<MonsterDefeatState>? _activeStates;

    /// <summary>单人游戏中本地玩家击败怪物后触发。</summary>
    public static event EventHandler<MonsterDefeatedEventArgs>? MonsterDefeated;

    /// <summary>在怪物击败处理前记录地点、怪物、武器与掉落快照。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        GameLocation __instance,
        Farmer who,
        Monster monster,
        bool killedByBomb,
        out MonsterDefeatState? __state
    )
    {
        __state = null;
        int depthBefore = _killCallDepth;
        _killCallDepth = depthBefore + 1;
        bool isRingEffectKill = killedByBomb && depthBefore > 0;
        if (
            Context.IsMultiplayer
            || (killedByBomb && !isRingEffectKill)
            || Game1.player is null
            || who is null
            || !ReferenceEquals(who, Game1.player)
            || monster is null
        )
        {
            return;
        }

        List<DebrisSnapshotEntry> debrisSnapshots = new();
        AddDebrisSnapshot(debrisSnapshots, __instance);
        AddDebrisSnapshot(debrisSnapshots, monster.currentLocation);
        AddDebrisSnapshot(debrisSnapshots, Game1.currentLocation);

        (string category, int? floorLevel) = GetLocationInfo(__instance);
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

        string? weapon = null;
        string? weaponId = null;
        int weaponLevel = 0;
        if (!isRingEffectKill)
        {
            Item? currentTool = who.CurrentTool;
            if (currentTool is MeleeWeapon meleeWeapon)
            {
                weaponId = meleeWeapon.QualifiedItemId;
                weapon = string.IsNullOrEmpty(meleeWeapon.DisplayName)
                    ? weaponId
                    : meleeWeapon.DisplayName;
                weaponLevel = meleeWeapon.getItemLevel();
            }
            else if (currentTool is Slingshot slingshot)
            {
                weaponId = slingshot.QualifiedItemId;
                weapon = string.IsNullOrEmpty(slingshot.DisplayName)
                    ? weaponId
                    : slingshot.DisplayName;
                weaponLevel = 0;
            }
        }

        if (string.IsNullOrEmpty(weaponId))
        {
            weaponId = null;
            weapon = null;
        }

        __state = new MonsterDefeatState(
            category,
            floorLevel,
            monsterId,
            monsterName,
            weapon,
            weaponId,
            weaponLevel,
            debrisSnapshots
        );
        (_activeStates ??= new Stack<MonsterDefeatState>()).Push(__state);
    }

    /// <summary>在怪物击败处理后收集实际掉落并触发 <see cref="MonsterDefeated"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(MonsterDefeatState? __state)
    {
        _killCallDepth = Math.Max(0, _killCallDepth - 1);
        if (__state is null)
        {
            return;
        }

        Stack<MonsterDefeatState>? activeStates = _activeStates;
        if (
            activeStates is not null
            && activeStates.Count > 0
            && ReferenceEquals(activeStates.Peek(), __state)
        )
        {
            activeStates.Pop();
        }

        MonsterDefeatState? parentState =
            activeStates is not null && activeStates.Count > 0
                ? activeStates.Peek()
                : null;
        if (parentState is not null)
        {
            foreach (DebrisSnapshotEntry snapshot in __state.DebrisSnapshots)
            {
                DebrisSnapshotEntry? parentSnapshot = parentState.DebrisSnapshots.FirstOrDefault(
                    entry => ReferenceEquals(entry.Location, snapshot.Location)
                );
                int endCount = snapshot.Location.debris.Count;
                if (parentSnapshot is not null && endCount > snapshot.DebrisCountBefore)
                {
                    parentSnapshot.ExcludedRanges.Add(
                        (snapshot.DebrisCountBefore, endCount)
                    );
                }
            }
        }

        Dictionary<
            (string ItemId, int Quality),
            MonsterDropProduct
        > products = new();
        foreach (DebrisSnapshotEntry snapshot in __state.DebrisSnapshots)
        {
            AddDebrisProducts(snapshot, products);
        }

        List<MonsterDefeatedDropEventArgs> drops = new();
        foreach (MonsterDropProduct product in products.Values)
        {
            drops.Add(
                new MonsterDefeatedDropEventArgs(
                    product.ItemId,
                    product.ItemName,
                    product.Quantity,
                    product.Quality
                )
            );
        }

        MonsterDefeated?.Invoke(
            null,
            new MonsterDefeatedEventArgs(
                __state.Category,
                __state.MonsterId,
                __state.MonsterName,
                __state.FloorLevel,
                __state.Weapon,
                __state.WeaponId,
                __state.WeaponLevel,
                drops
            )
        );
    }

    /// <summary>获取地点分类与洞穴层数。</summary>
    internal static int? GetFloorLevel(GameLocation? location)
    {
        return location is null ? null : GetLocationInfo(location).FloorLevel;
    }

    /// <summary>获取地点分类与洞穴层数。</summary>
    private static (string Category, int? FloorLevel) GetLocationInfo(GameLocation location)
    {
        if (location is MineShaft mineShaft)
        {
            int floorLevel;
            if (mineShaft.mineLevel == MineShaft.quarryMineShaft)
            {
                floorLevel = 1;
            }
            else if (mineShaft.mineLevel >= 121)
            {
                floorLevel = mineShaft.mineLevel - 120;
            }
            else
            {
                floorLevel = mineShaft.mineLevel;
            }

            return (CategoryCave, floorLevel);
        }

        if (location is VolcanoDungeon volcanoDungeon)
        {
            int level = volcanoDungeon.level.Value;
            return (CategoryDungeon, level > 0 ? level : null);
        }

        return (CategoryOther, null);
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

    /// <summary>收集本次新增掉落，按物品 ID 与品质合并数量。</summary>
    private static void AddDebrisProducts(
        DebrisSnapshotEntry snapshot,
        Dictionary<(string ItemId, int Quality), MonsterDropProduct> products
    )
    {
        GameLocation location = snapshot.Location;
        int debrisCountBefore = snapshot.DebrisCountBefore;
        for (int index = debrisCountBefore; index < location.debris.Count; index++)
        {
            if (snapshot.IsExcluded(index))
            {
                continue;
            }

            Debris debris = location.debris[index];
            Item? item = debris.item;
            string rawItemId = item?.QualifiedItemId ?? debris.itemId.Value;
            if (string.IsNullOrEmpty(rawItemId))
            {
                continue;
            }

            int quality = item?.Quality ?? debris.itemQuality;
            string qualifiedItemId = rawItemId;
            if (item is null && !ItemRegistry.IsQualifiedItemId(rawItemId))
            {
                qualifiedItemId =
                    ItemRegistry.QualifyItemId(rawItemId) ?? ("(O)" + rawItemId);
            }

            Item resolvedItem = item ?? ItemRegistry.Create(qualifiedItemId, 1, quality);
            string itemId = resolvedItem.QualifiedItemId;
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

            (string ItemId, int Quality) key = (itemId, quality);
            if (products.TryGetValue(key, out MonsterDropProduct? existing))
            {
                existing.Quantity += quantity;
            }
            else
            {
                products[key] = new MonsterDropProduct(
                    itemId,
                    itemName,
                    quantity,
                    quality
                );
            }
        }
    }

    /// <summary>一次怪物击败执行前的状态快照。</summary>
    private sealed class MonsterDefeatState
    {
        public MonsterDefeatState(
            string category,
            int? floorLevel,
            string monsterId,
            string monsterName,
            string? weapon,
            string? weaponId,
            int weaponLevel,
            List<DebrisSnapshotEntry> debrisSnapshots
        )
        {
            Category = category;
            FloorLevel = floorLevel;
            MonsterId = monsterId;
            MonsterName = monsterName;
            Weapon = weapon;
            WeaponId = weaponId;
            WeaponLevel = weaponLevel;
            DebrisSnapshots = debrisSnapshots;
        }

        public string Category { get; }

        public int? FloorLevel { get; }

        public string MonsterId { get; }

        public string MonsterName { get; }

        public string? Weapon { get; }

        public string? WeaponId { get; }

        public int WeaponLevel { get; }

        public List<DebrisSnapshotEntry> DebrisSnapshots { get; }
    }

    /// <summary>单个地点的掉落数量快照。</summary>
    private sealed class DebrisSnapshotEntry
    {
        public DebrisSnapshotEntry(GameLocation location, int debrisCountBefore)
        {
            Location = location;
            DebrisCountBefore = debrisCountBefore;
        }

        public GameLocation Location { get; }

        public int DebrisCountBefore { get; }

        public List<(int Start, int End)> ExcludedRanges { get; } = new();

        public bool IsExcluded(int index)
        {
            foreach ((int start, int end) in ExcludedRanges)
            {
                if (index >= start && index < end)
                {
                    return true;
                }
            }

            return false;
        }
    }

    /// <summary>一次怪物击败中合并后的掉落产品。</summary>
    private sealed class MonsterDropProduct
    {
        public MonsterDropProduct(
            string itemId,
            string itemName,
            int quantity,
            int quality
        )
        {
            ItemId = itemId;
            ItemName = itemName;
            Quantity = quantity;
            Quality = quality;
        }

        public string ItemId { get; }

        public string ItemName { get; }

        public int Quantity { get; set; }

        public int Quality { get; }
    }
}
