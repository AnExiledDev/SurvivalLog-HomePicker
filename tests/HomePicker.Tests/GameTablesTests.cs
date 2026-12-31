using System.Text.Json;
using HomePicker.Core;
using Xunit;

namespace HomePicker.Tests;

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

    /// <summary>Every survivor in every home that isn't theirs.</summary>
    public static IEnumerable<object[]> Moves() =>
        from character in new[] { 1, 2, 3, 4 }
        from home in Homes.All
        where home != character
        select new object[] { character, home };

    private static IEnumerable<JsonElement> StockRows(int home) =>
        Starting.Where(row => row.Int("PlayerSelectId") == home && row.Is("IsShow") && row.Int("ChapterType") is BothChapters or AfterDisaster);

    private static HashSet<int> StockHome(int home) => StockRows(home).Select(row => row.Int("FurnitureId")).Append(AtTheDoor).ToHashSet();

    /// <summary>What stands in a home when this survivor lives there.</summary>
    private static HashSet<int> HomeFor(int character, int home)
    {
        var swaps = Pieces.Swaps.Where(swap => swap.Home == home && swap.Character == character).ToDictionary(swap => swap.Row, swap => swap.FurnitureId);

        return StockRows(home).Select(row => swaps.TryGetValue(row.Int("ID"), out var swapped) ? swapped : row.Int("FurnitureId"))
            .Concat(Pieces.Of(home, character).Select(piece => piece.FurnitureId)).Append(AtTheDoor).ToHashSet();
    }

    private static bool IsFor(JsonElement row, int character) => row.Ints("PlayerSelectId") is var survivors && (survivors.Count == 0 || survivors.Contains(character));

    [Fact]
    public void EveryPieceCopiesTheSamePieceOfThatCharacters()
    {
        foreach (var piece in Pieces.All)
        {
            var stock = Assert.Single(Starting, row => row.Int("ID") == piece.CopyOf);

            Assert.Equal(piece.FurnitureId, stock.Int("FurnitureId"));
            Assert.Equal(piece.Character, stock.Int("PlayerSelectId"));
            Assert.NotEqual(piece.Character, piece.Home);
            Assert.DoesNotContain(Starting, row => row.Int("ID") == piece.Id);
        }

        Assert.Equal(Pieces.All.Count, Pieces.All.Select(piece => piece.Id).Distinct().Count());
    }

    [Fact]
    public void EveryPieceStandsOnAFreeSpotOfTheRightKind()
    {
        foreach (var piece in Pieces.All.Where(piece => piece.Placing == Pieces.OnSpot))
        {
            var stock = Starting.Single(row => row.Int("ID") == piece.CopyOf);

            Assert.DoesNotContain(Starting, row => row.Int("PlayerSelectId") == piece.Home && row.Text("PosPoint") == piece.Point);
            Assert.True(Spots.ContainsKey(piece.Point), piece.Point);
            Assert.DoesNotContain(Pieces.Covered, covered => covered.Home == piece.Home && covered.Character == piece.Character && covered.Spot == piece.Point);

            if (Spots.TryGetValue(stock.Text("PosPoint"), out var own)) Assert.True(own.Int("Type") == Spots[piece.Point].Int("Type"), $"{piece.Id} on {piece.Point}: type {own.Int("Type")} went to {Spots[piece.Point].Int("Type")}");
        }

        foreach (var pieces in Pieces.All.GroupBy(piece => (piece.Home, piece.Character))) Assert.Equal(pieces.Count(), pieces.Select(piece => piece.Point).Distinct().Count());
        Assert.All(Pieces.Covered, covered => Assert.True(Spots.ContainsKey(covered.Spot), covered.Spot));
    }

    [Fact]
    public void EveryPieceOnAPointUsesAPointOfItsOwnHome() =>
        Assert.All(Pieces.All.Where(piece => piece.Placing == Pieces.OnPoint), piece => Assert.Contains(piece.Point, Pieces.PointsOf(piece.Home).Select(point => point.Name)));

    [Fact]
    public void ASwapChangesAPieceOfThatHome() =>
        Assert.All(Pieces.Swaps, swap => Assert.Equal(swap.Home, Assert.Single(Starting, row => row.Int("ID") == swap.Row).Int("PlayerSelectId")));

    // The doors in the Warehouse Manager's yard: cold storage, two huts and the garage. No other home has them, so no
    // other home needs the endless events that open them.
    private static readonly int[] WarehouseDoors = { 347, 341, 387, 351 };

    // Planters, which the player puts up at any home. Only the Student starts with some.
    private static readonly int[] Planters = { 60000, 60001, 62000, 63000 };

    // Looks at the basement entrance, which the warehouse doesn't have.
    private const int BasementNoise = 51205;

    // Events happen at furniture. Whatever a character's own home gives an event, every other home has to give it too.
    [Theory]
    [MemberData(nameof(Moves))]
    public void EveryEventThatHappensAtTheOwnHomeCanHappenInAPickedOne(int character, int home)
    {
        var own = StockHome(character);
        var picked = HomeFor(character, home);
        var lost = new List<int>();

        foreach (var row in Events)
        {
            var wanted = row.Ints("FurnitureID");
            var id = row.Int("ID");

            if (!IsFor(row, character)) continue;
            if (row.Int("DemoTwoMode") == DemoOnly || wanted.Any(WarehouseDoors.Contains) || wanted.Any(Planters.Contains)) continue;
            if (HomeEvents.IsBlocked(id, home, character) || !wanted.Any(own.Contains) || (id == BasementNoise && home == Homes.WarehouseManager)) continue;
            if (!wanted.Concat(StandIns.For(wanted, picked)).Any(picked.Contains)) lost.Add(id);
        }

        Assert.Empty(lost);
    }

    [Theory]
    [MemberData(nameof(Moves))]
    public void AStandInIsAlwaysAPieceTheHomeHas(int character, int home)
    {
        var picked = HomeFor(character, home);

        Assert.All(Events, row => Assert.All(StandIns.For(row.Ints("FurnitureID"), picked), piece => Assert.Contains(piece, picked)));
    }

    [Fact]
    public void AnEventThatAlreadyHasAPieceThereIsLeftAlone()
    {
        Assert.Empty(StandIns.For(new[] { 407, 90001 }, new HashSet<int> { 90001 }));
        Assert.Equal(new[] { 90001 }, StandIns.For(new[] { 407 }, new HashSet<int> { 90001 }));
        Assert.Empty(StandIns.For(Array.Empty<int>(), new HashSet<int> { 90001 }));
    }

    // The quest that opens a door has to happen at something in that house.
    [Theory]
    [MemberData(nameof(Moves))]
    public void AHousesQuestsCanHappenThereForWhoeverLivesThere(int character, int home)
    {
        var picked = HomeFor(character, home);

        foreach (var id in HomeEvents.QuestsFor(home, character))
        {
            var row = Assert.Single(Events, row => row.Int("ID") == id);
            var wanted = row.Ints("FurnitureID");

            Assert.False(HomeEvents.IsBlocked(id, home, character));
            Assert.True(wanted.Count == 0 || wanted.Concat(StandIns.For(wanted, picked)).Any(StockAnyChapter(home).Contains) || wanted.Any(picked.Contains), $"quest {id} has no furniture in home {home}: {string.Join(", ", wanted)}");
        }
    }

    private static HashSet<int> StockAnyChapter(int home) => Starting.Where(row => row.Int("PlayerSelectId") == home).Select(row => row.Int("FurnitureId")).Append(AtTheDoor).ToHashSet();

    [Theory]
    [MemberData(nameof(Moves))]
    public void NoOtherHousesQuestsComeUp(int character, int home) =>
        Assert.All(HomeEvents.AllQuests.Except(HomeEvents.QuestsFor(home, character)), id => Assert.True(HomeEvents.IsBlocked(id, home, character)));

    // In the unmodded game these go only to the survivor whose home it is. If that changes, the lists are out of date.
    [Fact]
    public void EveryQuestIsOneTheGameHas()
    {
        var ids = Events.Select(row => row.Int("ID")).ToHashSet();

        Assert.All(HomeEvents.AllQuests, id => Assert.Contains(id, ids));
        Assert.All(new[] { 1, 2, 3, 4 }, home => Assert.All(HomeEvents.QuestsFor(home, home), id => Assert.True(IsFor(Events.First(row => row.Int("ID") == id), home), $"quest {id} is not for {home}")));
    }

    [Fact]
    public void EveryKeyIsAnItemAndGoesInFurnitureTheGameHas()
    {
        var items = Dump.Rows("Config_Item").Select(row => row.Int("ID")).ToHashSet();

        foreach (var key in Homes.All.SelectMany(HomeChanges.KeysFor))
        {
            var row = Assert.Single(Starting, row => row.Int("ID") == key.Row);

            Assert.Contains(key.Item, items);
            Assert.Equal(key.ForSurvivor, row.Ints($"ItemIdList_P{key.Home}").Contains(key.Item));
        }
    }

    [Fact]
    public void EveryWarehouseLineBelongsToAQuestAndIsReworded()
    {
        var used = Events.Where(row => HomeEvents.QuestsFor(Homes.WarehouseManager, 0).Contains(row.Int("ID"))).SelectMany(row => new[] { row.Text("EventDes"), row.Text("EventDesTaskEnd") }).ToHashSet();

        Assert.All(HomeTexts.WarehouseQuests, line => Assert.Contains(line.GameKey, used));
    }

    [Fact]
    public void EveryLineTheModChangesIsOneTheGameHas()
    {
        var english = Dump.Texts("en");

        Assert.All(HomeTexts.NormalLines.Concat(HomeTexts.Lines.Concat(HomeTexts.WarehouseQuests).Select(line => line.GameKey)), key => Assert.True(english.ContainsKey(key), key));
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
