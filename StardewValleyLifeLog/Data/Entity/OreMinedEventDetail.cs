namespace StardewValleyLifeLog.Data.Entity;

/// <summary>
/// 挖矿事件详情模型，对应数据库 ore_mined_event_details 表的一行记录。
/// </summary>
internal sealed class OreMinedEventDetail
{
    /// <summary>详情唯一 ID（对应 <c>id</c>）。新建尚未入库的详情为 0。</summary>
    public int Id { get; set; }

    /// <summary>逻辑关联的通用事件 ID（对应 <c>game_event_id</c>）。</summary>
    public int GameEventId { get; set; }

    /// <summary>矿石节点的游戏原始 ID（对应 <c>stone_id</c>）。</summary>
    public string StoneId { get; set; } = string.Empty;

    /// <summary>矿石节点中文名称（对应 <c>stone_type</c>）。</summary>
    public string StoneType { get; set; } = string.Empty;

    /// <summary>击碎节点时使用的镐子升级等级 0~4（对应 <c>pickaxe_level</c>）。</summary>
    public int PickaxeLevel { get; set; }
}
