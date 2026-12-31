using System.Collections.Generic;
using System.Linq;

namespace LighthouseHome.Core;

/// <summary>
/// Events name the furniture they happen at, and most name pieces of the four normal homes. An event with none of its
/// pieces at the lighthouse would never come up, so it gets one that is there and does the same job.
/// </summary>
public static class StandIns
{
    // Tried in this order, and a later line only counts when no earlier one did.
    private static readonly (int[] Missing, int[] Instead)[] Swaps =
    {
        (new[] { 407, 90334 }, new[] { 90001, 213 }),                             // radios
        (new[] { 369, 80201, 80027, 80038 }, new[] { 212, 880 }),                 // windows
        (new[] { 405, 90301 }, new[] { 313 }),                                    // workbenches
        (new[] { 201, 202, 203, 80068, 80032, 385 }, new[] { 49015, 49016, 49017, 80061 }), // racks
        (new[] { 80062, 431, 90316 }, new[] { 215 }),                             // fridges
        (new[] { 381 }, new[] { 9069 }),                                          // telescope
        (new[] { 371, 90352 }, new[] { 2 }),                                      // beds
        (new[] { 373 }, new[] { 9056 }),                                          // wardrobe
        (new[] { 438, 90293 }, new[] { 9062 }),                                   // dartboard
        (new[] { 80057 }, new[] { 9075 }),                                        // basement entrance
        (new[] { 90354 }, new[] { 383 }),                                         // storage cabinet
        (new[] { 90349 }, new[] { 406 }),                                         // tool cabinet
        (new[] { 90419 }, new[] { 20002 }),                                       // sofa
        (new[] { 90313 }, new[] { 90366 }),                                       // crate
        (new[] { 9063, 80025, 417, 90326 }, new[] { 9052 }),                      // low cabinets
    };

    // For furniture the character's own pieces normally cover.
    private static readonly (int Missing, int Instead)[] LastResort = { (9065, 229), (9066, 80095) };

    /// <summary>
    /// The furniture to add to an event's list so it can happen at the lighthouse. Empty when the event already has a
    /// piece there, or when nothing fits it.
    /// </summary>
    /// <param name="wanted">The furniture the event names.</param>
    /// <param name="home">The furniture at the lighthouse in this save.</param>
    public static IReadOnlyList<int> For(IReadOnlyCollection<int> wanted, IReadOnlySet<int> home)
    {
        if (wanted.Count == 0 || wanted.Any(home.Contains)) return System.Array.Empty<int>();

        var added = Swaps.Where(swap => swap.Missing.Any(wanted.Contains)).SelectMany(swap => swap.Instead).Distinct().ToList();

        if (added.Count == 0) added = LastResort.Where(swap => wanted.Contains(swap.Missing)).Select(swap => swap.Instead).ToList();

        return added;
    }
}
