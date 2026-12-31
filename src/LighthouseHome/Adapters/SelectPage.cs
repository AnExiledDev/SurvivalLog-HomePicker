using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using ExiledToolkit.Game;
using ExiledToolkit.Kit;
using ExiledToolkit.Web;
using GameCore.HotUpdate;
using GameCore.HotUpdate.ReduxUI;
using LighthouseHome.Core;

namespace LighthouseHome.Adapters;

/// <summary>
/// Puts the home choice on the game's character screen. The game says when the screen opens; from then on the screen is
/// asked once a second for a short while whether the choice is in it, and nothing runs after that.
/// </summary>
internal static class SelectPage
{
    private const string ScriptResource = "LighthouseHome.page.js";
    private const int ChallengeMode = 2;

    // Time enough for a slow PC to load the screen, and for a screen that loads twice.
    private const double KeepLookingSeconds = 60;
    private const double StaySeconds = 10;

    private static readonly PageLoop Loop = new();
    private static readonly ReplySlot Replies = new();
    private static readonly Stopwatch Clock = Stopwatch.StartNew();

    private static Choice _choice = new();
    private static PatchKit _hooks = null!;
    private static Action<string> _log = _ => { };
    private static List<bool> _canLiveThere = new();
    private static double? _openedAt;
    private static string? _script;
    private static string? _lastFailure;

    public static void Apply(PatchKit hooks, Choice choice, Action<string> log)
    {
        _hooks = hooks;
        _choice = choice;
        _log = log;

        hooks.Patch(typeof(SelectPage), typeof(Reducer_Web_SelectPeople), "RA_Open", postfix: nameof(AfterOpen), consequence: "the lighthouse can't be picked on the character screen");
        PageInbox.Listen(PageMessage.Prefix, OnMessage);
    }

    /// <summary>A run is loading, so the screen is gone.</summary>
    public static void Close() => _openedAt = null;

    public static void Tick()
    {
        if (_openedAt is not { } openedAt) return;

        var now = Clock.Elapsed.TotalSeconds;
        var send = Loop.Step(now, Report(Replies.Take()));

        if (now - openedAt > (Loop.IsInstalled ? StaySeconds : KeepLookingSeconds))
        {
            Close();

            return;
        }

        if (send == PageSend.Nothing) return;

        var javaScript = send == PageSend.Install
            ? PageCalls.Install(Script(), PageTexts.Words.Script(GameLanguage.IsChinese()), PageData.Build(_canLiveThere, _choice.WantsLighthouse))
            : PageCalls.Probe;

        if (WebUi.TryRun(javaScript, Replies, out var failure)) return;

        Loop.NotSent(now);

        if (failure != null) Fail(failure.Message);
    }

    private static void AfterOpen(State_Web_SelectPeople __result)
    {
        try
        {
            // The menu shows each character's opening, and the last run may have been one of ours.
            HomeTables.UseFor(null);
            _choice.Pick(false);
            _canLiveThere = WhoCanLiveThere(__result);
            _openedAt = Clock.Elapsed.TotalSeconds;
            Loop.Refresh();
        }
        catch (Exception ex)
        {
            _hooks.Fail("adding the home choice to the character screen", ex);
        }
    }

    private static List<bool> WhoCanLiveThere(State_Web_SelectPeople screen)
    {
        var answers = new List<bool>();

        if (screen?.PlayerList is not { } players) return answers;

        var canStart = GameChecks.IsInPlace && screen.OpenMode != ChallengeMode;

        for (var i = 0; i < players.Count; i++) answers.Add(canStart && Pieces.CanLiveThere(GameKey.StorySelectIdOf(players[i].ConfigId)));

        return answers;
    }

    private static void OnMessage(string message)
    {
        if (PageMessage.PickIn(message) is { } lighthouse) _choice.Pick(lighthouse);
    }

    private static string? Report(string? reply)
    {
        if (reply is not (null or PageAnswer.Ok or PageAnswer.Missing or PageAnswer.NoPage)) Fail(reply);

        return reply;
    }

    private static void Fail(string what)
    {
        if (what == _lastFailure) return;

        _lastFailure = what;
        _log("adding the home choice to the character screen failed: " + what);
    }

    private static string Script() => _script ??= Resource();

    private static string Resource()
    {
        using var stream = typeof(SelectPage).Assembly.GetManifestResourceStream(ScriptResource) ?? throw new InvalidOperationException(ScriptResource + " is not embedded");
        using var reader = new StreamReader(stream);

        return reader.ReadToEnd();
    }
}
