using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using ExiledToolkit.Game;
using ExiledToolkit.Kit;
using ExiledToolkit.Web;
using GameCore.HotUpdate;
using GameCore.HotUpdate.ReduxUI;
using HomePicker.Core;

namespace HomePicker.Adapters;

/// <summary>
/// Adds the second step to the game's character screen: pick a survivor, press start, pick a home. The game says when
/// the screen opens. From then on the screen is asked once a second for a short while whether the step is in it, and
/// nothing runs after that. The page only starts the run once it hears that the pick arrived here.
/// </summary>
internal static class SelectPage
{
    private const string ScriptResource = "HomePicker.page.js";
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
    private static List<int> _ownHomes = new();
    private static double? _openedAt;
    private static string? _script;
    private static string? _lastFailure;

    public static void Apply(PatchKit hooks, Choice choice, Action<string> log)
    {
        _hooks = hooks;
        _choice = choice;
        _log = log;

        hooks.Patch(typeof(SelectPage), typeof(Reducer_Web_SelectPeople), "RA_Open", postfix: nameof(AfterOpen), consequence: "no other home can be picked on the character screen");
        hooks.Patch(typeof(SelectPage), typeof(Reducer_Web_SelectPeople), "RA_PrepStart", prefix: nameof(BeforeCopyStarts), consequence: "a countdown copy can start in the home that was picked last");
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
            ? PageCalls.Install(Script(), PageTexts.Words.Script(GameLanguage.IsChinese()), PageData.Build(_ownHomes))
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
            _choice.Pick(Choice.OwnHome);
            _ownHomes = OwnHomes(__result);
            _openedAt = Clock.Elapsed.TotalSeconds;
            Loop.Refresh();
        }
        catch (Exception ex)
        {
            _hooks.Fail("adding the home step to the character screen", ex);
        }
    }

    private static List<int> OwnHomes(State_Web_SelectPeople screen)
    {
        var answers = new List<int>();

        if (screen?.PlayerList is not { } players) return answers;

        var canPick = GameChecks.IsInPlace && PageInbox.IsListening && screen.OpenMode != ChallengeMode;

        for (var i = 0; i < players.Count; i++)
        {
            var survivor = GameKey.StorySelectIdOf(players[i].ConfigId);

            answers.Add(canPick && Homes.CanPick(survivor) ? survivor : 0);
        }

        return answers;
    }

    private static void OnMessage(string message)
    {
        // Without this, the home would be used by the next run started some other way.
        if (message == PageMessage.Cancel) _choice.Pick(Choice.OwnHome);
        if (PageMessage.PickIn(message) is not { } home) return;

        _choice.Pick(home);

        if (!WebUi.TryRun(PageCalls.Go(home), out var failure) && failure != null) Fail(failure.Message);
    }

    // A copy already knows its home.
    private static void BeforeCopyStarts() => _choice.Pick(Choice.OwnHome);

    private static string? Report(string? reply)
    {
        if (reply is not (null or PageAnswer.Ok or PageAnswer.Missing or PageAnswer.NoPage)) Fail(reply);

        return reply;
    }

    private static void Fail(string what)
    {
        if (what == _lastFailure) return;

        _lastFailure = what;
        _log("adding the home step to the character screen failed: " + what);
    }

    private static string Script() => _script ??= Resource();

    private static string Resource()
    {
        using var stream = typeof(SelectPage).Assembly.GetManifestResourceStream(ScriptResource) ?? throw new InvalidOperationException(ScriptResource + " is not embedded");
        using var reader = new StreamReader(stream);

        return reader.ReadToEnd();
    }
}
