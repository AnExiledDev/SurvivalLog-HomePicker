using BepInEx;
using BepInEx.Unity.IL2CPP;
using ExiledToolkit;
using ExiledToolkit.Game;
using ExiledToolkit.Kit;
using HarmonyLib;
using LighthouseHome.Adapters;
using LighthouseHome.Core;

namespace LighthouseHome;

[BepInPlugin(Guid, "Lighthouse Home", Version)]
[BepInDependency(ExiledToolkit.Plugin.Guid, ">=0.53.0")]
public sealed class Plugin : BasePlugin
{
    internal const string Guid = "com.dev.survivallog.lighthousehome";
    private const string Version = "0.1.0";

    /// <summary>Lines add up over many sessions, so past 1 MB the file is moved aside and started again.</summary>
    private const long MaxLogBytes = 1024 * 1024;

    public override void Load()
    {
        var log = new ModLog(Log, "lighthouse-home.log") { MaxFileBytes = MaxLogBytes };

        log.Write($"===== Lighthouse Home {Version} started");

        var uninstallPrep = Config.Bind("Uninstall", "UninstallPrep", false,
            "Gets your lighthouse saves ready for removing this mod. Turn it on, load each lighthouse save, save it, quit the game, then remove the mod. Traps you set at the lighthouse go back to your bag, so don't set new ones after that. Those saves then load as the lighthouse challenge. Turn it off again to keep playing with the mod: the next save turns them back into normal runs. Off by default.\n" +
            "卸载本模组前用来处理灯塔存档。开启后，逐个读取灯塔存档并保存，退出游戏，再删除模组。灯塔里布置的陷阱会退回背包，请不要再重新布置。这些存档之后会以灯塔挑战读取。想继续使用模组就把它关掉，下一次保存会恢复成普通存档。默认关闭。");

        var hooks = new PatchKit(new Harmony(Guid), log.WriteError);
        var choice = new Choice();

        LiveSettings.Watch(uninstallPrep, isOn =>
        {
            UninstallPrep.IsOn = isOn;
            TrapReturn.Ask();
        });
        HomeTables.Apply(hooks, log.Write);

        var canStart = NewGame.Apply(hooks, choice, log.Write, log.WriteError);
        var canLiveThere = HomeHooks.Apply(hooks);

        HomePoints.Apply(hooks);
        EndingFilmPlaces.Apply(hooks);
        TrapBoxes.Apply(hooks);
        TrapReturn.Apply(hooks, log.Write);
        UninstallPrep.Apply(hooks);
        CopyShelf.Apply(hooks);

        // Last, and only when the hooks around them are in: with half of them the game would load the wrong home.
        if (canStart && canLiveThere) GameChecks.Apply(log.Write, log.WriteError);

        if (GameChecks.IsInPlace) SelectPage.Apply(hooks, choice, log.WriteError);
        else log.WriteError("the lighthouse can't be picked with this version of the game. Saves already at the lighthouse load as the game's lighthouse challenge until the mod is updated.");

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
