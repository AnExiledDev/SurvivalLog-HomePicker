using System.Collections.Generic;
using System.Linq;

namespace LighthouseHome.Core;

/// <summary>One more point on the lighthouse map. The game reads points by name.</summary>
public sealed record HomePoint(string Name, float X, float Y, float Z, float Yaw);

/// <summary>
/// One piece of a character's own furniture, set up at the lighthouse because their events or quests use it.
/// </summary>
/// <param name="Id">The row's id in the game's table of starting furniture. Never reuse one.</param>
/// <param name="CopyOf">The game's row for the same piece in the character's own home.</param>
/// <param name="FurnitureId">What the piece is.</param>
/// <param name="Character">Whose it is, 1 to 4.</param>
/// <param name="Placing">One of <see cref="Pieces.OnPoint"/> and <see cref="Pieces.OnSpot"/>.</param>
/// <param name="Point">The point or building spot it stands on.</param>
/// <param name="Map">The floor: 1 ground floor, 102 second floor.</param>
public sealed record Piece(int Id, int CopyOf, int FurnitureId, int Character, int Placing, string Point, int Map);

public static class Pieces
{
    /// <summary>Stands on a map point.</summary>
    public const int OnPoint = 1;

    /// <summary>Stands on a building spot, so the player can take it down and build there.</summary>
    public const int OnSpot = 2;

    /// <summary>The characters who can live at the lighthouse. The cat (5) can't: none of this furniture is his.</summary>
    public static bool CanLiveThere(int character) => character is >= 1 and <= 4;

    private const int GroundFloor = 1;
    private const int SecondFloor = 102;

    /// <summary>Outside the second floor window, where the basket for the neighbor hangs.</summary>
    public static readonly HomePoint BasketPoint = new("LighthouseHome_Basket", 12.3f, 5f, 9f, 90f);

    /// <summary>The dock yard, where the Veteran's RV is rebuilt.</summary>
    public static readonly HomePoint RvPoint = new("LighthouseHome_Rv", -15.65f, 0f, 16.65f, 0f);

    /// <summary>The west yard behind the dock yard gate, where the Veteran's missile truck is rebuilt.</summary>
    public static readonly HomePoint TruckPoint = new("LighthouseHome_Truck", -30.15f, 0f, 15f, 0f);

    public static readonly IReadOnlyList<HomePoint> Points = new[] { BasketPoint, RvPoint, TruckPoint };

    public static readonly IReadOnlyList<Piece> All = new[]
    {
        // The Wage Slave: a plant, a pile of books and the basket.
        new Piece(9_700_001, 9065, 9065, 1, OnSpot, "BeaconIsland1FPos22", GroundFloor),
        new Piece(9_700_002, 9066, 9066, 1, OnSpot, "BeaconIsland1FPos42", GroundFloor),
        new Piece(9_700_003, 9295, 80011, 1, OnPoint, BasketPoint.Name, SecondFloor),

        // The Student: a plant, books, the radio, the basket and the rooftop equipment.
        new Piece(9_700_011, 9325, 80041, 2, OnSpot, "BeaconIsland1FPos41", GroundFloor),
        new Piece(9_700_012, 9334, 80050, 2, OnSpot, "BeaconIsland1FPos46", GroundFloor),
        new Piece(9_700_013, 9300, 80016, 2, OnSpot, "BeaconIsland1FPos79", GroundFloor),
        new Piece(9_700_014, 10059, 9298, 2, OnPoint, BasketPoint.Name, SecondFloor),
        new Piece(9_700_015, 9391, 80105, 2, OnSpot, "BeaconIsland2FPos40", SecondFloor),

        // The Warehouse Manager: a plant and books.
        new Piece(9_700_021, 9522, 367, 3, OnSpot, "BeaconIsland1FPos22", GroundFloor),
        new Piece(9_700_022, 9563, 408, 3, OnSpot, "BeaconIsland1FPos46", GroundFloor),

        // The Veteran: the plan board, the camp radio and the two wrecks he rebuilds.
        new Piece(9_700_031, 11310, 90463, 4, OnSpot, "BeaconIsland1FPos45", GroundFloor),
        new Piece(9_700_032, 11318, 90471, 4, OnSpot, "BeaconIsland2FPos13", SecondFloor),
        new Piece(9_700_033, 11304, 71006, 4, OnPoint, RvPoint.Name, GroundFloor),
        new Piece(9_700_034, 11303, 71005, 4, OnPoint, TruckPoint.Name, GroundFloor),
    };

    /// <summary>The pieces this character has at the lighthouse.</summary>
    public static IEnumerable<Piece> Of(int character) => All.Where(piece => piece.Character == character);
}
