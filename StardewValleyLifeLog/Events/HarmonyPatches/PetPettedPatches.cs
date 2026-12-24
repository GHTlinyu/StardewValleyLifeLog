using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Characters;
using StardewValley.TokenizableStrings;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 家畜摸摸事件补丁（猫、狗等 Pet）。SMAPI 未提供宠物摸摸事件，因此通过 Harmony 在 <see cref="Pet.checkAction"/> 执行前后检测本地玩家每日首次摸摸成功并记录好感度变化。
/// </summary>
[HarmonyPatch(typeof(Pet), nameof(Pet.checkAction))]
internal static class PetPettedPatches
{
    /// <summary>单人游戏中本地玩家摸摸猫、狗等宠物成功后触发。</summary>
    public static event EventHandler<AnimalPettedEventArgs>? AnimalPetted;

    /// <summary>在宠物交互处理前确认是本地玩家当日首次摸摸并记录好感度状态。</summary>
    [HarmonyPrefix]
    private static void Prefix(
        Pet __instance,
        Farmer? who,
        out PetPettedState? __state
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

        if (
            __instance.lastPetDay.TryGetValue(who.UniqueMultiplayerID, out int lastPetDay)
            && lastPetDay == Game1.Date.TotalDays
        )
        {
            return;
        }

        __state = new PetPettedState(
            __instance.friendshipTowardFarmer.Value,
            __instance.grantedFriendshipForPet.Value
        );
    }

    /// <summary>在宠物当日首次摸摸成功后收集宠物信息与好感度并触发事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(
        Pet __instance,
        bool __result,
        PetPettedState? __state
    )
    {
        if (__state is null || !__result || Context.IsMultiplayer)
        {
            return;
        }

        string animalTypeId = __instance.petType.Value;
        if (string.IsNullOrEmpty(animalTypeId))
        {
            animalTypeId = __instance.Name ?? string.Empty;
        }

        string animalTypeName = TokenParser.ParseText(
            __instance.GetPetData()?.DisplayName ?? string.Empty
        );
        if (string.IsNullOrWhiteSpace(animalTypeName))
        {
            animalTypeName = animalTypeId;
        }

        string animalName = __instance.Name ?? string.Empty;
        string animalUniqueId = __instance.petId.Value.ToString();
        int friendshipAfter = __instance.friendshipTowardFarmer.Value;
        if (
            friendshipAfter == __state.FriendshipBefore
            && !__state.GrantedFriendshipBefore
            && __state.FriendshipBefore < 1000
        )
        {
            friendshipAfter = Math.Min(1000, __state.FriendshipBefore + 12);
        }

        AnimalPetted?.Invoke(
            null,
            new AnimalPettedEventArgs(
                animalTypeId,
                animalTypeName,
                animalName,
                animalUniqueId,
                __state.FriendshipBefore,
                friendshipAfter
            )
        );
    }

    /// <summary>一次宠物摸摸处理前的好感度与当日友谊授予状态快照。</summary>
    private sealed class PetPettedState
    {
        public PetPettedState(int friendshipBefore, bool grantedFriendshipBefore)
        {
            FriendshipBefore = friendshipBefore;
            GrantedFriendshipBefore = grantedFriendshipBefore;
        }

        public int FriendshipBefore { get; }

        public bool GrantedFriendshipBefore { get; }
    }
}
