using System.Collections.Generic;

namespace LighthouseHome.Core;

/// <summary>A place on the floor where a trap can be set.</summary>
/// <param name="Id">The row's id in the game's table of trap spots. Never reuse one.</param>
/// <param name="Name">The spot's name. Saves keep it for every trap that is set, so never change one.</param>
/// <param name="Map">The floor: 1 ground floor, 101 basement, 102 second floor.</param>
/// <param name="Room">The kind of room, which decides what a trap there can catch.</param>
public sealed record TrapSpot(int Id, string Name, int Map, int Room, float X, float Y, float Z);

/// <summary>
/// The game has no trap spots at the lighthouse, so traps couldn't be set there at all. These are open pieces of
/// floor, away from walls and building spots, about as many as the other homes have.
/// </summary>
public static class TrapSpots
{
    private const int GroundFloor = 1;
    private const int Basement = 101;
    private const int SecondFloor = 102;

    private const float GroundHeight = 0f;
    private const float BasementHeight = -38.65f;
    private const float SecondFloorHeight = 5f;

    public static readonly IReadOnlyList<TrapSpot> All = new[]
    {
        Ground(1, RoomKind.GroundFloor, -2.7f, 2.6f),
        Ground(2, RoomKind.GroundFloor, -10.6f, 11.9f),
        Ground(3, RoomKind.GroundFloor, 7.2f, 10.8f),
        Ground(4, RoomKind.GroundFloor, 7.2f, 5.9f),
        Ground(5, RoomKind.GroundFloor, 5.8f, 2.7f),
        Ground(6, RoomKind.GroundFloor, 3.5f, 18.6f),
        Ground(7, RoomKind.Outside, -13.2f, 7.6f),
        Ground(8, RoomKind.Outside, -18.6f, 21.2f),
        Ground(9, RoomKind.Outside, -19.8f, 9.6f),
        Ground(10, RoomKind.Outside, -29.6f, 10.6f),

        Upstairs(11, RoomKind.SecondFloor, 0.6f, 10.2f),
        Upstairs(12, RoomKind.SecondFloor, 8.4f, 10.3f),
        Upstairs(13, RoomKind.SecondFloor, 3.4f, 19.9f),
        Upstairs(14, RoomKind.SecondFloor, -1.6f, 22.9f),
        Upstairs(15, RoomKind.Terrace, -4.7f, 9.4f),
        Upstairs(16, RoomKind.Terrace, 4.4f, 4f),
        Upstairs(17, RoomKind.Terrace, 11.4f, 10.6f),
        Upstairs(18, RoomKind.Terrace, -0.2f, 1.6f),

        Below(19, -2.7f, 9.2f),
        Below(20, 0.9f, 3.4f),
        Below(21, 5.3f, 4.4f),
        Below(22, -6.6f, 3.6f),
        Below(23, 0.9f, -0.4f),
    };

    private static TrapSpot Ground(int number, int room, float x, float z) => Spot(number, GroundFloor, room, x, GroundHeight, z);

    private static TrapSpot Upstairs(int number, int room, float x, float z) => Spot(number, SecondFloor, room, x, SecondFloorHeight, z);

    private static TrapSpot Below(int number, float x, float z) => Spot(number, Basement, RoomKind.Basement, x, BasementHeight, z);

    private static TrapSpot Spot(int number, int map, int room, float x, float y, float z) => new(9_700_100 + number, $"LighthouseHome_Trap{number:00}", map, room, x, y, z);
}

/// <summary>The game's numbers for kinds of room.</summary>
public static class RoomKind
{
    public const int GroundFloor = 1;
    public const int Basement = 2;
    public const int SecondFloor = 3;
    public const int Terrace = 4;
    public const int Outside = 8;
}
