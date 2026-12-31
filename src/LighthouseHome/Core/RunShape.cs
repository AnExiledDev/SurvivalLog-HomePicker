namespace LighthouseHome.Core;

/// <summary>
/// The two fields of a save that say whether it is a challenge. A lighthouse home is a normal run in play. Written as
/// the lighthouse challenge, the same save still loads at the lighthouse without this mod.
/// </summary>
public readonly record struct RunShape(int ChallengeTarget, bool SetupDone)
{
    public static readonly RunShape Normal = new(0, false);

    /// <summary>The setup counts as done, so the game doesn't hand out the challenge's penalties when it loads.</summary>
    public static readonly RunShape Challenge = new(HomeRules.LighthouseChallenge, true);

    /// <summary>The shape one of our saves should have while it is played.</summary>
    /// <param name="canPlayNormally">Whether the mod's changed lighthouse checks are in place. Without them only the challenge keeps the run at the lighthouse.</param>
    public static RunShape InPlay(bool canPlayNormally) => canPlayNormally ? Normal : Challenge;

    /// <summary>The shape to write to the save file, or null to write it as it is.</summary>
    public static RunShape? InFile(bool isOurs, bool preparesRemoval) => isOurs && preparesRemoval ? Challenge : null;
}
