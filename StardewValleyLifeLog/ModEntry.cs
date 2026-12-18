
using StardewModdingAPI;
using StardewValleyLifeLog.Events.Listeners;

namespace StardewValleyLifeLog;

public class ModEntry : Mod
{
    public override void Entry(IModHelper helper)
    {
        var cropEventListener = new CropEventListener(helper, this.Monitor);
        cropEventListener.Register();

        Monitor.Log(
            "我的第一个 SMAPI MOD 加载成功！",
            LogLevel.Info
        );
    }
}
