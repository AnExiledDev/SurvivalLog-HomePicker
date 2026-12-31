using System.Collections.Generic;
using System.Linq;

namespace HomePicker.Core;

/// <summary>One more point on a home's map. The game reads points by name.</summary>
public sealed record HomePoint(int Home, string Name, float X, float Y, float Z, float Yaw);

/// <summary>
/// One piece of a survivor's own furniture, set up in another home because their events or quests use it.
/// </summary>
/// <param name="Id">The row's id in the game's table of starting furniture. Never reuse one.</param>
/// <param name="CopyOf">The game's row for the same piece in the home it comes from.</param>
/// <param name="FurnitureId">What the piece is.</param>
/// <param name="Home">The home it is set up in.</param>
/// <param name="Character">Whose it is, 1 to 4.</param>
/// <param name="Placing">One of <see cref="Pieces.OnPoint"/> and <see cref="Pieces.OnSpot"/>.</param>
/// <param name="Point">The point or building spot it stands on.</param>
/// <param name="Map">The floor: 1 ground floor, 102 second floor.</param>
public sealed record Piece(int Id, int CopyOf, int FurnitureId, int Home, int Character, int Placing, string Point, int Map);

/// <summary>A piece of the home's own that becomes the survivor's version of it, in the same place.</summary>
/// <param name="Row">The game's row of starting furniture.</param>
public sealed record PieceSwap(int Home, int Character, int Row, int FurnitureId);

/// <summary>A building spot one of our pieces stands on, so nothing can be built there.</summary>
public sealed record CoveredSpot(int Home, int Character, string Spot);

public static class Pieces
{
    /// <summary>Stands on a map point.</summary>
    public const int OnPoint = 1;

    /// <summary>Stands on a building spot, so the player can take it down and build there.</summary>
    public const int OnSpot = 2;

    private const int GroundFloor = 1;
    private const int SecondFloor = 102;

    // The basket for the neighbor hangs outside, by a window or a railing. The wrecks stand where the Veteran can
    // drive them out.
    private static readonly HomePoint BasketPoint = new(Homes.Lighthouse, "LighthouseHome_Basket", 12.3f, 5f, 9f, 90f);
    private static readonly HomePoint RvPoint = new(Homes.Lighthouse, "LighthouseHome_Rv", -15.65f, 0f, 16.65f, 0f);
    private static readonly HomePoint TruckPoint = new(Homes.Lighthouse, "LighthouseHome_Truck", -30.15f, 0f, 15f, 0f);
    private static readonly HomePoint WageSlaveRv = new(Homes.WageSlave, "LighthouseHome_1_Rv", -39.25f, 0f, 25.3f, 90f);
    private static readonly HomePoint WageSlaveTruck = new(Homes.WageSlave, "LighthouseHome_1_Truck", -29.25f, 0f, 25.05f, -90f);
    private static readonly HomePoint StudentRv = new(Homes.Student, "LighthouseHome_2_Rv", 0f, 0f, 23f, 90f);
    private static readonly HomePoint StudentTruck = new(Homes.Student, "LighthouseHome_2_Truck", -6.5f, 0f, 24f, 180f);
    private static readonly HomePoint WarehouseBasket = new(Homes.WarehouseManager, "LighthouseHome_3_Basket", 6.25f, 7.1f, -20.5f, 180f);
    private static readonly HomePoint WarehouseRv = new(Homes.WarehouseManager, "LighthouseHome_3_Rv", 0.5f, 0f, -0.4f, 0f);
    private static readonly HomePoint WarehouseTruck = new(Homes.WarehouseManager, "LighthouseHome_3_Truck", 18.5f, 0f, -10.4f, 90f);
    private static readonly HomePoint VeteranBasket = new(Homes.Veteran, "LighthouseHome_4_Basket", -82.3f, 5f, 25.8f, 180f);

    private static readonly IReadOnlyList<HomePoint> Points = new[]
    {
        BasketPoint, RvPoint, TruckPoint, WageSlaveRv, WageSlaveTruck, StudentRv, StudentTruck, WarehouseBasket, WarehouseRv, WarehouseTruck, VeteranBasket,
    };

