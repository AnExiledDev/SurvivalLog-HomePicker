using System.Collections.Generic;
using System.Linq;

namespace HomePicker.Core;

/// <summary>
/// The homes a survivor can live in: the four survivors' own homes, which have the survivor's id, and the lighthouse.
/// </summary>
public static class Homes
{
    public const int WageSlave = 1;
    public const int Student = 2;
    public const int WarehouseManager = 3;
    public const int Veteran = 4;
    public const int Lighthouse = HomeRules.LighthouseHome;

    // In a save the lighthouse is 1 and the others are 10 and up. The first version only knew the lighthouse and
    // wrote 1 for it, so these numbers never change.
    private const int LighthouseMark = 1;
    private const int FirstMark = 10;

    public static readonly IReadOnlyList<int> All = new[] { WageSlave, Student, WarehouseManager, Veteran, Lighthouse };

    /// <summary>The survivors who can pick a home. The cat (5) can't: none of the furniture is made for him.</summary>
    public static bool CanPick(int character) => character is >= WageSlave and <= Veteran;

    public static bool IsHome(int home) => All.Contains(home);

    /// <summary>The number written to a save that lives in this home.</summary>
    public static int MarkOf(int home) => home == Lighthouse ? LighthouseMark : FirstMark + home;

    /// <returns>The home a save's number stands for, or 0 for a number this version doesn't know.</returns>
    public static int FromMark(int mark) => mark == LighthouseMark ? Lighthouse : mark - FirstMark is >= WageSlave and <= Veteran and var home ? home : 0;
}
