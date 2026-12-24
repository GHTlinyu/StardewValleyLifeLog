using System.Runtime.CompilerServices;
using HarmonyLib;
using StardewValley;
using StardewValley.TerrainFeatures;
using StardewValley.Tools;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 伐木事件补丁（野生树）。SMAPI 未提供野生树砍伐结果与掉落事件，因此通过 Harmony 在 <see cref="Tree.performToolAction"/> 执行前后收集斧头砍伐产生的全部掉落，并区分树、树桩、树苗与苔藓。
/// </summary>
[HarmonyPatch(typeof(Tree), nameof(Tree.performToolAction))]
internal static class TreeChopPatches
{
    internal const string CategoryTree = "tree";
    internal const string CategoryStump = "stump";
    internal const string CategorySapling = "sapling";
    internal const string CategoryFruitTree = "fruit_tree";
    internal const string CategoryLog = "log";
    internal const string CategoryMoss = "moss";
    internal const string CategoryTwig = "twig";

    internal const string MossItemId = "(O)Moss";
    internal const string TwigTreeType = "树枝";
    internal const string LargeStumpTreeType = "大树桩";
    internal const string LargeLogTreeType = "大型原木";
    internal const int LargeStumpIndex = 600;
    internal const int LargeLogIndex = 602;
    internal const int WildTreeMatureGrowthStage = 5;
    internal const int FruitTreeMatureGrowthStage = 4;

    private static readonly ConditionalWeakTable<Tree, TreeChopSession> TreeSessions = new();
    private static readonly ConditionalWeakTable<
        FruitTree,
        TreeChopSession
    > FruitTreeSessions = new();
    private static readonly ConditionalWeakTable<
        ResourceClump,
        TreeChopSession
    > ResourceClumpSessions = new();

    /// <summary>本地玩家用斧头砍伐野生树后触发。</summary>
    public static event EventHandler<TreeChoppedEventArgs>? TreeChopped;

