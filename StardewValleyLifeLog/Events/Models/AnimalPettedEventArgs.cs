namespace StardewValleyLifeLog.Events.Models;

/// <summary>
/// 家畜摸摸事件数据：保存被摸摸动物的类型、名字、唯一 ID 与好感度变化。
/// </summary>
internal sealed class AnimalPettedEventArgs : EventArgs
{
    /// <summary>创建家畜摸摸事件数据。</summary>
    /// <param name="animalTypeId">动物类型内部名。</param>
    /// <param name="animalTypeName">动物类型显示名称。</param>
    /// <param name="animalName">动物个体名字。</param>
    /// <param name="animalUniqueId">动物个体唯一 ID。</param>
    /// <param name="friendshipBefore">摸摸前的好感度。</param>
    /// <param name="friendshipAfter">摸摸后的好感度。</param>
    public AnimalPettedEventArgs(
        string animalTypeId,
        string animalTypeName,
        string animalName,
        string animalUniqueId,
        int friendshipBefore,
        int friendshipAfter
    )
    {
        AnimalTypeId = animalTypeId;
        AnimalTypeName = animalTypeName;
        AnimalName = animalName;
        AnimalUniqueId = animalUniqueId;
        FriendshipBefore = friendshipBefore;
        FriendshipAfter = friendshipAfter;
    }

    /// <summary>动物类型内部名（FarmAnimal 为 type.Value，宠物为 petType.Value）。</summary>
    public string AnimalTypeId { get; }

    /// <summary>动物类型显示名称。</summary>
    public string AnimalTypeName { get; }

    /// <summary>动物个体名字。</summary>
    public string AnimalName { get; }

    /// <summary>动物个体唯一 ID。</summary>
    public string AnimalUniqueId { get; }

    /// <summary>摸摸前的好感度。</summary>
    public int FriendshipBefore { get; }

    /// <summary>摸摸后的好感度。</summary>
    public int FriendshipAfter { get; }
}
