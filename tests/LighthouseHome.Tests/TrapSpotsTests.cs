using LighthouseHome.Core;
using Xunit;

namespace LighthouseHome.Tests;

/// <summary>The mod's trap spots against the game's tables.</summary>
[Trait("Category", "GameBuild")]
public class TrapSpotsTests
{
    [Fact]
    public void NoSpotTakesAnIdOrANameTheGameUses()
    {
        var ids = Dump.Rows("Config_TrapSlot").Select(row => row.Int("ID")).ToHashSet();
        var names = Dump.Rows("Config_TrapSlot").Select(row => row.Text("Position")).Concat(Dump.Rows("Config_MapSlot").Select(row => row.Text("Name"))).ToHashSet();

        Assert.All(TrapSpots.All, spot => Assert.DoesNotContain(spot.Id, ids));
        Assert.All(TrapSpots.All, spot => Assert.DoesNotContain(spot.Name, names));
    }

    [Fact]
    public void EverySpotHasItsOwnIdNameAndPlace()
    {
        Assert.Equal(TrapSpots.All.Count, TrapSpots.All.Select(spot => spot.Id).Distinct().Count());
        Assert.Equal(TrapSpots.All.Count, TrapSpots.All.Select(spot => spot.Name).Distinct().Count());
        Assert.Equal(TrapSpots.All.Count, TrapSpots.All.Select(spot => (spot.Map, spot.X, spot.Z)).Distinct().Count());
    }

    [Fact]
    public void EveryKindOfRoomIsOneTheGameHasCatchesFor()
    {
        var rooms = Dump.Rows("Config_TrapSlot").Select(row => row.Int("Room_Id")).ToHashSet();

        Assert.All(TrapSpots.All, spot => Assert.Contains(spot.Room, rooms));
    }

    // A furniture id must not be a trap spot id either: other mods read the ids a mod claims.
    [Fact]
    public void NoSpotSharesAnIdWithAPiece() => Assert.Empty(TrapSpots.All.Select(spot => spot.Id).Intersect(Pieces.All.Select(piece => piece.Id)));
}
