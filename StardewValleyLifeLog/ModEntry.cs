
using StardewModdingAPI;

namespace StardewValleyLifeLog;

public class ModEntry : Mod
{
    public override void Entry(IModHelper helper)
    {
        Monitor.Log(
            "我的第一个 SMAPI MOD 加载成功！",
            LogLevel.Info
        );
    }
}
