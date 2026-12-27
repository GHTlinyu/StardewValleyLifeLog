using StardewValley;
using StardewValley.GameData.FarmAnimals;

namespace StardewValleyLifeLog.Events.Utils;

/// <summary>
/// 家畜产物工具：提供地面家畜产物（过夜产物与松露）的物品判定。
/// </summary>
internal static class FarmAnimalProduceHelper
{
    private const string TruffleItemId = "(O)430";

    /// <summary>判断物品 ID 是否为松露。</summary>
    public static bool IsTruffle(string qualifiedItemId)
    {
        return string.Equals(qualifiedItemId, TruffleItemId, StringComparison.Ordinal);
    }

    /// <summary>判断物品 ID 是否为地面生成的家畜产物（过夜产物或松露）。</summary>
    public static bool IsGroundAnimalProduce(string qualifiedItemId)
    {
        return IsTruffle(qualifiedItemId) || IsDropOvernightProduct(qualifiedItemId);
    }

    /// <summary>判断物品 ID 是否为家畜过夜产出（DropOvernight）的产物。</summary>
    public static bool IsDropOvernightProduct(string qualifiedItemId)
    {
        if (string.IsNullOrEmpty(qualifiedItemId) || Game1.farmAnimalData is null)
        {
            return false;
        }

        foreach (FarmAnimalData data in Game1.farmAnimalData.Values)
        {
            if (data is null || data.HarvestType != FarmAnimalHarvestType.DropOvernight)
            {
                continue;
            }

            if (
                MatchesProduceList(data.ProduceItemIds, qualifiedItemId)
                || MatchesProduceList(data.DeluxeProduceItemIds, qualifiedItemId)
            )
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>判断产物列表是否包含指定物品 ID。</summary>
    private static bool MatchesProduceList(
        List<FarmAnimalProduce>? produceList,
        string qualifiedItemId
    )
    {
        if (produceList is null)
        {
            return false;
        }

        foreach (FarmAnimalProduce produce in produceList)
        {
            if (produce is null || string.IsNullOrWhiteSpace(produce.ItemId))
            {
                continue;
            }

            string produceQualifiedId =
                ItemRegistry.QualifyItemId(produce.ItemId) ?? ("(O)" + produce.ItemId);
            if (string.Equals(produceQualifiedId, qualifiedItemId, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }
}
