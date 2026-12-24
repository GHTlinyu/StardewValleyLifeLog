namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// 家畜摸摸事件详情实体，对应数据库 animal_petted_event_details 表的一行记录。
/// </summary>
internal sealed class AnimalPettedEventDetail
{
    /// <summary>详情唯一 ID（对应 <c>id</c>）。新建尚未入库的详情为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>动物类型内部名（对应 <c>animal_type_id</c>）。</summary>
    public string AnimalTypeId { get; set; } = string.Empty;

    /// <summary>动物类型显示名称（对应 <c>animal_type_name</c>）。</summary>
    public string AnimalTypeName { get; set; } = string.Empty;

    /// <summary>动物个体名字（对应 <c>animal_name</c>）。</summary>
    public string AnimalName { get; set; } = string.Empty;

    /// <summary>动物个体唯一 ID（对应 <c>animal_unique_id</c>）。</summary>
    public string AnimalUniqueId { get; set; } = string.Empty;

    /// <summary>摸摸前的好感度（对应 <c>friendship_before</c>）。</summary>
    public int FriendshipBefore { get; set; }

    /// <summary>摸摸后的好感度（对应 <c>friendship_after</c>）。</summary>
    public int FriendshipAfter { get; set; }
}
