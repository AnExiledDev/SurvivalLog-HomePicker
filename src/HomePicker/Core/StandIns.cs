using System.Collections.Generic;
using System.Linq;

namespace HomePicker.Core;

/// <summary>
/// Events and conditions name the furniture they need, and most only name the pieces of one or two homes. In any other
/// home they would never come up, so they also get the pieces there that do the same job.
/// </summary>
public static class StandIns
{
    private static readonly int[][] Groups =
    {
        new[] { 213, 80016, 407, 90334, 90001 },                                                // radios
        new[] { 212, 880, 80201, 80038, 80027, 369 },                                           // windows
        new[] { 301, 80024, 80168, 411, 90322 },                                                // phones
        new[] { 313, 80033, 405, 90301 },                                                       // workbenches
        new[] { 9069, 80029, 381, 90310 },                                                      // telescopes
        new[] { 9062, 80182, 438, 90293 },                                                      // dartboards
        new[] { 9056, 80071, 373, 90383 },                                                      // wardrobes
        new[] { 9073, 80039, 427 },                                                             // baths and showers
        new[] { 9061, 80046, 453, 90300 },                                                      // clocks
        new[] { 9063, 80025, 417, 90326, 9052 },                                                // low cabinets
        new[] { 9066, 80050, 408, 80095 },                                                      // books
        new[] { 306, 80023, 423, 90325 },                                                       // notebooks
        new[] { 9059, 80064, 80066, 433, 90315 },                                               // stoves
        new[] { 215, 9084, 9095, 80062, 80174, 431, 90316 },                                    // fridges
        new[] { 2, 80072, 371, 90352, 90436 },                                                  // beds
        new[] { 9053, 80021, 419, 90358 },                                                      // TVs
        new[] { 80041, 80092, 80117, 90411, 9065 },                                             // plants
        new[] { 229, 80018, 80037, 80103, 80104, 80107, 80138, 80139, 420, 367, 90398 },        // flowerpots
        new[] { 201, 202, 203, 80068, 80032, 385, 49015, 49016, 49017, 80061, 435, 90349 },     // racks
        new[] { 80011, 9298 },                                                                  // baskets
        new[] { 879, 80055, 386, 90376 },                                                       // stairs
        new[] { 9075, 80057, 90299 },                                                           // basement entrances
        new[] { 383, 435, 90354, 406, 90349, 321, 80022 },                                      // storage and tool cabinets
        new[] { 90419, 20002, 9091, 80017, 80019, 372 },                                        // sofas
        new[] { 90313, 90366, 307, 80125, 353 },                                                // crates
        new[] { 211, 80200, 368, 30001 },                                                       // front doors
        new[] { 918, 921 },                                                                     // lamps
    };

    // For furniture the character's own pieces normally cover.
    private static readonly (int Missing, int Instead)[] LastResort = { (9065, 229), (9066, 80095) };

    /// <summary>
    /// The furniture to add to a list so it can be met in a home. Empty when it already has a piece there, or when
    /// nothing fits it.
    /// </summary>
    /// <param name="wanted">The furniture the event or condition names.</param>
    /// <param name="home">The furniture in the home in this save.</param>
    public static IReadOnlyList<int> For(IReadOnlyCollection<int> wanted, IReadOnlySet<int> home)
    {
        if (wanted.Count == 0 || wanted.Any(home.Contains)) return System.Array.Empty<int>();

        var added = Groups.Where(group => group.Any(wanted.Contains)).SelectMany(group => group).Where(home.Contains).Distinct().ToList();

        if (added.Count == 0) added = LastResort.Where(swap => wanted.Contains(swap.Missing) && home.Contains(swap.Instead)).Select(swap => swap.Instead).ToList();

        return added;
    }
}
