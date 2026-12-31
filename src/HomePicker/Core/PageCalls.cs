using System;
using System.Collections.Generic;
using ExiledToolkit.Web;

namespace HomePicker.Core;

/// <summary>What the character screen answers to a call.</summary>
public static class PageAnswer
{
    /// <summary>The character screen isn't open.</summary>
    public const string NoPage = "nopage";

    /// <summary>The screen is open without the home step in it: just opened, or loaded again.</summary>
    public const string Missing = "missing";

    public const string Ok = "ok";

    /// <summary>Not from the page: nothing came back in time.</summary>
    public const string NoAnswer = "no answer";
}

/// <summary>The JavaScript sent to the game's web view. The game draws the character screen in its own frame.</summary>
public static class PageCalls
{
    private const string Api = "w.__slhome";

    private const string FindFrame =
        "var fs=document.getElementsByTagName('iframe'),w=null;" +
        "for(var i=0;i<fs.length;i++){var c=fs[i].contentWindow;if(!c)continue;" +
        "try{if(!/SelectPeople\\.html/i.test(String(c.location)))continue;}catch(e){continue;}w=c;break;}" +
        "if(!w)return '" + PageAnswer.NoPage + "';";

    public static readonly string Probe = Wrap($"return {Api}?'{PageAnswer.Ok}':'{PageAnswer.Missing}';");

    public static string Install(string script, string words, string data) =>
        Wrap($"if(!{Api})w.eval({JsText.Literal(script)});if(!{Api})return 'install left nothing';{words}{Api}.init({data});return '{PageAnswer.Ok}';");

    /// <summary>The pick is in, so the page can start the run.</summary>
    public static string Go(int home) => Wrap($"if(!{Api})return '{PageAnswer.Missing}';{Api}.go({home});return '{PageAnswer.Ok}';");

    private static string Wrap(string body) => "(function(){try{" + FindFrame + body + "}catch(e){return 'error: '+e;}})()";
}

/// <summary>What the home step needs to know, as the JSON the page script takes.</summary>
public static class PageData
{
    /// <param name="ownHomes">For each character card, in order, the survivor's own home, or 0 when he can't pick another one.</param>
    public static string Build(IEnumerable<int> ownHomes) => "{\"own\":[" + string.Join(",", ownHomes) + "],\"homes\":[" + string.Join(",", Homes.All) + "]}";
}

/// <summary>What the page sends back when the player starts a run: "slmod|home|pick|101".</summary>
public static class PageMessage
{
    public const string Prefix = "slmod|home|";
    private const string Pick = Prefix + "pick|";

    /// <summary>The page stopped waiting for its answer, so the run did not start.</summary>
    public const string Cancel = Prefix + "cancel";

    /// <returns>The home picked, or null for anything else.</returns>
    public static int? PickIn(string? message) =>
        message != null && message.StartsWith(Pick, StringComparison.Ordinal) && int.TryParse(message.AsSpan(Pick.Length), out var home) && Homes.IsHome(home) ? home : null;
}
