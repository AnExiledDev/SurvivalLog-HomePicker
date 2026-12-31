namespace HomePicker.Core;

/// <summary>
/// When the countdown of an endless run ends, the game keeps a copy of it, so the player can start again from the
/// disaster. It keeps one per character and challenge number, and a normal run is number 0. A run in a picked home is a
/// normal run too, so its copies get a number of their own for each home. Otherwise they would replace the ones from
/// the survivor's own home.
/// </summary>
public static class CountdownCopies
{
    /// <summary>The number of a normal run's copies.</summary>
    public const int OwnHome = 0;

    // All below 0, because the game takes that as "no challenge" and starts the copy as a normal endless run. They are
    // in the file names and the save list, so never change them.
    private const int Lighthouse = -2;
    private const int BeforeFirstHome = -2;

    /// <summary>The number a home's copies are kept under.</summary>
    public static int NumberOf(int home) => home == Homes.Lighthouse ? Lighthouse : BeforeFirstHome - home;

    /// <returns>The home a copy was made in, or 0 for the survivor's own or a challenge.</returns>
    public static int HomeOf(int number) => number == Lighthouse ? Homes.Lighthouse : BeforeFirstHome - number is >= Homes.WageSlave and <= Homes.Veteran and var home ? home : 0;

    /// <summary>The number a run's copy is kept under, from the one the game would use.</summary>
    /// <param name="home">The picked home, or 0.</param>
    public static int NumberFor(int gameNumber, int home) => home > 0 ? NumberOf(home) : gameNumber;

    /// <summary>The character screen lists the copies from picked homes right after the ones from the survivor's own.</summary>
    public static bool ComesAfter(int listed) => listed == OwnHome;
}
