using System.Collections.Generic;
using System.Linq;

namespace HomePicker.Core;

/// <summary>An item put in a piece of starting furniture.</summary>
/// <param name="Home">The home that needs the item.</param>
/// <param name="Row">The game's row of starting furniture.</param>
/// <param name="ForSurvivor">True puts it in the row's list for this survivor, false in the one for everybody.</param>
public sealed record HomeKey(int Home, int Row, int Item, bool ForSurvivor);

/// <summary>What a piece of furniture can be used for while somebody else lives in its home.</summary>
public sealed record FurnitureUse(int Home, int FurnitureId, int[] Functions);

/// <summary>The keys and furniture that only work for the survivor whose home it is, made to work for anybody who lives there.</summary>
public static class HomeChanges
{
    // The Warehouse Manager finds the cold storage key at the supermarket and the garage key in the hospital. The game
    // puts them there for him alone. The Veteran's basement key lies in the military base, which only his story leads
    // to, so anybody else has it in the tool cabinet.
    private static readonly HomeKey[] Keys =
    {
        new(Homes.WarehouseManager, 9256, 9045, true),
        new(Homes.WarehouseManager, 9965, 9069, true),
        new(Homes.Veteran, 11195, 9115, false),
    };

    // The plan board opens the Veteran's own quests, so it is only decoration for anybody else. His workbench needs a
    // repair from his story, so they get the functions of the other homes' workbench.
    private static readonly FurnitureUse[] Uses =
    {
        new(Homes.Veteran, 90463, System.Array.Empty<int>()),
        new(Homes.Veteran, 90301, new[] { 36, 37, 220, 238, 247, 249 }),
    };

    /// <summary>The second floor of the Veteran's home. The game only opens it for him.</summary>
    public const string SecondFloorTag = "TAG_FLOOR_2F_UNLOCKED";

    /// <summary>His parade ground, which the game opens for him in endless mode on the day of <see cref="ParadeGroundEvent"/>.</summary>
    public const string ParadeGroundTag = "VET_PlaygroundSlotOpen";

    public const int ParadeGroundEvent = 71032;

    public static IEnumerable<HomeKey> KeysFor(int home) => Keys.Where(key => key.Home == home);

    public static IEnumerable<FurnitureUse> UsesFor(int home) => Uses.Where(use => use.Home == home);

    /// <summary>Whether the parade ground should be open by now. The game counts days from 0.</summary>
    public static bool IsParadeGroundDue(int day, int hour, int firstDay, int firstHour) => day + 1 > firstDay || (day + 1 == firstDay && hour >= firstHour);
}
