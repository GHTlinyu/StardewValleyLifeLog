using HarmonyLib;
using Microsoft.Xna.Framework;
using StardewValley;
using StardewValley.Tools;
using StardewValleyLifeLog.Events.Models;
using SObject = StardewValley.Object;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 挖矿事件补丁（矿石节点与巨石）。SMAPI 未提供矿石节点击碎结果与掉落事件，因此通过 Harmony 在 <see cref="Pickaxe.DoFunction"/> 执行前后对比目标矿石节点与掉落变化，获取实际击碎结果。
/// </summary>
[HarmonyPatch(typeof(Pickaxe), nameof(Pickaxe.DoFunction))]
internal static class MiningPickaxePatches
{
    internal const string CategoryStone = "stone";
    internal const string CategoryOre = "ore";
    internal const string CategoryCoal = "coal";
    internal const string CategoryGem = "gem";
    internal const string CategoryGeode = "geode";
    internal const string CategoryMystic = "mystic";
    internal const string CategoryBoulder = "boulder";

    /// <summary>本地玩家用镐子击碎矿石节点或清除巨石后触发。</summary>
    public static event EventHandler<OreMinedEventArgs>? OreMined;

    /// <summary>在镐子动作前记录目标矿石节点、镐子等级与掉落快照。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        GameLocation location,
        int x,
        int y,
        Farmer? who,
        Pickaxe __instance,
        out MiningPickaxeState? __state
    )
    {
        __state = null;
        if (
            location is null
            || who is null
            || !ReferenceEquals(who, Game1.player)
        )
        {
            return;
        }

        SObject? target = FindTargetObject(location, x, y, who, out Vector2 tile);
        if (target is null)
        {
            return;
        }

        bool isBreakableStone = target.IsBreakableStone();
        bool isBoulder = target.Name.Contains("Boulder");
        if (!isBreakableStone && !isBoulder)
        {
            return;
        }

        string stoneId = target.ItemId;
        if (string.IsNullOrEmpty(stoneId))
        {
            stoneId = target.Name;
        }

        string category;
        string stoneType;
        if (isBreakableStone)
        {
            (category, stoneType) = ClassifyStone(stoneId);
        }
        else
        {
            category = CategoryBoulder;
            stoneType = "巨石";
        }

        __state = new MiningPickaxeState(
            location,
            new DebrisSnapshot(location),
            tile,
            target,
            category,
            stoneId,
            stoneType,
            __instance.UpgradeLevel
        );
    }

    /// <summary>在目标矿石节点或巨石实际被清除后收集掉落并触发事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(MiningPickaxeState? __state)
    {
        if (__state is null)
        {
            return;
        }

        if (
            __state.Location.objects.TryGetValue(__state.Tile, out SObject? current)
            && ReferenceEquals(current, __state.TargetObject)
        )
        {
            return;
        }

        Dictionary<(string ItemId, int Quality), MiningProduct> products = new();
        __state.DebrisBefore.CollectInto(products);
        OreMined?.Invoke(
            null,
            CreateEventArgs(
                __state.Category,
                __state.StoneId,
                __state.StoneType,
                __state.PickaxeLevel,
                products
            )
        );
    }

    /// <summary>按游戏规则查找本次镐子动作命中的地面对象与对应瓦片。</summary>
    private static SObject? FindTargetObject(
        GameLocation location,
        int x,
        int y,
        Farmer who,
        out Vector2 tile
    )
    {
        int tileX = x / 64;
        int tileY = y / 64;
        tile = new Vector2(tileX, tileY);
        location.objects.TryGetValue(tile, out SObject? target);
        if (target is not null)
        {
            return target;
        }

        if (who.FacingDirection == 0 || who.FacingDirection == 2)
        {
            tileX = (x - 8) / 64;
            location.objects.TryGetValue(new Vector2(tileX, tileY), out target);
            if (target is null)
            {
                tileX = (x + 8) / 64;
                location.objects.TryGetValue(new Vector2(tileX, tileY), out target);
            }
        }
        else
        {
            tileY = (y + 8) / 64;
            location.objects.TryGetValue(new Vector2(tileX, tileY), out target);
            if (target is null)
            {
                tileY = (y - 8) / 64;
                location.objects.TryGetValue(new Vector2(tileX, tileY), out target);
            }
        }

        tile = new Vector2(tileX, tileY);
        return target;
    }

    /// <summary>根据矿石节点原始 ID 获取事件分类与中文名称。</summary>
    internal static (string Category, string StoneType) ClassifyStone(string stoneId)
    {
        return stoneId switch
        {
            "751" or "849" => (CategoryOre, "铜矿"),
            "290" or "850" => (CategoryOre, "铁矿"),
            "764" or "VolcanoGoldNode" => (CategoryOre, "金矿"),
            "765" => (CategoryOre, "铱矿"),
            "95" => (CategoryOre, "放射性矿"),
            "843" or "844" => (CategoryOre, "火山碎片矿"),
            "BasicCoalNode0"
            or "BasicCoalNode1"
            or "VolcanoCoalNode0"
            or "VolcanoCoalNode1" => (CategoryCoal, "煤矿"),
            "2" => (CategoryGem, "钻石矿"),
            "4" => (CategoryGem, "红宝石矿"),
            "6" => (CategoryGem, "翡翠矿"),
            "8" => (CategoryGem, "紫水晶矿"),
            "10" => (CategoryGem, "黄水晶矿"),
            "12" => (CategoryGem, "绿宝石矿"),
            "14" => (CategoryGem, "海蓝宝石矿"),
            "44" => (CategoryGem, "宝石矿"),
            "75" => (CategoryGeode, "晶洞矿"),
            "76" => (CategoryGeode, "冰封晶洞矿"),
            "77" => (CategoryGeode, "岩浆晶洞矿"),
            "819" => (CategoryGeode, "万象晶洞矿"),
            "46" => (CategoryMystic, "神秘石"),
            "25" => (CategoryStone, "贻贝石"),
            "816" or "817" => (CategoryStone, "化石矿"),
            "818" => (CategoryStone, "黏土矿"),
            "CalicoEggStone_0"
            or "CalicoEggStone_1"
            or "CalicoEggStone_2" => (CategoryStone, "卡利科蛋石"),
            _ => (CategoryStone, "石头"),
        };
    }

    /// <summary>把掉落集合转换为挖矿事件数据。</summary>
    internal static OreMinedEventArgs CreateEventArgs(
        string category,
        string stoneId,
        string stoneType,
        int pickaxeLevel,
        Dictionary<(string ItemId, int Quality), MiningProduct> products
    )
    {
        List<OreMinedDropEventArgs> drops = new();
        foreach (MiningProduct product in products.Values)
        {
            drops.Add(
                new OreMinedDropEventArgs(
                    product.ItemId,
                    product.ItemName,
                    product.Quantity,
                    product.Quality
                )
            );
        }

        return new OreMinedEventArgs(category, stoneId, stoneType, pickaxeLevel, drops);
    }

    /// <summary>收集当前地图自指定数量之后新增的全部物品掉落，按物品与品质合并数量。</summary>
    internal static void AddDebrisProducts(
        GameLocation location,
        int debrisCountBefore,
        Dictionary<(string ItemId, int Quality), MiningProduct> products
    )
    {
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

            AddProduct(products, itemId, itemName, quantity, quality);
        }
    }

    /// <summary>把同一物品与品质的掉落合并数量，不同物品或品质分别保存。</summary>
    internal static void AddProduct(
        Dictionary<(string ItemId, int Quality), MiningProduct> products,
        string itemId,
        string itemName,
        int quantity,
        int quality
    )
    {
        if (quantity <= 0 || string.IsNullOrEmpty(itemId))
        {
            return;
        }

        if (string.IsNullOrEmpty(itemName))
        {
            itemName = itemId;
        }

        (string ItemId, int Quality) key = (itemId, quality);
        if (products.TryGetValue(key, out MiningProduct? existing))
        {
            existing.Quantity += quantity;
        }
        else
        {
            products[key] = new MiningProduct(itemId, itemName, quantity, quality);
        }
    }

    /// <summary>记录一次镐子动作前后多个相关地图的掉落数量快照。</summary>
    internal sealed class DebrisSnapshot
    {
        private readonly List<(GameLocation Location, int DebrisCountBefore)> _entries = new();

        public DebrisSnapshot(GameLocation? location)
        {
            if (location is not null)
            {
                Add(location);
            }

            GameLocation? currentLocation = Game1.currentLocation;
            if (
                currentLocation is not null
                && (location is null || !ReferenceEquals(currentLocation, location))
            )
            {
                Add(currentLocation);
            }
        }

        /// <summary>把快照之后新增的全部掉落收集到指定集合。</summary>
        public void CollectInto(
            Dictionary<(string ItemId, int Quality), MiningProduct> products
        )
        {
            foreach ((GameLocation location, int debrisCountBefore) in _entries)
            {
                AddDebrisProducts(location, debrisCountBefore, products);
            }
        }

        private void Add(GameLocation location)
        {
            _entries.Add((location, location.debris.Count));
        }
    }

    /// <summary>挖矿过程中累计的产物。</summary>
    internal sealed class MiningProduct
    {
        public MiningProduct(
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

    /// <summary>一次镐子动作执行前的快照数据。</summary>
    private sealed class MiningPickaxeState
    {
        public MiningPickaxeState(
            GameLocation location,
            DebrisSnapshot debrisBefore,
            Vector2 tile,
            SObject targetObject,
            string category,
            string stoneId,
            string stoneType,
            int pickaxeLevel
        )
        {
            Location = location;
            DebrisBefore = debrisBefore;
            Tile = tile;
            TargetObject = targetObject;
            Category = category;
            StoneId = stoneId;
            StoneType = stoneType;
            PickaxeLevel = pickaxeLevel;
        }

        public GameLocation Location { get; }

        public DebrisSnapshot DebrisBefore { get; }

        public Vector2 Tile { get; }

        public SObject TargetObject { get; }

        public string Category { get; }

        public string StoneId { get; }

        public string StoneType { get; }

        public int PickaxeLevel { get; }
    }
}
