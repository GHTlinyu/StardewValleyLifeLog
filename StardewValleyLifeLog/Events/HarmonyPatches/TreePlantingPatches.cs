using HarmonyLib;
using StardewValley;
using StardewValleyLifeLog.Events.Models;
using SObject = StardewValley.Object;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 树苗种植事件补丁。SMAPI 未提供树苗种植事件，因此通过 Harmony 在 <see cref="SObject.placementAction"/> 执行前后获取树苗种植结果、物品信息与种植瓦片坐标。
/// </summary>
[HarmonyPatch(typeof(SObject), nameof(SObject.placementAction))]
internal static class TreePlantingPatches
{
    /// <summary>本地玩家成功种下树苗后触发。</summary>
    public static event EventHandler<TreePlantingEventArgs>? TreePlanted;

    /// <summary>在树苗种植前记录实际使用的树苗与目标瓦片坐标。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        SObject __instance,
        int x,
        int y,
        Farmer who,
        out TreePlantingState? __state
    )
    {
        __state = null;
        if (!ReferenceEquals(who, Game1.player) || !__instance.isSapling())
        {
            return;
        }

        string itemId = __instance.QualifiedItemId;
        if (string.IsNullOrEmpty(itemId))
        {
            return;
        }

        string itemName = string.IsNullOrEmpty(__instance.DisplayName)
            ? itemId
            : __instance.DisplayName;
        __state = new TreePlantingState(itemId, itemName, x / 64, y / 64);
    }

    /// <summary>在树苗种植成功后触发 <see cref="TreePlanted"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(bool __result, TreePlantingState? __state)
    {
        if (__state is null || !__result)
        {
            return;
        }

        TreePlanted?.Invoke(
            null,
            new TreePlantingEventArgs(
                __state.ItemId,
                __state.ItemName,
                false,
                __state.TileX,
                __state.TileY
            )
        );
    }

    /// <summary>一次地面树苗种植执行前的快照数据。</summary>
    private sealed class TreePlantingState
    {
        public TreePlantingState(string itemId, string itemName, int tileX, int tileY)
        {
            ItemId = itemId;
            ItemName = itemName;
            TileX = tileX;
            TileY = tileY;
        }

        public string ItemId { get; }

        public string ItemName { get; }

        public int TileX { get; }

        public int TileY { get; }
    }
}
