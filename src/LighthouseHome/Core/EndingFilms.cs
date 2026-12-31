using System.Collections.Generic;

namespace LighthouseHome.Core;

/// <summary>A place in the world, for a camera or an actor.</summary>
public readonly record struct Spot(float X, float Y, float Z)
{
    public Spot Moved(float x, float z) => new(X + x, Y, Z + z);
}

/// <summary>
/// Where the Veteran's two ending films play at the lighthouse. The game films both at fixed places around his own
/// home, which are out at sea on this map.
/// </summary>
public static class EndingFilms
{
    // From his walkway at home to the front railing of the lighthouse's terrace. The whole film moves by this much,
    // so every shot looks the way the game made it.
    private const float HoldX = 79.8f;
    private const float HoldZ = -24.75f;

    /// <summary>Where a point of the film where he stays and holds the line belongs at the lighthouse.</summary>
    public static Spot Hold(Spot atHisHome) => atHisHome.Moved(HoldX, HoldZ);

    /// <summary>The motorhome's way out: from the front door, over the sand bar and off across the mainland.</summary>
    public static readonly IReadOnlyList<(float X, float Z)> WayOut = new[]
    {
        (6f, -6.5f),
        (5.6f, -12f),
        (4.6f, -20f),
        (3.6f, -28f),
        (-9f, -45f),
        (-22f, -75f),
    };

    /// <summary>The camera that watches it leave, beside the sand bar.</summary>
    public static readonly Spot WayOutCamera = new(7f, 1.9f, -29.5f);
}
