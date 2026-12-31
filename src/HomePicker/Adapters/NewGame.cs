using System;
using ExiledToolkit.Game;
using GameCore.HotUpdate;
using HomePicker.Core;

namespace HomePicker.Adapters;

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
    private static int _resetHome;

    /// <returns>Whether a run can be started in a picked home at all.</returns>
    public static bool Apply(PatchKit hooks, Choice choice, Action<string> log, Action<string> logError)
    {
        _hooks = hooks;
        _choice = choice;
        _log = log;
        _logError = logError;

        const string noChoice = "a new run can't start in another home";
        const string noLoad = "runs in a picked home don't load";
        const string noReset = "starting the tutorial over loses the picked home";

        var canStart = hooks.Patch(typeof(NewGame), typeof(ChallengeSetupContext), "BindPendingSaveFile", postfix: nameof(AfterFileIsNamed), consequence: noChoice);

        canStart &= hooks.Patch(typeof(NewGame), typeof(ChallengeSetupContext), "TryConsume", prefix: nameof(BeforeSaveLoads), consequence: noLoad);

        hooks.Patch(typeof(NewGame), typeof(GameSaveManager), "ResetPrologueSaveToStart", prefix: nameof(BeforePrologueReset), postfix: nameof(AfterPrologueReset), consequence: noReset);

        canStart &= hooks.Patch(typeof(NewGame), typeof(GameSaveManager), "ArchivePrologueRound", postfix: nameof(AfterTutorialEnds), consequence: "a story run goes back to the survivor's own home after the tutorial");

        return canStart;
    }

    private static void AfterFileIsNamed(string __0)
    {
        try
        {
            _choice.Bind(__0, !ChallengeSetupContext.HasPending);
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

            var picked = _choice.Take(__0.FileName);

            // Any run that starts uses up the pick, so it can't end up in a later one.
            _choice.Pick(Choice.OwnHome);

            if (CanStartIn(picked, __0))
            {
                HomeSaves.Mark(__0, picked);
                _log($"new run {__0.FileName} starts in home {picked} (survivor {__0.PlayerSelectId})");
            }

            HomeSaves.KeepMark(__0);

            if (HomeSaves.HomeOf(__0) > 0) PutInShape(__0);
        }
        catch (Exception ex)
        {
            _hooks.Fail("getting a save in a picked home ready", ex);
        }

        HomeTables.UseFor(__0);
        SelectPage.Close();
    }

    private static bool CanStartIn(int home, GameSaveData save)
    {
        if (home == Choice.OwnHome || home == save.PlayerSelectId || save.ChallengeTargetId != RunShape.NoChallenge) return false;

        return Homes.CanPick(save.PlayerSelectId) && GameChecks.IsInPlace;
    }

    private static void PutInShape(GameSaveData save)
    {
        if (HomeSaves.GiveBackSurvivor(save)) _log($"{save.FileName} was ready for removing this mod, and is survivor {save.PlayerSelectId}'s again");

        var home = HomeSaves.HomeOf(save);
        var shape = RunShape.InPlay(home, save.PlayerSelectId, GameChecks.IsInPlace);

        if (shape.ChallengeTarget != RunShape.NoChallenge) _logError($"{save.FileName} loads as the game's lighthouse challenge, because this mod's checks are not in place");

        if (HomeSaves.ShapeOf(save) != shape) HomeSaves.SetShape(save, shape);

        // The Veteran's own start gives him this tag.
        if (home == Homes.Veteran && save.InitChapterId >= HomeRules.BeforeDisaster && save.PlayerSelectId != home) HomeSaves.AddTag(save, HomeChanges.SecondFloorTag);
    }

    private static void AfterTutorialEnds(GameSaveManager __instance)
    {
        try
        {
            if (__instance._gameSave_k__BackingField is { } save) HomeSaves.MarkFiledTutorial(save);
        }
        catch (Exception ex)
        {
            _hooks.Fail("keeping the picked home after the tutorial", ex);
        }
    }

    private static void BeforePrologueReset(GameSaveManager __instance, string __0)
    {
        _resetHome = 0;

        try
        {
            _resetHome = HomeSaves.HomeOf(__instance.GetGameSave(__0));
        }
        catch (Exception ex)
        {
            _hooks.Fail("checking a tutorial that starts over", ex);
        }
    }

    // The game replaces the run in the save, and the mark was in the old one.
    private static void AfterPrologueReset(GameSaveManager __instance, string __0, bool __result)
    {
        try
        {
            if (_resetHome == 0 || !__result || __instance.GetGameSave(__0) is not { } save) return;

            HomeSaves.Mark(save, _resetHome);

            if (__instance.batchSaveDepth == 0) __instance.SaveGameFileCore();
        }
        catch (Exception ex)
        {
            _hooks.Fail("keeping the picked home for a tutorial that starts over", ex);
        }
    }
}
