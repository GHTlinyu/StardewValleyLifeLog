using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;

namespace StardewValleyLifeLog.UI;

/// <summary>
/// 界面图片素材加载与缓存：从 Mod 的 assets/images 目录读取图片，缺失时返回 <c>null</c> 由调用方绘制占位。
/// </summary>
internal static class UiAssets
{
    private static readonly Dictionary<string, Texture2D?> Cache = new(
        StringComparer.OrdinalIgnoreCase
    );

    /// <summary>按 Mod 相对路径加载图片素材并缓存；素材不存在或加载失败时返回 <c>null</c>。</summary>
    public static Texture2D? TryGetTexture(string relativePath)
    {
        if (Cache.TryGetValue(relativePath, out Texture2D? cached))
        {
            return cached;
        }

        Texture2D? texture = null;
        try
        {
            if (UiRuntime.Helper.ModContent.DoesAssetExist<Texture2D>(relativePath))
            {
                texture = UiRuntime.Helper.ModContent.Load<Texture2D>(relativePath);
            }
        }
        catch (Exception ex)
        {
            UiRuntime.Monitor.Log(
                $"UiAssets：加载界面素材失败（{relativePath}）：{ex}",
                LogLevel.Warn
            );
        }

        Cache[relativePath] = texture;
        return texture;
    }

    /// <summary>按 NPC 内部名或显示名称查找 NPC 头像素材；找不到时返回 <c>null</c>。</summary>
    public static Texture2D? GetNpcAvatar(string? npcId, string? displayName)
    {
        foreach (string? key in new[] { npcId, displayName })
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                continue;
            }

            string safeName = Path.GetFileName(key.Trim());
            if (string.IsNullOrWhiteSpace(safeName))
            {
                continue;
            }

            Texture2D? texture = TryGetTexture($"assets/images/npc/{safeName}.png");
            if (texture is not null)
            {
                return texture;
            }
        }

        return null;
    }
}
