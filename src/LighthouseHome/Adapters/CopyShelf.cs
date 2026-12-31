using System;
using ExiledToolkit.Game;
using GameCore.HotUpdate;
using GameCore.HotUpdate.ReduxUI;
using LighthouseHome.Core;
using CopyView = Il2CppSystem.Collections.Generic.Dictionary<string, Il2CppSystem.Object>;
using CopyList = Il2CppSystem.Collections.Generic.List<GameCore.HotUpdate.PrepRecordEntry>;

namespace LighthouseHome.Adapters;

/// <summary>
/// Keeps the countdown copies of lighthouse runs apart from the ones made in a character's own home
/// (see <see cref="CountdownCopies"/>), and lists them on the character screen and at the end of a lighthouse run.
/// </summary>
internal static class CopyShelf
{
    private const int LatestSlot = 0;
    private const int LockedSlot = 1;
    private const int EndlessMode = 1;

    private static PatchKit _hooks = null!;
    private static bool _isReady;

    // Each is only true while the game method around it runs. They all run on the main thread.
    private static bool _isCapturing;
    private static bool _isListing;
    private static bool _isLighthouseEnd;

    public static void Apply(PatchKit hooks)
    {
        _hooks = hooks;

        const string noCopies = "lighthouse runs don't keep a copy of their countdown";
        const string noList = "countdown copies of lighthouse runs aren't listed";

        // Without the guard on the capture the other two do nothing, and with it but not both of them, no copy is made.
        var isGuarded = hooks.Patch(typeof(CopyShelf), typeof(GameSaveManager), "CapturePrepRecord", prefix: nameof(BeforeCapture), finalizer: nameof(AfterCapture), consequence: "a lighthouse run's countdown copy replaces the one from the character's own home");
        var isNamed = hooks.Patch(typeof(CopyShelf), typeof(GameSaveManager), "BuildPrepFileName", prefix: nameof(BeforeName), consequence: noCopies);
        var isFound = hooks.Patch(typeof(CopyShelf), typeof(GameSaveManager), "FindPrepEntry", prefix: nameof(BeforeFind), consequence: noCopies);

        _isReady = isGuarded && isNamed && isFound;

        hooks.Patch(typeof(CopyShelf), typeof(Reducer_Web_SelectPeople), "BuildPrepRecordsJson", prefix: nameof(BeforeList), finalizer: nameof(AfterList), consequence: noList);
        hooks.Patch(typeof(CopyShelf), typeof(GameSaveManager), "GetPrepRecords", postfix: nameof(AddLighthouseCopies), consequence: noList);
        hooks.Patch(typeof(CopyShelf), typeof(PrepRecordViewTools), "BuildRecordView", postfix: nameof(ShowLabel), consequence: "countdown copies of lighthouse runs have the same label as the others");
        hooks.Patch(typeof(CopyShelf), typeof(Reducer_Web_EndlessSettlement), "BuildSettlementPrepJson", prefix: nameof(BeforeEndList), consequence: "the end of a lighthouse run offers the copies from the character's own home");
        hooks.Patch(typeof(CopyShelf), typeof(Reducer_Web_EndlessSettlement), "RA_Open", prefix: nameof(BeforeEnd), postfix: nameof(AfterEnd), consequence: "a lighthouse run can't be started again from its end screen");
    }

    /// <summary>False leaves the copy out, so it can't replace the one from the character's own home.</summary>
    private static bool BeforeCapture(GameSaveManager __instance)
    {
        _isCapturing = false;

        try
        {
            if (__instance._gameSave_k__BackingField is not { } save || !LighthouseSaves.IsOurs(save)) return true;
            if (!_isReady) return false;
            if (!save.IsPureEndless || save.IsSubGame) return true;

            MakeRoom(__instance, Math.Max(save.PlayerSelectId, 1));
            _isCapturing = true;

            return true;
        }
        catch (Exception ex)
        {
            _hooks.Fail("keeping a copy of the countdown", ex);

            return false;
        }
    }

    private static void AfterCapture() => _isCapturing = false;

    /// <summary>The game would make the first entry under number 0, so it gets one to fill in. It skips entries with no file.</summary>
    private static void MakeRoom(GameSaveManager manager, int character)
    {
        if (manager.FindPrepEntry(character, CountdownCopies.Number, LatestSlot) != null) return;

        manager.EnsurePrepRecordList()?.Add(new PrepRecordEntry
        {
            PlayerSelectId = character,
            ChallengeTargetId = CountdownCopies.Number,
            Slot = LatestSlot
        });
    }

    private static void BeforeName(ref int challengeTargetId) => challengeTargetId = CountdownCopies.NumberFor(challengeTargetId, _isCapturing);

    private static void BeforeFind(ref int challengeTargetId) => challengeTargetId = CountdownCopies.NumberFor(challengeTargetId, _isCapturing);

    private static void BeforeList(int openMode) => _isListing = openMode == EndlessMode;

    private static void AfterList() => _isListing = false;

    private static void AddLighthouseCopies(GameSaveManager __instance, int playerSelectId, int challengeTargetId, CopyList __result)
    {
        if (!_isListing || !CountdownCopies.ComesAfter(challengeTargetId)) return;

        try
        {
            var copies = __instance.GetPrepRecords(playerSelectId, CountdownCopies.Number);

            for (var i = 0; i < copies.Count; i++) __result.Add(copies[i]);
        }
        catch (Exception ex)
        {
            _hooks.Fail("listing the countdown copies of lighthouse runs", ex);
        }
    }

    /// <summary>The game writes the label inside BuildRecordView. It never calls BuildTapeLabel, so a hook there would do nothing.</summary>
    private static void ShowLabel(PrepRecordEntry entry, CopyView __result)
    {
        try
        {
            if (!CountdownCopies.IsLighthouse(entry.ChallengeTargetId)) return;

            var which = ConstantTextTools.ToConstantTextOrExposeKey(entry.Slot == LockedSlot ? "SR_Web_PrepRecord_OptLocked" : "SR_Web_PrepRecord_OptLatest");

            __result["tape"] = (Il2CppSystem.String)CopyTexts.Label.Say(GameLanguage.IsChinese(), which);
        }
        catch (Exception ex)
        {
            _hooks.Fail("labeling a countdown copy", ex);
        }
    }

    private static void BeforeEnd() => _isLighthouseEnd = false;

    private static void BeforeEndList(ref int challengeTargetId)
    {
        _isLighthouseEnd = LighthouseSaves.IsOurs(LighthouseSaves.Open);
        challengeTargetId = CountdownCopies.NumberFor(challengeTargetId, _isLighthouseEnd);
    }

    /// <summary>The screen only starts a copy with the number it opened with.</summary>
    private static void AfterEnd(State_Web_EndlessSettlement __result)
    {
        if (!_isLighthouseEnd) return;

        _isLighthouseEnd = false;

        try
        {
            __result.PrepChallengeTargetId = CountdownCopies.Number;
        }
        catch (Exception ex)
        {
            _hooks.Fail("offering a new start on the end screen", ex);
        }
    }
}
