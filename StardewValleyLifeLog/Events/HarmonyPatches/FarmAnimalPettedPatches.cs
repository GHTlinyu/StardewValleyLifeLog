using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 家畜摸摸事件补丁（FarmAnimal）。SMAPI 未提供家畜摸摸事件，因此通过 Harmony 在 <see cref="FarmAnimal.pet"/> 执行前后检测本地玩家手动首次摸摸成功并记录好感度变化。
/// </summary>
[HarmonyPatch(typeof(FarmAnimal), nameof(FarmAnimal.pet))]
internal static class FarmAnimalPettedPatches
{
    /// <summary>单人游戏中本地玩家手动摸摸家畜成功后触发。</summary>
    public static event EventHandler<AnimalPettedEventArgs>? AnimalPetted;

    /// <summary>在家畜摸摸处理前确认是本地玩家手动首次摸摸并记录好感度。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        FarmAnimal __instance,
        Farmer? who,
        bool is_auto_pet,
        out FarmAnimalPettedState? __state
    )
    {
        __state = null;
        if (
            Context.IsMultiplayer
            || Game1.player is null
            || who is null
            || !ReferenceEquals(who, Game1.player)
            || is_auto_pet
            || __instance.wasPet.Value
        )
        {
            return;
        }

        __state = new FarmAnimalPettedState(__instance.friendshipTowardFarmer.Value);
    }

    /// <summary>在家畜由未摸摸变为已摸摸后收集动物信息并触发事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(FarmAnimal __instance, FarmAnimalPettedState? __state)
    {
        if (
            __state is null
            || Context.IsMultiplayer
            || !__instance.wasPet.Value
        )
        {
            return;
        }

        string animalTypeId = __instance.type.Value;
        if (string.IsNullOrEmpty(animalTypeId))
        {
            animalTypeId = __instance.Name ?? string.Empty;
        }

        string animalTypeName = __instance.displayType;
        if (string.IsNullOrWhiteSpace(animalTypeName))
        {
            animalTypeName = animalTypeId;
        }

        string animalName = __instance.Name ?? string.Empty;
        string animalUniqueId = __instance.myID.Value.ToString();

        AnimalPetted?.Invoke(
            null,
            new AnimalPettedEventArgs(
                animalTypeId,
                animalTypeName,
                animalName,
                animalUniqueId,
                __state.FriendshipBefore,
                __instance.friendshipTowardFarmer.Value
            )
        );
    }

    /// <summary>一次家畜摸摸处理前的好感度快照。</summary>
    private sealed class FarmAnimalPettedState
    {
        public FarmAnimalPettedState(int friendshipBefore)
        {
            FriendshipBefore = friendshipBefore;
        }

        public int FriendshipBefore { get; }
    }
}
