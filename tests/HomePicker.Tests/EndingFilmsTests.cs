using HomePicker.Core;
using Xunit;

namespace HomePicker.Tests;

/// <summary>The Veteran's ending films play at the home he lives in, with a clear way out.</summary>
public class EndingFilmsTests
{
    private static readonly FilmPlaces Lighthouse = EndingFilms.In(Homes.Lighthouse)!;

    public static IEnumerable<object[]> OtherHomes() => Homes.All.Where(home => home != Homes.Veteran).Select(home => new object[] { home });

    // What stands within reach of the way out at the lighthouse: x and z of the low corner, then of the high corner.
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
    public void HisOwnHomeKeepsTheGamesPlaces()
    {
        Assert.Null(EndingFilms.In(Homes.Veteran));
        Assert.Null(EndingFilms.In(0));
    }

    [Fact]
    public void AtTheLighthouseHeStandsOnTheTerraceBehindTheFrontRailing()
    {
        var there = EndingFilms.Hold(Lighthouse, EndingFilms.HisWalkway);

        Assert.Equal(5f, there.Y, 3);
        Assert.InRange(there.X, -11.5f, 12.5f);
        Assert.InRange(there.Z, 0.5f, 1.5f);
    }

    [Theory]
    [MemberData(nameof(OtherHomes))]
    public void EveryShotKeepsItsDistanceFromHim(int home)
    {
        var camera = new Spot(-77f, 6.45f, 22.95f);
        var places = EndingFilms.In(home)!;
        var there = EndingFilms.Hold(places, camera);

        Assert.Equal(camera.X - EndingFilms.HisWalkway.X, there.X - places.Stand.X, 3);
        Assert.Equal(camera.Y - EndingFilms.HisWalkway.Y, there.Y - places.Stand.Y, 3);
        Assert.Equal(camera.Z - EndingFilms.HisWalkway.Z, there.Z - places.Stand.Z, 3);
    }

    [Theory]
    [MemberData(nameof(OtherHomes))]
    public void TheWayOutIsAsLongAsTheFilmDrives(int home)
    {
        var way = EndingFilms.In(home)!.WayOut;

        // The film drives about 71 m before it ends.
        Assert.True(Along(way).Count() * Step > 71f);
        Assert.Equal(EndingFilms.WayOutPoints, way.Count);
    }

    [Fact]
    public void NothingStandsInTheWayOutAtTheLighthouse()
    {
        foreach (var (x, z) in Along(Lighthouse.WayOut))
        {
            foreach (var thing in InTheWay)
            {
                var gap = MathF.Sqrt(Square(Outside(x, thing.X0, thing.X1)) + Square(Outside(z, thing.Z0, thing.Z1)));

                Assert.True(gap > HalfWidth, $"{thing.What} is {gap:0.0} m from the way out at {x:0.0}, {z:0.0}");
            }
        }
    }

    [Theory]
    [MemberData(nameof(OtherHomes))]
    public void TheMotorhomePassesCloseToTheCameraWithoutHittingIt(int home)
    {
        var places = EndingFilms.In(home)!;
        var closest = Along(places.WayOut).Min(point => MathF.Sqrt(Square(point.X - places.WayOutCamera.X) + Square(point.Z - places.WayOutCamera.Z)));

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
