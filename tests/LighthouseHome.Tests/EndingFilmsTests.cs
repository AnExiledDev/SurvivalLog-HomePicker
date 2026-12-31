using LighthouseHome.Core;
using Xunit;

namespace LighthouseHome.Tests;

/// <summary>The Veteran's ending films play on the island, clear of what stands in front of the house.</summary>
public class EndingFilmsTests
{
    // Where the game puts him in his own home, on the walkway 5 m up.
    private static readonly Spot HisWalkway = new(-79.3f, 5f, 25.55f);

    // What stands within reach of the way out: x and z of the low corner, then of the high corner.
    private static readonly (string What, float X0, float Z0, float X1, float Z1)[] InTheWay =
    {
        ("the house", -12.1f, 0f, 13f, 14f),
        ("a barrel", 8.4f, -4.6f, 9.1f, -3.8f),
        ("the tent", 15.1f, -6.2f, 19.9f, -2.1f),
        ("a road block", -0.5f, -27.6f, 1.1f, -25.6f),
        ("another road block", -5.1f, -27.1f, -3f, -25.9f),
        ("a tree", -0.5f, -47.4f, 3.2f, -44.2f),
        ("another tree", 6.9f, -47.7f, 11f, -42.3f),
    };

    private const float HalfWidth = 1.95f;

    [Fact]
    public void HeStandsOnTheTerraceBehindTheFrontRailing()
    {
        var there = EndingFilms.Hold(HisWalkway);

        Assert.Equal(5f, there.Y);
        Assert.InRange(there.X, -11.5f, 12.5f);
        Assert.InRange(there.Z, 0.5f, 1.5f);
    }

    [Fact]
    public void EveryShotKeepsItsDistanceFromHim()
    {
        var camera = new Spot(-77f, 6.45f, 22.95f);
        var there = EndingFilms.Hold(HisWalkway);
        var cameraThere = EndingFilms.Hold(camera);

        Assert.Equal(camera.X - HisWalkway.X, cameraThere.X - there.X, 3);
        Assert.Equal(camera.Y, cameraThere.Y);
        Assert.Equal(camera.Z - HisWalkway.Z, cameraThere.Z - there.Z, 3);
    }

    [Fact]
    public void TheWayOutIsAsLongAsTheFilmDrives()
    {
        // The film drives about 71 m before it ends.
        Assert.True(Along(EndingFilms.WayOut).Count() * Step > 71f);

        // The game reads the same number of points.
        Assert.Equal(6, EndingFilms.WayOut.Count);
    }

    [Fact]
    public void NothingStandsInTheWayOut()
    {
        foreach (var (x, z) in Along(EndingFilms.WayOut))
        {
            foreach (var thing in InTheWay)
            {
                var gap = MathF.Sqrt(Square(Outside(x, thing.X0, thing.X1)) + Square(Outside(z, thing.Z0, thing.Z1)));

                Assert.True(gap > HalfWidth, $"{thing.What} is {gap:0.0} m from the way out at {x:0.0}, {z:0.0}");
            }
        }
    }

    [Fact]
    public void TheMotorhomePassesCloseToTheCameraWithoutHittingIt()
    {
        var closest = Along(EndingFilms.WayOut).Min(point => MathF.Sqrt(Square(point.X - EndingFilms.WayOutCamera.X) + Square(point.Z - EndingFilms.WayOutCamera.Z)));

        // At his own home it passes at 3.5 m.
        Assert.InRange(closest, 3f, 4.5f);
    }

    private const float Step = 0.25f;

    /// <summary>A point about every 25 cm on the curve the game drives through the points.</summary>
    private static IEnumerable<(float X, float Z)> Along(IReadOnlyList<(float X, float Z)> points)
    {
        var left = 0f;
        var last = points[0];

        for (var i = 0; i < points.Count - 1; i++)
        {
            var (a, b, c, d) = (points[Math.Max(i - 1, 0)], points[i], points[i + 1], points[Math.Min(i + 2, points.Count - 1)]);

            for (var t = 0f; t <= 1f; t += 0.001f)
            {
                var here = (X: Curve(a.X, b.X, c.X, d.X, t), Z: Curve(a.Z, b.Z, c.Z, d.Z, t));

                left += MathF.Sqrt(Square(here.X - last.X) + Square(here.Z - last.Z));
                last = here;

                if (left < Step) continue;

                left -= Step;

                yield return here;
            }
        }
    }

    private static float Curve(float a, float b, float c, float d, float t) => 0.5f * (2f * b + (c - a) * t + (2f * a - 5f * b + 4f * c - d) * t * t + (3f * b - a - 3f * c + d) * t * t * t);

    private static float Outside(float value, float low, float high) => MathF.Max(0f, MathF.Max(low - value, value - high));

    private static float Square(float value) => value * value;
}
