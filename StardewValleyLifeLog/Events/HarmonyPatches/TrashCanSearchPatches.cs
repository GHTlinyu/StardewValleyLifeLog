using HarmonyLib;
using Microsoft.Xna.Framework;
using StardewValley;
using StardewValley.Characters;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 翻垃圾桶事件补丁。SMAPI 未提供翻垃圾桶事件，因此通过 Harmony 在 <see cref="GameLocation.CheckGarbage"/> 执行前后获取翻找结果、物品与目击 NPC 信息。
/// </summary>
[HarmonyPatch(typeof(GameLocation), nameof(GameLocation.CheckGarbage))]
internal static class TrashCanSearchPatches
{
    /// <summary>本地玩家当天首次成功翻垃圾桶后触发。</summary>
    public static event EventHandler<TrashCanSearchEventArgs>? TrashCanSearched;

    /// <summary>在翻垃圾桶前记录垃圾桶 ID、物品结果、超级成功状态与目击 NPC 信息。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        GameLocation __instance,
        string id,
        Vector2 tile,
        Farmer who,
        bool reactNpcs,
        out TrashCanSearchState? __state
    )
    {
        __state = null;
        if (!ReferenceEquals(who, Game1.player) || string.IsNullOrWhiteSpace(id))
        {
            return;
        }

        string normalizedId = NormalizeTrashCanId(id);
        if (Game1.netWorldState.Value.CheckedGarbage.Contains(normalizedId))
        {
            return;
        }

        __instance.TryGetGarbageItem(
            normalizedId,
            who.DailyLuck,
            out var item,
            out var selected,
            out _,
            _ => { }
        );
        string? itemId = item?.QualifiedItemId;
        string? itemName = item?.DisplayName;
        int quantity = item?.Stack ?? 0;
        int quality = item?.Quality ?? 0;
        bool isMegaSuccess = selected != null && selected.IsMegaSuccess;
        bool isDoubleMegaSuccess = selected != null && selected.IsDoubleMegaSuccess;

        NPC? witness = null;
        int? witnessFriendshipPointsBefore = null;
        if (reactNpcs)
        {
            foreach (NPC npc in Utility.GetNpcsWithinDistance(tile, 7, __instance))
            {
                if (npc is Horse)
                {
                    continue;
                }

                witness = npc;
                if (who.friendshipData.TryGetValue(npc.Name, out var friendship))
                {
                    witnessFriendshipPointsBefore = friendship.Points;
                }

                break;
            }
        }

        string? witnessNpcName = null;
        if (witness != null)
        {
            witnessNpcName = string.IsNullOrEmpty(witness.displayName)
                ? witness.Name
                : witness.displayName;
        }

        __state = new TrashCanSearchState(
            normalizedId,
            itemId,
            itemName,
            quantity,
            quality,
            isMegaSuccess,
            isDoubleMegaSuccess,
            witness?.Name,
            witnessNpcName,
            witnessFriendshipPointsBefore,
            tile
        );
    }

    /// <summary>在翻垃圾桶成功后计算实际好感度变化并触发 <see cref="TrashCanSearched"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(
        Farmer who,
        bool __result,
        TrashCanSearchState? __state
    )
    {
        if (__state is null || !__result)
        {
            return;
        }

        int? friendshipChange = null;
        if (__state.WitnessNpcId != null)
        {
            int friendshipPointsBefore = __state.WitnessFriendshipPointsBefore ?? 0;
            int friendshipPointsAfter = 0;
            if (who.friendshipData.TryGetValue(__state.WitnessNpcId, out var friendship))
            {
                friendshipPointsAfter = friendship.Points;
            }

            friendshipChange = friendshipPointsAfter - friendshipPointsBefore;
        }

        TrashCanSearched?.Invoke(
            null,
            new TrashCanSearchEventArgs(
                __state.TrashCanId,
                __state.ItemId,
                __state.ItemName,
                __state.Quantity,
                __state.Quality,
                __state.IsMegaSuccess,
                __state.IsDoubleMegaSuccess,
                __state.WitnessNpcId,
                __state.WitnessNpcName,
                friendshipChange,
                (int)__state.Tile.X,
                (int)__state.Tile.Y
            )
        );
    }

    /// <summary>按游戏规则把旧数字垃圾桶 ID 归一化为命名 ID。</summary>
    private static string NormalizeTrashCanId(string id)
    {
        return id switch
        {
            "0" => "JodiAndKent",
            "1" => "EmilyAndHaley",
            "2" => "Mayor",
            "3" => "Museum",
            "4" => "Blacksmith",
            "5" => "Saloon",
            "6" => "Evelyn",
            "7" => "JojaMart",
            _ => id,
        };
    }

    /// <summary>一次翻垃圾桶执行前的快照数据。</summary>
    private sealed class TrashCanSearchState
    {
        public TrashCanSearchState(
            string trashCanId,
            string? itemId,
            string? itemName,
            int quantity,
            int quality,
            bool isMegaSuccess,
            bool isDoubleMegaSuccess,
            string? witnessNpcId,
            string? witnessNpcName,
            int? witnessFriendshipPointsBefore,
            Vector2 tile
        )
        {
            TrashCanId = trashCanId;
            ItemId = itemId;
            ItemName = itemName;
            Quantity = quantity;
            Quality = quality;
            IsMegaSuccess = isMegaSuccess;
            IsDoubleMegaSuccess = isDoubleMegaSuccess;
            WitnessNpcId = witnessNpcId;
            WitnessNpcName = witnessNpcName;
            WitnessFriendshipPointsBefore = witnessFriendshipPointsBefore;
            Tile = tile;
        }

        public string TrashCanId { get; }

        public string? ItemId { get; }

        public string? ItemName { get; }

        public int Quantity { get; }

        public int Quality { get; }

        public bool IsMegaSuccess { get; }

        public bool IsDoubleMegaSuccess { get; }

        public string? WitnessNpcId { get; }

        public string? WitnessNpcName { get; }

        public int? WitnessFriendshipPointsBefore { get; }

        public Vector2 Tile { get; }
    }
}
