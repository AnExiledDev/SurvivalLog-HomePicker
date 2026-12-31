using System;
using ExiledToolkit.Game;
using GameCore.HotUpdate;
using HomePicker.Core;

namespace HomePicker.Adapters;

/// <summary>
/// While the setting is on, a save in a picked home is written to disk as one the game can load without this mod: the
/// lighthouse as the lighthouse challenge, and any other home as a run of the survivor whose home it is. Only the file
/// changes: the run being played stays as it is. The game writes the save file in GameSaveManager.SaveGameFileCore,
/// which makes the bytes before it returns. Its day copies and ending copies are written elsewhere and stay as they
/// were played, so the README tells players not to go back to one without the mod.
/// </summary>
internal static class UninstallPrep
{
    private static PatchKit _hooks = null!;
    private static Action<string> _logError = _ => { };

    public static bool IsOn { get; set; }

    public static void Apply(PatchKit hooks, Action<string> logError)
    {
        _hooks = hooks;
        _logError = logError;

        const string noPrep = "UninstallPrep does nothing, so keep the mod installed while you play a save in a picked home";

        hooks.Patch(typeof(UninstallPrep), typeof(GameSaveManager), "SaveGameFileCore", prefix: nameof(BeforeWrite), finalizer: nameof(AfterWrite), consequence: noPrep);
    }

    private static void BeforeWrite(GameSaveManager __instance, out RunShape? __state)
    {
        __state = null;

        try
        {
            if (__instance._gameSave_k__BackingField is not { } save) return;

            // A new life starts between two loads, and its run has to carry the mark in the file as well.
            HomeSaves.KeepMark(save);

            if (!IsOn || HomeSaves.HomeInPlay(save) is not (> 0 and var home)) return;

            var inPlay = HomeSaves.ShapeOf(save);
            var inFile = RunShape.WithoutMod(home, save.PlayerSelectId);

            __state = inPlay;

            if (inFile.Character == inPlay.Character) HomeSaves.SetShape(save, inFile);
            else if (!HomeSaves.LendTo(save, inFile.Character)) _logError($"{save.FileName} was saved without getting it ready for removing this mod. Save it again before you remove the mod");
        }
        catch (Exception ex)
        {
            _hooks.Fail("writing the save so it loads without this mod", ex);
        }
    }

    private static void AfterWrite(GameSaveManager __instance, RunShape? __state)
    {
        try
        {
            if (__state is not { } inPlay || __instance._gameSave_k__BackingField is not { } save) return;

            if (!HomeSaves.GiveBackSurvivor(save)) HomeSaves.SetShape(save, inPlay);
        }
        catch (Exception ex)
        {
            _hooks.Fail("going back to a normal run after a save", ex);
        }
    }
}
