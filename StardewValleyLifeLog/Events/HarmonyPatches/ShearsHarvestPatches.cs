using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Tools;
using StardewValleyLifeLog.Events.Models;
using StardewValleyLifeLog.Events.Utils;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 家畜产物收集事件补丁（剪刀）。SMAPI 未提供使用工具收取家畜产物事件，因此通过 Harmony 在 <see cref="Shears.DoFunction"/> 执行前后对比本地玩家背包变化，记录实际收取的产物与来源动物。
/// </summary>
[HarmonyPatch(typeof(Shears), nameof(Shears.DoFunction))]
internal static class ShearsHarvestPatches
{
    /// <summary>单人游戏中本地玩家使用剪刀成功收取产物后触发。</summary>
    public static event EventHandler<AnimalProduceCollectedEventArgs>? AnimalProduceCollected;

    /// <summary>在剪刀处理前记录可收取的动物与背包快照。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        Shears __instance,
        Farmer? who,
        out ShearsHarvestState? __state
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

        FarmAnimal? animal = __instance.animal;
        if (animal is null || animal.currentProduce.Value is null)
        {
            return;
        }

        __state = new ShearsHarvestState(
            animal,
            ItemProductCollector.SnapshotInventory()
        );
    }

    /// <summary>在剪刀处理后收集实际收入背包的产物并触发事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(ShearsHarvestState? __state)
    {
        if (__state is null || Context.IsMultiplayer)
        {
            return;
        }

        foreach (
            AnimalProduceCollectedEventArgs eventArgs in CreateInventoryGainEvents(
                __state.Animal,
                __state.InventoryBefore
            )
        )
        {
            AnimalProduceCollected?.Invoke(null, eventArgs);
        }
    }

    /// <summary>根据动物信息与交互前后的背包快照创建实际获得产物的事件数据。</summary>
    private static List<AnimalProduceCollectedEventArgs> CreateInventoryGainEvents(
        FarmAnimal animal,
        Dictionary<(string ItemId, int Quality), ItemProductCollector.InventoryEntry> inventoryBefore
    )
    {
        List<AnimalProduceCollectedEventArgs> results = new();
        Dictionary<(string ItemId, int Quality), ItemProductCollector.HarvestProduct> products =
            new();
        ItemProductCollector.AddInventoryGains(inventoryBefore, products);
        if (products.Count == 0)
        {
            return results;
        }

        string animalTypeId = animal.type.Value;
        string animalTypeName = animal.displayType;
        if (string.IsNullOrWhiteSpace(animalTypeName))
        {
            animalTypeName = animalTypeId;
        }

        string animalName = animal.Name ?? string.Empty;
        string animalUniqueId = animal.myID.Value.ToString();
        foreach (ItemProductCollector.HarvestProduct product in products.Values)
        {
            if (product.Quantity <= 0)
            {
                continue;
            }

            results.Add(
                new AnimalProduceCollectedEventArgs(
                    product.ItemId,
                    product.ItemName,
                    product.Quantity,
                    product.Quality,
                    animalTypeId,
                    animalTypeName,
                    animalName,
                    animalUniqueId
                )
            );
        }

        return results;
    }

    /// <summary>一次剪刀收取处理前的动物与背包快照。</summary>
    private sealed class ShearsHarvestState
    {
        public ShearsHarvestState(
            FarmAnimal animal,
            Dictionary<(string ItemId, int Quality), ItemProductCollector.InventoryEntry> inventoryBefore
        )
        {
            Animal = animal;
            InventoryBefore = inventoryBefore;
        }

        public FarmAnimal Animal { get; }

        public Dictionary<(string ItemId, int Quality), ItemProductCollector.InventoryEntry> InventoryBefore { get; }
    }
}
