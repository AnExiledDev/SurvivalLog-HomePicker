using System.Collections.Generic;

namespace LighthouseHome.Core;

/// <summary>Which events and plan cards a normal run at the lighthouse gets.</summary>
public static class HomeEvents
{
    // Quests that build onto a normal home: the Veteran's yard, and opening a second floor or a basement. The
    // lighthouse has all its floors open from the start and its own yard, so there is nothing for them to open.
    private static readonly HashSet<int> Blocked = new()
    {
        61201, 61202, 61203, 61204, 61205, 61206, 61210, 61211, 61212, 61709, 61736,
        40009, 52893, 62893,
        40413, 40416, 51502, 51507,
        40417, 40420, 51503, 51512,
    };

    // The game leaves these out at the lighthouse although nothing in them needs a normal home.
    private static readonly HashSet<int> LetThrough = new() { 10290, 40746, 52746, 62746 };

    public static bool IsBlocked(int eventId) => Blocked.Contains(eventId);

    public static bool IsLetThrough(int eventId) => LetThrough.Contains(eventId);

    /// <summary>
    /// Plan cards that add building spots to a normal home. The game leaves these out of a lighthouse challenge, since
    /// every spot at the lighthouse is open already.
    /// </summary>
    public static bool IsUselessPlanCard(int cardId) => cardId is >= 31911 and <= 31922 or >= 31961 and <= 31981 or >= 32041 and <= 32102;

    /// <summary>
    /// What the event "Build a large enclosure" waits for: one of the four normal yards being open. At the lighthouse
    /// the west yard counts, which opens with the dock yard gate (<see cref="DockOpenTag"/>).
    /// </summary>
    public const int YardCondition = 6060;

    /// <summary>The save's tag for the open dock yard gate.</summary>
    public const string DockOpenTag = "BI_DockOpen";
}
