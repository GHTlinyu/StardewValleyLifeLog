namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// 博物馆捐赠事件详情模型，对应数据库 museum_donation_event_details 表的一行记录。
/// </summary>
internal sealed class MuseumDonationEventDetail
{
    /// <summary>详情唯一 ID（对应 <c>id</c>）。新建尚未入库的详情为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>捐赠物品的 QualifiedItemId（对应 <c>item_id</c>）。</summary>
    public string ItemId { get; set; } = string.Empty;

    /// <summary>捐赠物品显示名称（对应 <c>item_name</c>）。</summary>
    public string ItemName { get; set; } = string.Empty;
}
