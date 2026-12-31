using System;
using System.Collections.Generic;
using System.Linq;

namespace HomePicker.Core;

/// <summary>Which events and plan cards a run in a picked home gets.</summary>
public static class HomeEvents
{
    private const int WageSlaveStairs = 40413;
    private const int WageSlaveStairsAgain = 40416;
    private const int StudentStairs = 51502;
    private const int StudentStairsAgain = 51507;
    private const int WageSlaveYard = 40009;
    private const int StudentYard = 52893;

    // The quests that open a home's locked rooms, floors and yard. The game gives them to the survivor whose home it
    // is. They belong to the house, so whoever lives there gets them and nobody else does. The lighthouse has all its
    // floors open from the start and its own yard, so there is nothing for them to open there.
    private static readonly IReadOnlyDictionary<int, int[]> Quests = new Dictionary<int, int[]>
    {
        [Homes.WageSlave] = new[] { WageSlaveStairs, WageSlaveStairsAgain, 40417, 40420, WageSlaveYard },
        [Homes.Student] = new[] { StudentStairs, StudentStairsAgain, 51503, 51512, StudentYard },
        [Homes.WarehouseManager] = new[] { 61201, 61202, 61203, 61204, 61205, 61206, 61210, 61211, 61212, 61709, 61736, 62893, 48140, 48141, 48142, 48143 },
        [Homes.Veteran] = new[] { 71032 },
    };

    // The Veteran's story starts with the stairs open, and these would break them.
    private static readonly int[] StairsQuests = { WageSlaveStairs, WageSlaveStairsAgain, StudentStairs, StudentStairsAgain };

    /// <summary>
    /// The Veteran rebuilds his wrecks in the back yard, and his story sends him there long before the normal day the
    /// yard opens.
    /// </summary>
    public const int EarlyYardDay = 15;

    private static readonly HashSet<int> QuestIds = Quests.Values.SelectMany(quests => quests).ToHashSet();

    // The game leaves these out at the lighthouse although nothing in them needs a normal home.
    private static readonly HashSet<int> LetThrough = new() { 10290, 40746, 52746, 62746 };

    /// <summary>Every quest that belongs to a house.</summary>
    public static IEnumerable<int> AllQuests => Quests.Values.SelectMany(quests => quests);

    /// <summary>The quests of a home that this survivor should get there.</summary>
    public static IEnumerable<int> QuestsFor(int home, int character) =>
        Quests.GetValueOrDefault(home, Array.Empty<int>()).Where(quest => character != Homes.Veteran || !StairsQuests.Contains(quest));

    /// <summary>Whether an event is a quest for another house than the one this survivor lives in.</summary>
    public static bool IsBlocked(int eventId, int home, int character) => IsQuest(eventId) && !QuestsFor(home, character).Contains(eventId);

    /// <summary>The yard quest that has to come early, or 0.</summary>
    public static int EarlyYardQuest(int home, int character) => (home, character) switch
    {
        (Homes.WageSlave, Homes.Veteran) => WageSlaveYard,
        (Homes.Student, Homes.Veteran) => StudentYard,
        _ => 0,
    };

    // The game asks about every event, so this is a plain lookup.
    private static bool IsQuest(int eventId) => QuestIds.Contains(eventId);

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