    /// <summary>在斧头砍伐前记录掉落快照与野生树状态。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        Tree __instance,
        Tool? t,
        int explosion,
        out TreeChopState? __state
    )
    {
        __state = null;
        if (
            explosion > 0
            || t is not Axe
            || __instance.falling.Value
            || __instance.tapped.Value
            || __instance.health.Value <= -99f
        )
        {
            return;
        }

        Farmer? farmer = t.getLastFarmerToUse();
        if (!ReferenceEquals(farmer, Game1.player))
        {
            return;
        }

        GameLocation? location = __instance.Location ?? Game1.currentLocation;
        if (location is null)
        {
            return;
        }

        __state = new TreeChopState(
            new DebrisSnapshot(location),
            __instance.treeType.Value,
            __instance.growthStage.Value,
            __instance.stump.Value,
            __instance.hasMoss.Value
        );
    }

    /// <summary>在斧头砍伐后收集掉落，并按本次实际结果触发苔藓、树苗或树桩事件；成熟树砍倒由 <see cref="TreeFallPatches"/> 在倒下结束时触发。</summary>
    [HarmonyPostfix]
    private static void Postfix(Tree __instance, bool __result, TreeChopState? __state)
    {
        if (__state is null)
        {
            return;
        }

        Dictionary<(string ItemId, int Quality), TreeChopProduct> callProducts = new();
        __state.DebrisBefore.CollectInto(callProducts);
        TreeChopSession session = TreeSessions.GetValue(
            __instance,
            _ => new TreeChopSession()
        );
        string treeTypeName = GetWildTreeTypeName(__state.TreeTypeId);
        List<TreeChoppedEventArgs> eventArgsList = new();

        bool mossRemoved = __state.HasMossBefore && !__instance.hasMoss.Value;
        if (mossRemoved)
        {
            Dictionary<(string ItemId, int Quality), TreeChopProduct> mossProducts = new();
            foreach (
                KeyValuePair<(string ItemId, int Quality), TreeChopProduct> pair in callProducts
            )
            {
                if (string.Equals(pair.Key.ItemId, MossItemId, StringComparison.Ordinal))
                {
                    AddProduct(
                        mossProducts,
                        pair.Value.ItemId,
                        pair.Value.ItemName,
                        pair.Value.Quantity,
                        pair.Value.Quality
                    );
                }
                else
                {
                    AddProduct(
                        session.Products,
                        pair.Value.ItemId,
                        pair.Value.ItemName,
                        pair.Value.Quantity,
                        pair.Value.Quality
                    );
                }
            }

            if (mossProducts.Count > 0)
            {
                eventArgsList.Add(CreateEventArgs(CategoryMoss, treeTypeName, mossProducts));
            }
        }
        else
        {
            foreach (
                KeyValuePair<(string ItemId, int Quality), TreeChopProduct> pair in callProducts
            )
            {
                AddProduct(
                    session.Products,
                    pair.Value.ItemId,
                    pair.Value.ItemName,
                    pair.Value.Quantity,
                    pair.Value.Quality
                );
            }
        }

        bool saplingDestroyed =
            __state.GrowthStageBefore < WildTreeMatureGrowthStage && __result;
        bool stumpRemoved =
            __state.StumpBefore && (__result || __instance.health.Value <= -99f);
        if (saplingDestroyed)
        {
            eventArgsList.Add(CreateEventArgs(CategorySapling, treeTypeName, session.Products));
            TreeSessions.Remove(__instance);
        }
        else if (stumpRemoved)
        {
            eventArgsList.Add(CreateEventArgs(CategoryStump, treeTypeName, session.Products));
            TreeSessions.Remove(__instance);
        }
        else if (!__state.StumpBefore && __instance.stump.Value && __instance.falling.Value)
        {
            session.IsFellingStarted = true;
        }

        foreach (TreeChoppedEventArgs eventArgs in eventArgsList)
        {
            TreeChopped?.Invoke(null, eventArgs);
        }
    }

    /// <summary>收集当前地图自指定数量之后新增的全部物品掉落，按物品与品质合并数量。</summary>
    internal static void AddDebrisProducts(
        GameLocation location,
        int debrisCountBefore,
        Dictionary<(string ItemId, int Quality), TreeChopProduct> products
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
        Dictionary<(string ItemId, int Quality), TreeChopProduct> products,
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
        if (products.TryGetValue(key, out TreeChopProduct? existing))
        {
            existing.Quantity += quantity;
        }
        else
        {
            products[key] = new TreeChopProduct(itemId, itemName, quantity, quality);
        }
    }

    /// <summary>把掉落集合转换为伐木事件数据。</summary>
    internal static TreeChoppedEventArgs CreateEventArgs(
        string category,
        string treeType,
        Dictionary<(string ItemId, int Quality), TreeChopProduct> products
    )
    {
        List<TreeChoppedDropEventArgs> drops = new();
        foreach (TreeChopProduct product in products.Values)
        {
            drops.Add(
                new TreeChoppedDropEventArgs(
                    product.ItemId,
                    product.ItemName,
                    product.Quantity,
                    product.Quality
                )
            );
        }

        return new TreeChoppedEventArgs(category, treeType, drops);
    }

    /// <summary>获取野生树类型中文名称。</summary>
    internal static string GetWildTreeTypeName(string? treeTypeId)
    {
        return treeTypeId switch
        {
            "1" => "橡树",
            "2" => "枫树",
            "3" => "松树",
            "6" => "棕榈树",
            "7" => "蘑菇树",
            "8" => "桃花心木树",
            "9" => "神秘树",
            "10" => "绿雨橡树",
            "11" => "绿雨枫树",
            _ => string.IsNullOrEmpty(treeTypeId) ? "未知树木" : treeTypeId,
        };
    }

    /// <summary>获取果树类型中文名称。</summary>
    internal static string GetFruitTreeTypeName(FruitTree tree)
    {
        string? displayName = tree.GetDisplayName();
        if (!string.IsNullOrEmpty(displayName))
        {
            return displayName;
        }

        string? treeId = tree.treeId.Value;
        return string.IsNullOrEmpty(treeId) ? "未知果树" : treeId;
    }

    /// <summary>获取或创建野生树本次砍伐期间的掉落累计会话。</summary>
    internal static TreeChopSession GetTreeSession(Tree tree)
    {
        return TreeSessions.GetValue(tree, _ => new TreeChopSession());
    }

    /// <summary>尝试获取野生树当前累计的砍伐会话。</summary>
    internal static TreeChopSession? GetExistingTreeSession(Tree tree)
    {
        return TreeSessions.TryGetValue(tree, out TreeChopSession? session) ? session : null;
    }

    /// <summary>移除野生树累计的砍伐会话。</summary>
    internal static void RemoveTreeSession(Tree tree)
    {
        TreeSessions.Remove(tree);
    }

    /// <summary>获取或创建果树本次砍伐期间的掉落累计会话。</summary>
    internal static TreeChopSession GetFruitTreeSession(FruitTree tree)
    {
        return FruitTreeSessions.GetValue(tree, _ => new TreeChopSession());
    }

    /// <summary>尝试获取果树当前累计的砍伐会话。</summary>
    internal static TreeChopSession? GetExistingFruitTreeSession(FruitTree tree)
    {
        return FruitTreeSessions.TryGetValue(tree, out TreeChopSession? session)
            ? session
            : null;
    }

    /// <summary>移除果树累计的砍伐会话。</summary>
    internal static void RemoveFruitTreeSession(FruitTree tree)
    {
        FruitTreeSessions.Remove(tree);
    }

    /// <summary>获取或创建资源块本次砍伐期间的掉落累计会话。</summary>
    internal static TreeChopSession GetResourceClumpSession(ResourceClump clump)
    {
        return ResourceClumpSessions.GetValue(clump, _ => new TreeChopSession());
    }

    /// <summary>移除资源块累计的砍伐会话。</summary>
    internal static void RemoveResourceClumpSession(ResourceClump clump)
    {
        ResourceClumpSessions.Remove(clump);
    }

    /// <summary>记录一次斧头操作前后多个相关地图的掉落数量快照。</summary>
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
            Dictionary<(string ItemId, int Quality), TreeChopProduct> products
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

    /// <summary>伐木过程中累计的产物。</summary>
    internal sealed class TreeChopProduct
    {
        public TreeChopProduct(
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

    /// <summary>一次砍伐操作期间累计的掉落与砍倒状态。</summary>
    internal sealed class TreeChopSession
    {
        public Dictionary<(string ItemId, int Quality), TreeChopProduct> Products { get; } =
            new();

        public bool IsFellingStarted { get; set; }
    }

    /// <summary>一次野生树斧头砍伐执行前的快照数据。</summary>
    private sealed class TreeChopState
    {
        public TreeChopState(
            DebrisSnapshot debrisBefore,
            string treeTypeId,
            int growthStageBefore,
            bool stumpBefore,
            bool hasMossBefore
        )
        {
            DebrisBefore = debrisBefore;
            TreeTypeId = treeTypeId;
            GrowthStageBefore = growthStageBefore;
            StumpBefore = stumpBefore;
            HasMossBefore = hasMossBefore;
        }

        public DebrisSnapshot DebrisBefore { get; }

        public string TreeTypeId { get; }

        public int GrowthStageBefore { get; }

        public bool StumpBefore { get; }

        public bool HasMossBefore { get; }
    }
}
