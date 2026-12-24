using HarmonyLib;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Menus;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// 玩家技能升级事件补丁。SMAPI 未提供玩家确认技能升级或选择职业事件，因此通过 Harmony 在 <see cref="LevelUpMenu.RemoveLevelFromLevelList"/> 执行后记录玩家已确认的本次升级。
/// </summary>
[HarmonyPatch(typeof(LevelUpMenu), nameof(LevelUpMenu.RemoveLevelFromLevelList))]
internal static class SkillLevelUpPatches
{
    /// <summary>单人游戏中本地玩家确认技能升级或选择职业后触发。</summary>
    public static event EventHandler<SkillLevelUpEventArgs>? SkillLevelUp;

    /// <summary>在升级菜单移除当前等级记录后读取技能、等级与职业信息并触发事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(LevelUpMenu __instance)
    {
        if (Context.IsMultiplayer || Game1.player is null)
        {
            return;
        }

        Traverse traverse = Traverse.Create(__instance);
        int skill = traverse.Field("currentSkill").GetValue<int>();
        int level = traverse.Field("currentLevel").GetValue<int>();
        if (skill < 0 || skill > 4 || level < 1 || level > 10)
        {
            return;
        }

        string skillId = skill.ToString();
        string skillName = Farmer.getSkillDisplayNameFromIndex(skill);
        if (string.IsNullOrWhiteSpace(skillName))
        {
            skillName = Farmer.getSkillNameFromIndex(skill);
        }

        int? professionId = null;
        string? professionName = null;
        if (level == 5 || level == 10)
        {
            int chosenProfession = Game1.player.getProfessionForSkill(skill, level);
            if (chosenProfession >= 0)
            {
                professionId = chosenProfession;
                string title = LevelUpMenu.getProfessionTitleFromNumber(chosenProfession);
                professionName = string.IsNullOrWhiteSpace(title)
                    ? chosenProfession.ToString()
                    : title;
            }
        }

        SkillLevelUp?.Invoke(
            null,
            new SkillLevelUpEventArgs(
                GetSkillCategory(skill),
                skillId,
                skillName,
                Math.Max(0, level - 1),
                level,
                professionId,
                professionName
            )
        );
    }

    /// <summary>根据技能索引获取技能分类字符串。</summary>
    internal static string GetSkillCategory(int skill)
    {
        return skill switch
        {
            0 => "farming",
            1 => "fishing",
            2 => "foraging",
            3 => "mining",
            4 => "combat",
            _ => string.Empty,
        };
    }
}