    public static readonly IReadOnlyList<Piece> All = new[]
    {
        // At the lighthouse. The Wage Slave: a plant, a pile of books and the basket.
        new Piece(9_700_001, 9065, 9065, Homes.Lighthouse, 1, OnSpot, "BeaconIsland1FPos22", GroundFloor),
        new Piece(9_700_002, 9066, 9066, Homes.Lighthouse, 1, OnSpot, "BeaconIsland1FPos42", GroundFloor),
        new Piece(9_700_003, 9295, 80011, Homes.Lighthouse, 1, OnPoint, BasketPoint.Name, SecondFloor),

        // The Student: a plant, books, the radio, the basket and the rooftop equipment.
        new Piece(9_700_011, 9325, 80041, Homes.Lighthouse, 2, OnSpot, "BeaconIsland1FPos41", GroundFloor),
        new Piece(9_700_012, 9334, 80050, Homes.Lighthouse, 2, OnSpot, "BeaconIsland1FPos46", GroundFloor),
        new Piece(9_700_013, 9300, 80016, Homes.Lighthouse, 2, OnSpot, "BeaconIsland1FPos79", GroundFloor),
        new Piece(9_700_014, 10059, 9298, Homes.Lighthouse, 2, OnPoint, BasketPoint.Name, SecondFloor),
        new Piece(9_700_015, 9391, 80105, Homes.Lighthouse, 2, OnSpot, "BeaconIsland2FPos40", SecondFloor),

        // The Warehouse Manager: a plant and books.
        new Piece(9_700_021, 9522, 367, Homes.Lighthouse, 3, OnSpot, "BeaconIsland1FPos22", GroundFloor),
        new Piece(9_700_022, 9563, 408, Homes.Lighthouse, 3, OnSpot, "BeaconIsland1FPos46", GroundFloor),

        // The Veteran: the plan board, the camp radio and the two wrecks he rebuilds.
        new Piece(9_700_031, 11310, 90463, Homes.Lighthouse, 4, OnSpot, "BeaconIsland1FPos45", GroundFloor),
        new Piece(9_700_032, 11318, 90471, Homes.Lighthouse, 4, OnSpot, "BeaconIsland2FPos13", SecondFloor),
        new Piece(9_700_033, 11304, 71006, Homes.Lighthouse, 4, OnPoint, RvPoint.Name, GroundFloor),
        new Piece(9_700_034, 11303, 71005, Homes.Lighthouse, 4, OnPoint, TruckPoint.Name, GroundFloor),

        // The Student in the Wage Slave's home: her plant, her radio and the rooftop equipment.
        new Piece(9_701_201, 9325, 80041, Homes.WageSlave, 2, OnSpot, "HomeBuildingPos42", GroundFloor),
        new Piece(9_701_202, 9300, 80016, Homes.WageSlave, 2, OnSpot, "HomeBuildingPos18", GroundFloor),
        new Piece(9_701_203, 9391, 80105, Homes.WageSlave, 2, OnSpot, "HomesecondfloorPos22", SecondFloor),

        // The Warehouse Manager there: a tool cabinet and a storage cabinet.
        new Piece(9_701_301, 9561, 406, Homes.WageSlave, 3, OnSpot, "HomeBuildingPos33", GroundFloor),
        new Piece(9_701_302, 9538, 383, Homes.WageSlave, 3, OnSpot, "HomeBuildingPos34", GroundFloor),

        // The Veteran there: the plan board, the camp radio and the two wrecks he rebuilds, in the back yard.
        new Piece(9_701_401, 11310, 90463, Homes.WageSlave, 4, OnSpot, "HomeBuildingPos43", GroundFloor),
        new Piece(9_701_402, 11318, 90471, Homes.WageSlave, 4, OnSpot, "HomeBuildingPos18", GroundFloor),
        new Piece(9_701_403, 11304, 71006, Homes.WageSlave, 4, OnPoint, WageSlaveRv.Name, GroundFloor),
        new Piece(9_701_404, 11303, 71005, Homes.WageSlave, 4, OnPoint, WageSlaveTruck.Name, GroundFloor),

        // The Warehouse Manager in the Student's home.
        new Piece(9_702_301, 9561, 406, Homes.Student, 3, OnSpot, "NeighborGirlBuildingPos15", GroundFloor),
        new Piece(9_702_302, 9538, 383, Homes.Student, 3, OnSpot, "NeighborGirlBuildingPos47", GroundFloor),

        // The Veteran there.
        new Piece(9_702_401, 11310, 90463, Homes.Student, 4, OnSpot, "NeighborGirlBuildingPos54", GroundFloor),
        new Piece(9_702_402, 11318, 90471, Homes.Student, 4, OnSpot, "NeighborGirlBuildingPos29", GroundFloor),
        new Piece(9_702_403, 11304, 71006, Homes.Student, 4, OnPoint, StudentRv.Name, GroundFloor),
        new Piece(9_702_404, 11303, 71005, Homes.Student, 4, OnPoint, StudentTruck.Name, GroundFloor),

        // The Wage Slave in the warehouse: the basket.
        new Piece(9_703_101, 9295, 80011, Homes.WarehouseManager, 1, OnPoint, WarehouseBasket.Name, SecondFloor),

        // The Student there: her plant, her radio, the rooftop equipment and the basket.
        new Piece(9_703_201, 9325, 80041, Homes.WarehouseManager, 2, OnSpot, "WarehousePos36", GroundFloor),
        new Piece(9_703_202, 9300, 80016, Homes.WarehouseManager, 2, OnSpot, "WarehousePos81", GroundFloor),
        new Piece(9_703_203, 9391, 80105, Homes.WarehouseManager, 2, OnSpot, "WarehousePos60", GroundFloor),
        new Piece(9_703_204, 10059, 9298, Homes.WarehouseManager, 2, OnPoint, WarehouseBasket.Name, SecondFloor),

        // The Veteran there, with the wrecks inside the halls.
        new Piece(9_703_401, 11310, 90463, Homes.WarehouseManager, 4, OnSpot, "WarehousePos105", GroundFloor),
        new Piece(9_703_402, 11318, 90471, Homes.WarehouseManager, 4, OnSpot, "WarehousePos81", GroundFloor),
        new Piece(9_703_403, 11304, 71006, Homes.WarehouseManager, 4, OnPoint, WarehouseRv.Name, GroundFloor),
        new Piece(9_703_404, 11303, 71005, Homes.WarehouseManager, 4, OnPoint, WarehouseTruck.Name, GroundFloor),

        // The Wage Slave in the Veteran's home: the basket, a bathtub and a pile of books.
        new Piece(9_704_101, 9295, 80011, Homes.Veteran, 1, OnPoint, VeteranBasket.Name, SecondFloor),
        new Piece(9_704_102, 9073, 9073, Homes.Veteran, 1, OnSpot, "Veterans1FPos66", GroundFloor),
        new Piece(9_704_103, 9066, 9066, Homes.Veteran, 1, OnSpot, "Veterans1FPos77", GroundFloor),

        // The Student there: her plant, her radio, the rooftop equipment, books, a bathtub and the basket.
        new Piece(9_704_201, 9325, 80041, Homes.Veteran, 2, OnSpot, "Veterans1FPos69", GroundFloor),
        new Piece(9_704_202, 9300, 80016, Homes.Veteran, 2, OnSpot, "Veterans1FPos17", GroundFloor),
        new Piece(9_704_203, 9391, 80105, Homes.Veteran, 2, OnSpot, "Veterans2FPos35", SecondFloor),
        new Piece(9_704_204, 9334, 80050, Homes.Veteran, 2, OnSpot, "Veterans1FPos80", GroundFloor),
        new Piece(9_704_205, 9323, 80039, Homes.Veteran, 2, OnSpot, "Veterans1FPos76", GroundFloor),
        new Piece(9_704_206, 10059, 9298, Homes.Veteran, 2, OnPoint, VeteranBasket.Name, SecondFloor),

        // The Warehouse Manager there: books, a shower and a storage cabinet.
        new Piece(9_704_301, 9563, 408, Homes.Veteran, 3, OnSpot, "Veterans1FPos80", GroundFloor),
        new Piece(9_704_302, 9582, 427, Homes.Veteran, 3, OnSpot, "Veterans1FPos76", GroundFloor),
        new Piece(9_704_303, 9538, 383, Homes.Veteran, 3, OnSpot, "Veterans1FPos69", GroundFloor),
    };

    /// <summary>The baskets. The game looks for a different one when the Student lives in the house.</summary>
    public static readonly IReadOnlyList<PieceSwap> Swaps = new[]
    {
        new PieceSwap(Homes.WageSlave, Homes.Student, 9295, 9298),
        new PieceSwap(Homes.Student, Homes.WageSlave, 10059, 80011),
    };

    /// <summary>The missile truck stands on one spot of each back yard.</summary>
    public static readonly IReadOnlyList<CoveredSpot> Covered = new[]
    {
        new CoveredSpot(Homes.WageSlave, Homes.Veteran, "HomeBuildingPos70"),
        new CoveredSpot(Homes.Student, Homes.Veteran, "NeighborGirlBuildingPos70"),
    };

    /// <summary>The pieces this survivor has in this home.</summary>
    public static IEnumerable<Piece> Of(int home, int character) => All.Where(piece => piece.Home == home && piece.Character == character);

    public static IEnumerable<HomePoint> PointsOf(int home) => Points.Where(point => point.Home == home);
}
