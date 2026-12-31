using System;
using System.Collections.Generic;

namespace HomePicker.Core;

/// <summary>A place in the world, for a camera or an actor.</summary>
public readonly record struct Spot(float X, float Y, float Z);

/// <summary>Where the Veteran's two ending films play when he lives in this home.</summary>
/// <param name="Stand">Where he stands in the film where he stays and holds the line.</param>
/// <param name="WayOut">The motorhome's way out in the film where he leaves.</param>
/// <param name="WayOutCamera">The camera beside the road that watches it go.</param>
public sealed record FilmPlaces(Spot Stand, IReadOnlyList<(float X, float Z)> WayOut, Spot WayOutCamera);

/// <summary>
/// The game films both of the Veteran's endings at fixed places around his own home. In any other home they play
/// there.
/// </summary>
public static class EndingFilms
{
    /// <summary>Where he stands in his own home: on the walkway, 5 m up. He looks out over the street, toward lower Z.</summary>
    public static readonly Spot HisWalkway = new(-79.3f, 5f, 25.55f);

    /// <summary>The motorhome's way out always has this many points, like the game's.</summary>
    public const int WayOutPoints = 6;

    private static readonly IReadOnlyDictionary<int, FilmPlaces> Places = new Dictionary<int, FilmPlaces>
    {
        // On the second floor, looking out over the street. The motorhome goes east down it.
        [Homes.WageSlave] = new(new Spot(-22.5f, 5f, 5.6f),
            new[] { (-29.5f, 0.5f), (-29.2f, -5f), (-25.5f, -9.6f), (-17f, -12f), (10f, -12f), (60f, -12f) }, new Spot(-9f, 1.9f, -15.5f)),

        // The same street, from her second floor. The motorhome goes west.
        [Homes.Student] = new(new Spot(3.5f, 5.05f, 8.3f),
            new[] { (-6f, 0.5f), (-6.3f, -4f), (-9.5f, -8.5f), (-18f, -10.2f), (-45f, -10.2f), (-83f, -10.2f) }, new Spot(-21f, 1.9f, -13.8f)),

        // On the roof terrace of the warehouse. The motorhome leaves through the truck gate.
        [Homes.WarehouseManager] = new(new Spot(8.1f, 7.1f, -20.7f),
            new[] { (31.5f, -10.6f), (37f, -10.6f), (42f, -9f), (44.5f, -2f), (44.5f, 25f), (44.5f, 75f) }, new Spot(47.9f, 1.9f, 6f)),

        // On the terrace at the front railing. The motorhome drives over the sand bar and off across the mainland.
        [Homes.Lighthouse] = new(new Spot(0.5f, 5f, 0.8f),
            new[] { (6f, -6.5f), (5.6f, -12f), (4.6f, -20f), (3.6f, -28f), (-9f, -45f), (-22f, -75f) }, new Spot(7f, 1.9f, -29.5f)),
    };

    /// <returns>Null for his own home, where the game's places are right.</returns>
    public static FilmPlaces? In(int home) => Places.GetValueOrDefault(home);

    /// <summary>
    /// Where a camera, or what it looks at, belongs. It keeps its place around him, so every shot looks the way the
    /// game made it.
    /// </summary>
    /// <param name="places">Where the film plays.</param>
    /// <param name="atHisHome">The game's place for it.</param>
    public static Spot Hold(FilmPlaces places, Spot atHisHome)
    {
        ArgumentNullException.ThrowIfNull(places);

        return new Spot(
            places.Stand.X + atHisHome.X - HisWalkway.X,
            places.Stand.Y + atHisHome.Y - HisWalkway.Y,
            places.Stand.Z + atHisHome.Z - HisWalkway.Z);
    }
}
