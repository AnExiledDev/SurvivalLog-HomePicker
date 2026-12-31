using System.Collections.Generic;
using System.Linq;
using ExiledToolkit.Web;
using ExiledToolkit.Kit;

namespace LighthouseHome.Core;

/// <summary>What the character screen answers to a call.</summary>
public static class PageAnswer
{
    /// <summary>The character screen isn't open.</summary>
    public const string NoPage = "nopage";

    /// <summary>The screen is open without the home choice in it: just opened, or loaded again.</summary>
    public const string Missing = "missing";

    public const string Ok = "ok";

    /// <summary>Not from the page: nothing came back in time.</summary>
    public const string NoAnswer = "no answer";
}

/// <summary>The JavaScript sent to the game's web view. The game draws the character screen in its own frame.</summary>
public static class PageCalls
{
    private const string Api = "w.__sllighthouse";

    private const string FindFrame =
        "var fs=document.getElementsByTagName('iframe'),w=null;" +
        "for(var i=0;i<fs.length;i++){var c=fs[i].contentWindow;if(!c)continue;" +
        "try{if(!/SelectPeople\\.html/i.test(String(c.location)))continue;}catch(e){continue;}w=c;break;}" +
        "if(!w)return '" + PageAnswer.NoPage + "';";

    public static readonly string Probe = Wrap($"return {Api}?'{PageAnswer.Ok}':'{PageAnswer.Missing}';");

    public static string Install(string script, string words, string data) =>
        Wrap($"if(!{Api})w.eval({JsText.Literal(script)});if(!{Api})return 'install left nothing';{words}{Api}.init({data});return '{PageAnswer.Ok}';");

    private static string Wrap(string body) => "(function(){try{" + FindFrame + body + "}catch(e){return 'error: '+e;}})()";
}

/// <summary>What the home choice needs to know, as the JSON the page script takes.</summary>
public static class PageData
{
    /// <param name="canLiveThere">One for each character card, in order.</param>
    public static string Build(IEnumerable<bool> canLiveThere, bool isLighthousePicked) =>
        "{\"canLiveThere\":[" + string.Join(",", canLiveThere.Select(Json)) + "],\"lighthouse\":" + Json(isLighthousePicked) + "}";

    private static string Json(bool value) => value ? "true" : "false";
}

/// <summary>What the page sends back: "slmod|lighthouse|home|1".</summary>
public static class PageMessage
{
    public const string Prefix = "slmod|lighthouse|";
    private const string Home = Prefix + "home|";

    /// <returns>The home picked (true for the lighthouse), or null for anything else.</returns>
    public static bool? PickIn(string? message) => message switch
    {
        Home + "1" => true,
        Home + "0" => false,
        _ => null
    };
}

public static class PageTexts
{
    private static readonly (string Name, Phrase Phrase)[] Lines =
    {
        ("home", new Phrase("Home", "住处")),
        ("newRun", new Phrase("Home for a new run", "新存档的住处")),
        ("own", new Phrase("Own home", "自己家")),
        ("lighthouse", new Phrase("Lighthouse", "灯塔"))
    };

    public static readonly PageWords Words = new("w.__sllighthouseWords", Lines);
}
