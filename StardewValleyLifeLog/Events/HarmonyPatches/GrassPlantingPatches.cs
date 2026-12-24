using HarmonyLib;
using StardewValley;
using StardewValleyLifeLog.Events.Models;
using SObject = StardewValley.Object;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 草籽种植事件补丁。SMAPI 未提供草籽种植事件，因此通过 Harmony 在 <see cref="SObject.placementAction"/> 执行前后获取草籽放置结果、物品信息与放置瓦片坐标。
/// </summary>
[HarmonyPatch(typeof(SObject), nameof(SObject.placementAction))]
internal static class GrassPlantingPatches
{
    private const string GrassStarterId = "(O)297";
    private const string BlueGrassStarterId = "(O)BlueGrassStarter";

    /// <summary>本地玩家成功放置草籽后触发。</summary>
    public static event EventHandler<GrassPlantingEventArgs>? GrassPlanted;

    /// <summary>在草籽放置前记录实际使用的草籽与目标瓦片坐标。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        SObject __instance,
        int x,
        int y,
        Farmer who,
        out GrassPlantingState? __state
    )
    {
        __state = null;
        if (
            !ReferenceEquals(who, Game1.player)
            || !IsGrassStarter(__instance.QualifiedItemId)
        )
        {
            return;
        }

        string itemId = __instance.QualifiedItemId;
        string itemName = string.IsNullOrEmpty(__instance.DisplayName)
            ? itemId
            : __instance.DisplayName;
        __state = new GrassPlantingState(itemId, itemName, x / 64, y / 64);
    }

    /// <summary>在草籽放置成功后触发 <see cref="GrassPlanted"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(bool __result, GrassPlantingState? __state)
    {
        if (__state is null || !__result)
        {
            return;
        }

        GrassPlanted?.Invoke(
            null,
            new GrassPlantingEventArgs(
                __state.ItemId,
                __state.ItemName,
                __state.TileX,
                __state.TileY
            )
        );
    }

    /// <summary>判断物品是否为普通草籽或蓝草籽。</summary>
    private static bool IsGrassStarter(string itemId)
    {
        return itemId == GrassStarterId || itemId == BlueGrassStarterId;
    }

    /// <summary>一次地面草籽放置执行前的快照数据。</summary>
    private sealed class GrassPlantingState
    {
        public GrassPlantingState(string itemId, string itemName, int tileX, int tileY)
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
