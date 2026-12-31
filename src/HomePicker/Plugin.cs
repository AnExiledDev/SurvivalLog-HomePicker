using BepInEx;
using BepInEx.Unity.IL2CPP;
using ExiledToolkit;
using ExiledToolkit.Game;
using ExiledToolkit.Kit;
using HarmonyLib;
using HomePicker.Adapters;
using HomePicker.Core;

namespace HomePicker;

[BepInPlugin(Guid, "Home Picker", Version)]
[BepInDependency(ExiledToolkit.Plugin.Guid, ">=0.53.0")]
public sealed class Plugin : BasePlugin
{
    internal const string Guid = "com.dev.survivallog.homepicker";
    private const string Version = "0.2.0";

    /// <summary>Lines add up over many sessions, so past 1 MB the file is moved aside and started again.</summary>
    private const long MaxLogBytes = 1024 * 1024;

    public override void Load()
    {
        var log = new ModLog(Log, "home-picker.log") { MaxFileBytes = MaxLogBytes };

        log.Write($"===== Home Picker {Version} started");

        var uninstallPrep = Config.Bind("Uninstall", "UninstallPrep", false,
            "Gets your saves ready for removing this mod. Turn it on, load each save where you live in a picked home, save it, quit the game, then remove the mod. A save at the lighthouse then loads as the lighthouse challenge. A save in another survivor's home goes on as that survivor. Traps you set at the lighthouse go back to your bag, so don't set new ones after that. Turn it off again to keep playing with the mod: the next save puts everything back. Off by default.\n" +
            "卸载本模组前用来处理存档。开启后，逐个读取住在所选住处的存档并保存，退出游戏，再删除模组。灯塔的存档之后会以灯塔挑战读取；住在其他幸存者家里的存档，之后会变成那位幸存者的存档。灯塔里布置的陷阱会退回背包，请不要再重新布置。想继续使用模组就把它关掉，下一次保存会全部恢复。默认关闭。");

        var hooks = new PatchKit(new Harmony(Guid), log.WriteError);
        var choice = new Choice();

        LiveSettings.Watch(uninstallPrep, isOn =>
        {
            UninstallPrep.IsOn = isOn;
            TrapReturn.Ask();
        });
        HomeTables.Apply(hooks, log.Write);

        var canStart = NewGame.Apply(hooks, choice, log.Write, log.WriteError);
        var canLive = HomeHooks.Apply(hooks);

        HomePoints.Apply(hooks);
        EndingFilmPlaces.Apply(hooks);
        TrapBoxes.Apply(hooks);
        TrapReturn.Apply(hooks, log.Write);
        UninstallPrep.Apply(hooks, log.WriteError);
        CopyShelf.Apply(hooks);

        // Last, and only when the hooks around them are in: with half of them the game would load the wrong home.
        if (canStart && canLive) GameChecks.Apply(log.Write, log.WriteError);

        if (GameChecks.IsInPlace) SelectPage.Apply(hooks, choice, log.WriteError);
        else log.WriteError("no other home can be picked with this version of the game. Saves at the lighthouse load as the game's lighthouse challenge until the mod is updated.");

        Ticker.Tick = () =>
        {
            HomeTables.Tick();
            SelectPage.Tick();
            TrapReturn.Tick();
        };
        Ticker.Log = log.WriteError;
        AddComponent<Ticker>();
    }
}
