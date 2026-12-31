using System.Text.Json;
using LighthouseHome.Core;
using Xunit;

namespace LighthouseHome.Tests;

/// <summary>
/// The mod's furniture, events and text against the game's tables. Tagged GameBuild so update-check.py runs it
/// after every game update.
/// </summary>
[Trait("Category", "GameBuild")]
public class GameTablesTests
{
    private const int BothChapters = 1;
    private const int AfterDisaster = 2;
    private const int DemoOnly = 2;
    private const int AtTheDoor = 30000;

    private static readonly List<JsonElement> Starting = Dump.Rows("Config_GuidanceFurniture");
    private static readonly List<JsonElement> Events = Dump.Rows("Config_Event");
    private static readonly Dictionary<string, JsonElement> Spots = Dump.Rows("Config_MapSlot").GroupBy(row => row.Text("Name")).ToDictionary(group => group.Key, group => group.First());

    public static IEnumerable<object[]> Characters() => new[] { 1, 2, 3, 4 }.Select(id => new object[] { id });

    private static IEnumerable<int> StockHome(int home) =>
        Starting.Where(row => row.Int("PlayerSelectId") == home && row.Is("IsShow") && row.Int("ChapterType") is BothChapters or AfterDisaster).Select(row => row.Int("FurnitureId"));

    private static HashSet<int> LighthouseFor(int character) =>
        StockHome(HomeRules.LighthouseHome).Concat(Pieces.Of(character).Select(piece => piece.FurnitureId)).Append(AtTheDoor).ToHashSet();

    [Fact]
    public void EveryPieceCopiesTheSamePieceFromThatCharactersHome()
    {
        foreach (var piece in Pieces.All)
        {
            var stock = Assert.Single(Starting, row => row.Int("ID") == piece.CopyOf);

            Assert.Equal((piece.FurnitureId, piece.Character), (stock.Int("FurnitureId"), stock.Int("PlayerSelectId")));
            Assert.DoesNotContain(Starting, row => row.Int("ID") == piece.Id);
        }

        Assert.Equal(Pieces.All.Count, Pieces.All.Select(piece => piece.Id).Distinct().Count());
    }

    [Fact]
    public void EveryPieceStandsOnAFreeSpotOfTheRightKind()
    {
        var taken = Starting.Where(row => row.Int("PlayerSelectId") == HomeRules.LighthouseHome).Select(row => row.Text("PosPoint")).ToHashSet();

        foreach (var piece in Pieces.All.Where(piece => piece.Placing == Pieces.OnSpot))
        {
            var stock = Starting.Single(row => row.Int("ID") == piece.CopyOf);

            Assert.DoesNotContain(piece.Point, taken);
            Assert.True(Spots.ContainsKey(piece.Point), piece.Point);

            if (Spots.TryGetValue(stock.Text("PosPoint"), out var own)) Assert.True(own.Int("Type") == Spots[piece.Point].Int("Type"), $"{piece.Id} on {piece.Point}: type {own.Int("Type")} went to {Spots[piece.Point].Int("Type")}");
        }

        foreach (var pieces in Pieces.All.GroupBy(piece => piece.Character)) Assert.Equal(pieces.Count(), pieces.Select(piece => piece.Point).Distinct().Count());
    }

    [Fact]
    public void EveryPieceOnAPointUsesOneOfTheModsPoints()
    {
        var points = Pieces.Points.Select(point => point.Name).ToHashSet();

        Assert.All(Pieces.All.Where(piece => piece.Placing == Pieces.OnPoint), piece => Assert.Contains(piece.Point, points));
    }

    // The doors in the Warehouse Manager's yard: cold storage, two huts and the garage. The lighthouse has none of
    // them, so it doesn't need the endless events that open them.
    private static readonly int[] WarehouseDoors = { 347, 341, 387, 351 };

    // Planters, which the player puts up at any home. Only the Student starts with some.
    private static readonly int[] Planters = { 60000, 60001, 62000, 63000 };

    // Events happen at furniture. Whatever a character's own home gives an event, the lighthouse has to give it too.
    [Theory]
    [MemberData(nameof(Characters))]
    public void EveryEventThatHappensAtTheOwnHomeCanHappenAtTheLighthouse(int character)
    {
        var own = StockHome(character).Append(AtTheDoor).ToHashSet();
        var lighthouse = LighthouseFor(character);
        var lost = new List<int>();

        foreach (var row in Events)
        {
            var wanted = row.Ints("FurnitureID");
            var characters = row.Ints("PlayerSelectId");

            if (characters.Count > 0 && !characters.Contains(character)) continue;
            if (row.Int("DemoTwoMode") == DemoOnly || wanted.Any(WarehouseDoors.Contains) || wanted.Any(Planters.Contains)) continue;
            if (HomeEvents.IsBlocked(row.Int("ID")) || !wanted.Any(own.Contains)) continue;
            if (!wanted.Concat(StandIns.For(wanted, lighthouse)).Any(lighthouse.Contains)) lost.Add(row.Int("ID"));
        }

        Assert.Empty(lost);
    }

    [Theory]
    [MemberData(nameof(Characters))]
    public void AStandInIsAlwaysAPieceTheLighthouseHas(int character)
    {
        var lighthouse = LighthouseFor(character);

        foreach (var row in Events)
        {
            var added = StandIns.For(row.Ints("FurnitureID"), lighthouse);

            if (added.Count > 0) Assert.Contains(added, lighthouse.Contains);
        }
    }

    [Fact]
    public void AnEventThatAlreadyHasAPieceThereIsLeftAlone()
    {
        Assert.Empty(StandIns.For(new[] { 407, 90001 }, new HashSet<int> { 90001 }));
        Assert.Equal(new[] { 90001, 213 }, StandIns.For(new[] { 407 }, new HashSet<int> { 90001 }));
        Assert.Empty(StandIns.For(Array.Empty<int>(), new HashSet<int> { 90001 }));
    }

    [Fact]
    public void EveryLineTheModChangesIsOneTheGameHas()
    {
        var english = Dump.Texts("en");

        Assert.All(HomeTexts.NormalLines.Concat(HomeTexts.Lines.Select(line => line.GameKey)), key => Assert.True(english.ContainsKey(key), key));
        Assert.All(HomeTexts.Lines, line => Assert.DoesNotContain("challenge", line.Phrase.En, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void TheYardEventAndTheCheckedEventsAreStillThere()
    {
        var ids = Events.Select(row => row.Int("ID")).ToHashSet();
        var yard = Assert.Single(Dump.Rows("Config_ConditionSet"), row => row.Int("ID") == HomeEvents.YardCondition);

        Assert.Contains("YardOrPlaygroundOpen", yard.Text("Source"));
        Assert.All(new[] { 10290, 40746, 52746, 62746, 61201, 40009, 52893, 62893, 40413, 51512 }, id => Assert.Contains(id, ids));
    }
}
