using HarmonyLib;
using StardewValley;
using StardewValley.Objects;
using StardewValleyLifeLog.Events.Models;
using SObject = StardewValley.Object;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 花盆树苗种植事件补丁。SMAPI 未提供花盆种植事件，因此通过 Harmony 在 <see cref="IndoorPot.performObjectDropInAction"/> 执行前后获取花盆中茶树苗的种植结果与瓦片坐标。
/// </summary>
[HarmonyPatch(typeof(IndoorPot), nameof(IndoorPot.performObjectDropInAction))]
internal static class GardenPotTreePlantingPatches
{
    /// <summary>本地玩家成功在花盆中种下树苗后触发。</summary>
    public static event EventHandler<TreePlantingEventArgs>? TreePlanted;

    /// <summary>在花盆种植前记录实际使用的树苗与花盆瓦片坐标。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        IndoorPot __instance,
        Item dropInItem,
        bool probe,
        Farmer who,
        out GardenPotTreePlantingState? __state
    )
    {
        __state = null;
        if (
            probe
            || !ReferenceEquals(who, Game1.player)
            || dropInItem is not SObject obj
            || !obj.IsTeaSapling()
        )
        {
            return;
        }

        string itemId = obj.QualifiedItemId;
        if (string.IsNullOrEmpty(itemId))
        {
            return;
        }

        string itemName = string.IsNullOrEmpty(obj.DisplayName) ? itemId : obj.DisplayName;
        __state = new GardenPotTreePlantingState(
            itemId,
            itemName,
            (int)__instance.TileLocation.X,
            (int)__instance.TileLocation.Y
        );
    }

    /// <summary>在花盆种植成功后触发 <see cref="TreePlanted"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(bool __result, GardenPotTreePlantingState? __state)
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
                true,
                __state.TileX,
                __state.TileY
            )
        );
    }

    /// <summary>一次花盆树苗种植执行前的快照数据。</summary>
    private sealed class GardenPotTreePlantingState
    {
        public GardenPotTreePlantingState(
            string itemId,
            string itemName,
            int tileX,
            int tileY
        )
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
