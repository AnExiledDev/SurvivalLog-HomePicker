namespace LighthouseHome.Core;

/// <summary>What the lighthouse checks look at in a save. <paramref name="IsOurs"/> is the mod's own marker.</summary>
public readonly record struct SaveFacts(int Chapter, int ChallengeTarget, int Character, bool IsOurs);

/// <summary>
/// The game's lighthouse checks, with one thing added: a save the mod marked counts as living at the lighthouse too.
/// For every other save each answer is the one the game gives. No save (null) answers the way the game does.
/// </summary>
public static class HomeRules
{
    /// <summary>The game's id for the lighthouse challenge.</summary>
    public const int LighthouseChallenge = 2;

    /// <summary>The game's home id for the lighthouse. The four characters' homes are 1 to 4.</summary>
    public const int LighthouseHome = 101;

    public const int BeforeDisaster = 1;
    public const int AfterDisaster = 2;

    private const int NormalDisasterText = 3;
    private const int LighthouseDisasterText = 48;

    private static bool LivesThere(SaveFacts save) => save.IsOurs || save.ChallengeTarget == LighthouseChallenge;

    private static bool IsHomeChapter(int chapter) => chapter is BeforeDisaster or AfterDisaster;

    /// <summary>
    /// Whether this is the lighthouse challenge. Most callers want the challenge itself, so our saves answer no,
    /// except in the few that really ask about the home (<paramref name="asksAboutHome"/>).
    /// </summary>
    public static bool IsChallengeRun(SaveFacts? save, bool asksAboutHome) =>
        save is { } s && (s.ChallengeTarget == LighthouseChallenge || (asksAboutHome && s.IsOurs));

    public static bool IsBeforeDisasterNow(SaveFacts? save) => save is { Chapter: BeforeDisaster } s && LivesThere(s);

    public static bool UsesLighthouseText(SaveFacts? save) => save is { Chapter: >= BeforeDisaster } s && LivesThere(s);

    public static bool IsHome(int chapter, SaveFacts? save) => IsHomeChapter(chapter) && save is { } s && LivesThere(s);

    public static bool IsHomeNow(SaveFacts? save) => save is { } s && IsHome(s.Chapter, save);

    public static bool IsHomeAfterDisaster(int chapter, SaveFacts? save) => chapter == AfterDisaster && IsHome(chapter, save);

    public static int CurrentHome(SaveFacts? save) => save is not { } s ? 0 : IsHomeNow(save) ? LighthouseHome : s.Character;

    public static int DisasterText(SaveFacts? save) => save is { } s && LivesThere(s) ? LighthouseDisasterText : NormalDisasterText;
}
