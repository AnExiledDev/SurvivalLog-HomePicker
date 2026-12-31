namespace HomePicker.Core;

/// <summary>
/// The fields of a save that decide which home the game loads by itself. In play, a run in a picked home is a normal
/// run of its survivor. In a file made ready for removing the mod it is one the game loads in the same home.
/// </summary>
/// <param name="Character">The survivor, by the id of their own home.</param>
public readonly record struct RunShape(int ChallengeTarget, bool SetupDone, int Character)
{
    public const int NoChallenge = 0;

    /// <summary>The shape a run should have while it is played.</summary>
    /// <param name="home">The home it lives in.</param>
    /// <param name="character">Who the player picked.</param>
    /// <param name="canPlayNormally">Whether the mod's changed lighthouse checks are in place. Without them only the challenge keeps a run at the lighthouse.</param>
    public static RunShape InPlay(int home, int character, bool canPlayNormally) =>
        home == Homes.Lighthouse && !canPlayNormally ? Challenge(character) : new RunShape(NoChallenge, false, character);

    /// <summary>
    /// The shape that needs no mod. The lighthouse becomes the lighthouse challenge. For the other homes the game goes
    /// by who the survivor is, so the file gets the one whose home it is.
    /// </summary>
    public static RunShape WithoutMod(int home, int character) => home == Homes.Lighthouse ? Challenge(character) : new RunShape(NoChallenge, false, home);

    // The setup counts as done, so the game doesn't hand out the challenge's penalties when it loads.
    private static RunShape Challenge(int character) => new(HomeRules.LighthouseChallenge, true, character);
}
