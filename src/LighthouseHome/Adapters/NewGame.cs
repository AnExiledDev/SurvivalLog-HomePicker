using System;
using ExiledToolkit.Game;
using GameCore.HotUpdate;
using LighthouseHome.Core;

namespace LighthouseHome.Adapters;

/// <summary>
/// Starts a new run at the home the player picked, and gets every save ready as it loads. The game names the new
/// save's file (BindPendingSaveFile), makes the save, and then every way into a run goes through
/// ChallengeSetupContext.TryConsume before anything asks which home to load. The methods in between return a UniTask,
/// which can't be hooked safely.
/// </summary>
internal static class NewGame
{
    private static Choice _choice = new();
    private static PatchKit _hooks = null!;
    private static Action<string> _log = _ => { };
    private static Action<string> _logError = _ => { };
    private static bool _resetIsOurs;

    /// <returns>Whether a run can be started at the lighthouse at all.</returns>
    public static bool Apply(PatchKit hooks, Choice choice, Action<string> log, Action<string> logError)
    {
        _hooks = hooks;
        _choice = choice;
        _log = log;
        _logError = logError;

        const string noChoice = "a new run can't be started at the lighthouse";
        const string noLoad = "lighthouse homes don't load";
        const string noReset = "starting the prologue over loses the lighthouse";

        var canStart = hooks.Patch(typeof(NewGame), typeof(ChallengeSetupContext), "BindPendingSaveFile", postfix: nameof(AfterFileIsNamed), consequence: noChoice);

        canStart &= hooks.Patch(typeof(NewGame), typeof(ChallengeSetupContext), "TryConsume", prefix: nameof(BeforeSaveLoads), consequence: noLoad);

        hooks.Patch(typeof(NewGame), typeof(GameSaveManager), "ResetPrologueSaveToStart", prefix: nameof(BeforePrologueReset), postfix: nameof(AfterPrologueReset), consequence: noReset);

        return canStart;
    }

    private static void AfterFileIsNamed(string __0)
    {
        try
        {
            _choice.Bind(__0, GameChecks.IsInPlace && !ChallengeSetupContext.HasPending);
        }
        catch (Exception ex)
        {
            _hooks.Fail("remembering which home was picked", ex);
        }
    }

    private static void BeforeSaveLoads(GameSaveData __0)
    {
        try
        {
            if (__0 == null) return;

            if (_choice.Take(__0.FileName) && GameChecks.IsInPlace && __0.ChallengeTargetId == 0 && Pieces.CanLiveThere(__0.PlayerSelectId))
            {
                LighthouseSaves.Mark(__0);
                _log($"new run {__0.FileName} starts at the lighthouse (character {__0.PlayerSelectId})");
            }

            LighthouseSaves.KeepMark(__0);

            if (LighthouseSaves.IsOurs(__0)) PutInShape(__0);
        }
        catch (Exception ex)
        {
            _hooks.Fail("getting a lighthouse save ready", ex);
        }

        HomeTables.UseFor(__0);
        SelectPage.Close();
    }

    private static void PutInShape(GameSaveData save)
    {
        var shape = RunShape.InPlay(GameChecks.IsInPlace);

        if (!GameChecks.IsInPlace) _logError($"{save.FileName} loads as the game's lighthouse challenge, because this mod's checks are not in place");

        if (LighthouseSaves.ShapeOf(save) != shape) LighthouseSaves.SetShape(save, shape);
    }

    private static void BeforePrologueReset(GameSaveManager __instance, string __0)
    {
        _resetIsOurs = false;

        try
        {
            _resetIsOurs = LighthouseSaves.IsOurs(__instance.GetGameSave(__0));
        }
        catch (Exception ex)
        {
            _hooks.Fail("checking a prologue that starts over", ex);
        }
    }

    // The game replaces the run in the save, and the mark was in the old one.
    private static void AfterPrologueReset(GameSaveManager __instance, string __0, bool __result)
    {
        try
        {
            if (!_resetIsOurs || !__result || __instance.GetGameSave(__0) is not { } save) return;

            LighthouseSaves.Mark(save);

            if (__instance.batchSaveDepth == 0) __instance.SaveGameFileCore();
        }
        catch (Exception ex)
        {
            _hooks.Fail("keeping the lighthouse for a prologue that starts over", ex);
        }
    }
}
