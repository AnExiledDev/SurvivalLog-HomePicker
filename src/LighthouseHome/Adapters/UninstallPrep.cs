using System;
using ExiledToolkit.Game;
using GameCore.HotUpdate;
using LighthouseHome.Core;

namespace LighthouseHome.Adapters;

/// <summary>
/// While the setting is on, a lighthouse save is written to disk as the lighthouse challenge, which the
/// game can load without this mod. Only the file changes: the run being played stays a normal one. Every write of the
/// open save goes through GameSaveManager.SaveGameFileCore, which makes the bytes before it returns.
/// </summary>
internal static class UninstallPrep
{
    private static PatchKit _hooks = null!;

    public static bool IsOn { get; set; }

    public static void Apply(PatchKit hooks)
    {
        _hooks = hooks;

        const string noPrep = "UninstallPrep does nothing, so keep the mod installed while you play a lighthouse save";

        hooks.Patch(typeof(UninstallPrep), typeof(GameSaveManager), "SaveGameFileCore", prefix: nameof(BeforeWrite), finalizer: nameof(AfterWrite), consequence: noPrep);
    }

    private static void BeforeWrite(GameSaveManager __instance, out RunShape? __state)
    {
        __state = null;

        try
        {
            if (__instance._gameSave_k__BackingField is not { } save) return;

            // A new life starts between two loads, and its run has to carry the mark in the file as well.
            LighthouseSaves.KeepMark(save);

            if (RunShape.InFile(LighthouseSaves.IsOurs(save), IsOn) is not { } inFile) return;

            var inPlay = LighthouseSaves.ShapeOf(save);

            __state = inPlay;
            LighthouseSaves.SetShape(save, inFile);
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
            if (__state is { } inPlay && __instance._gameSave_k__BackingField is { } save) LighthouseSaves.SetShape(save, inPlay);
        }
        catch (Exception ex)
        {
            _hooks.Fail("going back to a normal run after a save", ex);
        }
    }
}
