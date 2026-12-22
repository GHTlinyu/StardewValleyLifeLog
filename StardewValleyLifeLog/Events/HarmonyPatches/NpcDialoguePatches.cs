using HarmonyLib;
using StardewValley;
using StardewValley.Menus;
using StardewValleyLifeLog.Events.Models;

namespace StardewValleyLifeLog.Events.HarmonyPatches;

/// <summary>
/// NPC 对话事件补丁。SMAPI 未提供 NPC 对话事件，因此通过 Harmony 在 <see cref="Game1.drawDialogue(NPC)"/> 执行后获取对话信息。
/// </summary>
[HarmonyPatch(typeof(Game1), nameof(Game1.drawDialogue), new[] { typeof(NPC) })]
internal static class NpcDialoguePatches
{
    /// <summary>NPC 对话框显示后触发。</summary>
    public static event EventHandler<NpcDialogueEventArgs>? NpcDialogueShown;

    /// <summary>在 NPC 对话框显示后触发 <see cref="NpcDialogueShown"/> 事件。</summary>
    [HarmonyPostfix]
    private static void Postfix(NPC speaker)
    {
        if (speaker.CurrentDialogue.Count == 0)
        {
            return;
        }

        if (Game1.activeClickableMenu is not DialogueBox dialogueBox)
        {
            return;
        }

        Dialogue? dialogue = dialogueBox.characterDialogue;
        if (
            dialogue is null
            || !ReferenceEquals(dialogue, speaker.CurrentDialogue.Peek())
            || dialogue.isDialogueFinished()
        )
        {
            return;
        }

        string dialogueText = dialogue.getCurrentDialogue();
        if (string.IsNullOrWhiteSpace(dialogueText))
        {
            return;
        }

        string displayName = string.IsNullOrEmpty(speaker.displayName) ? speaker.Name : speaker.displayName;
        NpcDialogueShown?.Invoke(
            null,
            new NpcDialogueEventArgs(speaker.Name, displayName, dialogueText)
        );
    }
}
