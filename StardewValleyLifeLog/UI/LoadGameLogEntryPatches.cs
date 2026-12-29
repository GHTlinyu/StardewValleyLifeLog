using System.Runtime.CompilerServices;
using HarmonyLib;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.Menus;
using StardewValleyLifeLog.Memory.Repositories;

namespace StardewValleyLifeLog.UI;

/// <summary>
/// 加载页面存档日志入口补丁：在 LoadGameMenu 每个存在日志数据的存档槽位绘制日志按钮，点击后打开日志查看界面。
/// </summary>
[HarmonyPatch(typeof(LoadGameMenu), "drawExtra")]
internal static class LoadGameLogEntryPatches
{
    private const string ButtonIconAsset = "assets/images/ui/load_log_button.png";
    private const int ButtonSize = 48;
    private const int ButtonRightMargin = 16;
    private const int ButtonRadius = 10;

    private static readonly ConditionalWeakTable<LoadGameMenu, MenuLogEntryState> MenuStates = new();

    /// <summary>在加载页面绘制槽位内容时绘制各存档槽位的日志按钮。</summary>
    [HarmonyPostfix]
    private static void DrawPostfix(LoadGameMenu __instance, SpriteBatch b)
    {
        if (
            __instance.deleteConfirmationScreen
            || __instance.loading
            || __instance.deleting
        )
        {
            return;
        }

        int mouseX = Game1.getMouseX();
        int mouseY = Game1.getMouseY();
        for (int i = 0; i < __instance.slotButtons.Count; i++)
        {
            if (
                !TryGetSaveSlot(
                    __instance,
                    i,
                    out LoadGameMenu.SaveFileSlot? saveSlot,
                    out string? saveId,
                    out Rectangle buttonRect
                )
                || saveSlot is null
                || string.IsNullOrWhiteSpace(saveId)
            )
            {
                continue;
            }

            if (!HasLogData(__instance, saveId))
            {
                continue;
            }

            bool hovered = buttonRect.Contains(mouseX, mouseY);
            UiDrawing.DrawRoundedBox(
                b,
                buttonRect,
                hovered ? UiDrawing.ButtonActiveColor : UiDrawing.ButtonColor,
                hovered ? Color.Gold : UiDrawing.ButtonBorderColor,
                ButtonRadius
            );
            Texture2D? icon = UiAssets.TryGetTexture(ButtonIconAsset);
            Color contentColor = hovered ? UiDrawing.HeadingColor : Game1.textColor;
            if (icon is not null)
            {
                UiDrawing.DrawTextureFitted(
                    b,
                    icon,
                    new Rectangle(
                        buttonRect.X + 4,
                        buttonRect.Y + 4,
                        buttonRect.Width - 8,
                        buttonRect.Height - 8
                    )
                );
            }
            else
            {
                bool iconDrawn = UiIcons.TryDraw(
                    b,
                    UiIcon.BookOpen,
                    new Rectangle(buttonRect.X + 14, buttonRect.Y + 4, 20, 20),
                    contentColor
                );
                string label = UiRuntime.Text("load_game.view_log.button");
                if (iconDrawn)
                {
                    UiDrawing.DrawCenteredText(
                        b,
                        Game1.smallFont,
                        label,
                        new Rectangle(buttonRect.X, buttonRect.Y + 25, buttonRect.Width, 20),
                        contentColor
                    );
                }
                else
                {
                    UiDrawing.DrawCenteredText(
                        b,
                        Game1.smallFont,
                        label,
                        buttonRect,
                        contentColor
                    );
                }
            }
        }
    }

    /// <summary>在加载页面左键处理前拦截日志按钮点击并打开日志查看界面。</summary>
    [HarmonyPatch(typeof(LoadGameMenu), nameof(LoadGameMenu.receiveLeftClick))]
    private static class LeftClickPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(
            LoadGameMenu __instance,
            int x,
            int y,
            bool playSound
        )
        {
            if (
                __instance.deleteConfirmationScreen
                || __instance.loading
                || __instance.deleting
                || __instance.timerToLoad > 0
            )
            {
                return true;
            }

            for (int i = 0; i < __instance.slotButtons.Count; i++)
            {
                if (
                    !TryGetSaveSlot(
                        __instance,
                        i,
                        out LoadGameMenu.SaveFileSlot? saveSlot,
                        out string? saveId,
                        out Rectangle buttonRect
                    )
                    || saveSlot?.Farmer is null
                    || string.IsNullOrWhiteSpace(saveId)
                    || !buttonRect.Contains(x, y)
                    || !HasLogData(__instance, saveId)
                )
                {
                    continue;
                }

                if (playSound)
                {
                    Game1.playSound("bigSelect");
                }

                string saveName = saveSlot.Farmer.Name ?? string.Empty;
                TitleMenu.subMenu = new LogViewerMenu(__instance, saveId, saveName);
                return false;
            }

            return true;
        }
    }

    private static bool TryGetSaveSlot(
        LoadGameMenu menu,
        int visibleIndex,
        out LoadGameMenu.SaveFileSlot? saveSlot,
        out string? saveId,
        out Rectangle buttonRect
    )
    {
        saveSlot = null;
        saveId = null;
        buttonRect = default;
        if (
            visibleIndex < 0
            || visibleIndex >= menu.slotButtons.Count
            || visibleIndex >= 4
        )
        {
            return false;
        }

        ClickableComponent slotButton = menu.slotButtons[visibleIndex];
        if (!slotButton.visible)
        {
            return false;
        }

        int slotIndex = menu.currentItemIndex + visibleIndex;
        if (slotIndex < 0 || slotIndex >= menu.MenuSlots.Count)
        {
            return false;
        }

        if (menu.MenuSlots[slotIndex] is not LoadGameMenu.SaveFileSlot slot)
        {
            return false;
        }

        if (slot.Farmer is null || string.IsNullOrWhiteSpace(slot.Farmer.slotName))
        {
            return false;
        }

        saveSlot = slot;
        saveId = slot.Farmer.slotName;
        Rectangle bounds = slotButton.bounds;
        buttonRect = new Rectangle(
            bounds.Right - ButtonRightMargin - ButtonSize,
            bounds.Y + 20 + ButtonSize + 4,
            ButtonSize,
            ButtonSize
        );
        return true;
    }

    private static bool HasLogData(LoadGameMenu menu, string saveId)
    {
        MenuLogEntryState state = MenuStates.GetOrCreateValue(menu);
        if (state.HasLogs.TryGetValue(saveId, out bool cached))
        {
            return cached;
        }

        bool hasLogs = DailyMemoryRepository.HasAnyLogData(saveId, UiRuntime.Monitor);
        state.HasLogs[saveId] = hasLogs;
        return hasLogs;
    }

    private sealed class MenuLogEntryState
    {
        public Dictionary<string, bool> HasLogs { get; } = new(StringComparer.Ordinal);
    }
}
