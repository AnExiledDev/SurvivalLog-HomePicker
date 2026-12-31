namespace LighthouseHome.Core;

/// <summary>
/// When the countdown of an endless run ends, the game keeps a copy of it, so the player can start again from the
/// disaster. It keeps one per character and challenge number, and a normal run is number 0. A lighthouse run is a normal
/// run too, so its copy gets a number of its own. Otherwise it would replace the one from the character's own home.
/// </summary>
public static class CountdownCopies
{
    /// <summary>
    /// Below 0, because the game takes that as "no challenge" and starts the copy as a normal endless run. It is in the
    /// file names and the save list, so never change it.
    /// </summary>
    public const int Number = -2;

    /// <summary>The number of a normal run's copies.</summary>
    public const int OwnHome = 0;

    public static bool IsLighthouse(int number) => number == Number;

    /// <summary>The number a run's copy is kept under, from the one the game would use.</summary>
    public static int NumberFor(int gameNumber, bool isLighthouseRun) => isLighthouseRun ? Number : gameNumber;

    /// <summary>The character screen lists lighthouse copies right after the ones from the character's own home.</summary>
    public static bool ComesAfter(int listed) => listed == OwnHome;
}
