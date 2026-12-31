using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using LighthouseHome.Core;
using Xunit;

namespace LighthouseHome.Tests;

/// <summary>The seven checks the mod replaces are in the game's code exactly as the mod knows them. Tagged GameBuild so update-check.py runs it after every game update.</summary>
[Trait("Category", "GameBuild")]
public class CheckCodesGameBuildTests
{
    private static readonly byte[] Game = File.ReadAllBytes(Repo.Above("game-ref", "GameAssembly.dll"));

    public static IEnumerable<object[]> Checks() => CheckCodes.All.Select(check => new object[] { check.Method });

    [Theory]
    [MemberData(nameof(Checks))]
    public void TheGameHasTheCheckExactlyOnce(string method)
    {
        var check = CheckCodes.All.Single(candidate => candidate.Method == method);

        Assert.Single(PlacesOf(check));
    }

    // The game keeps this class's methods next to each other, so a match far from the others is some other method.
    [Fact]
    public void TheChecksAreNextToEachOther()
    {
        var places = CheckCodes.All.Select(check => PlacesOf(check).Single()).ToList();

        Assert.InRange(places.Max() - places.Min(), 1, 0x2000);
        Assert.All(places, place => Assert.True(place % 16 == 0));
        Assert.Equal(places.Count, places.Distinct().Count());
    }

    [Theory]
    [MemberData(nameof(Checks))]
    public void TheJumpFitsInTheCheck(string method)
    {
        Assert.True(CheckCodes.All.Single(check => check.Method == method).Body.Count >= JumpCode.Length);
    }

    [Fact]
    public void AChangedByteStopsTheMatchAndAMovedAddressDoesNot()
    {
        var check = CheckCodes.IsBeaconHome;
        var code = check.Body.Select(value => value ?? 0x55).ToArray();

        Assert.True(CheckCodes.Matches(check, code));
        code[^1] ^= 1;
        Assert.False(CheckCodes.Matches(check, code));
        Assert.False(CheckCodes.Matches(check, code.AsSpan(0, 10)));

        var withCall = CheckCodes.IsBeaconRun.Body.Select(value => value ?? 0x55).ToArray();

        Assert.True(CheckCodes.Matches(CheckCodes.IsBeaconRun, withCall));
    }

    [Fact]
    public void TheJumpHoldsTheAddressRightAfterIt()
    {
        Assert.Equal(new byte[] { 0xFF, 0x25, 0, 0, 0, 0, 0x88, 0x77, 0x66, 0x55, 0x44, 0x33, 0x22, 0x11 }, JumpCode.To(0x1122334455667788));
    }

    // The mod finds each check by its name and takes it only when there is one of that name.
    [Fact]
    public void EachCheckHasOneMethodInfo()
    {
        using var pe = new PEReader(File.OpenRead(Repo.Above("game-ref", "BepInEx", "interop", "HotUpdate.dll")));
        var md = pe.GetMetadataReader();
        var type = md.TypeDefinitions.Select(md.GetTypeDefinition).Single(candidate => md.GetString(candidate.Name) == "ChallengeHomeRules");
        var fields = type.GetFields().Select(field => md.GetString(md.GetFieldDefinition(field).Name)).ToList();

        Assert.All(CheckCodes.All.Select(check => check.Method).Append("get_CurrentSave"), method => Assert.Single(fields, field => field.StartsWith("NativeMethodInfoPtr_" + method + "_")));
    }

    private static List<int> PlacesOf(CheckCode check)
    {
        var start = check.Body.TakeWhile(value => value != null).Select(value => value!.Value).ToArray();
        var places = new List<int>();

        for (var at = 0; ; at++)
        {
            var next = Game.AsSpan(at).IndexOf(start);

            if (next < 0) return places;

            at += next;

            if (CheckCodes.Matches(check, Game.AsSpan(at))) places.Add(at);
        }
    }
}
