using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LighthouseHome.Core;

/// <summary>
/// One of the game's small lighthouse checks: its name and its whole code. A null is a byte that changes from build
/// to build (the distance of a jump, a call or a read of game data) and matches anything.
/// </summary>
public sealed record CheckCode(string Method, IReadOnlyList<byte?> Body);

/// <summary>
/// The seven checks the mod answers itself. Each has a jump in its first 14 bytes, so it can't be hooked, and each is
/// small enough to know whole. The code has the places in a save it reads written into it, so when all of it matches,
/// <see cref="SaveChapterAt"/>, <see cref="SaveChallengeAt"/> and <see cref="SaveCharacterAt"/> are right too.
/// When a game update changes a check, nothing matches and the mod leaves the game alone.
/// </summary>
public static class CheckCodes
{
    /// <summary>Where a GameSaveData holds its chapter, its challenge and its character.</summary>
    public const int SaveChapterAt = 0x24;

    public const int SaveChallengeAt = 0x164;
    public const int SaveCharacterAt = 0xB0;

    private const string ClassReady = "48 8B 0D ?? ?? ?? ?? 83 B9 E4 00 00 00 00 75 05 E8 ?? ?? ?? ?? ";
    private const string MetadataReady = "80 3D ?? ?? ?? ?? 00 75 13 48 8D 0D ?? ?? ?? ?? E8 ?? ?? ?? ?? C6 05 ?? ?? ?? ?? 01 ";
    private const string CurrentSave = ClassReady + "33 C9 E8 ?? ?? ?? ?? ";

    public static readonly CheckCode IsBeaconRun = Check("get_IsBeaconRun",
        "48 83 EC 28 " + MetadataReady + CurrentSave + "48 85 C0 74 0F 83 B8 64 01 00 00 02 0F 94 C0 48 83 C4 28 C3 48 83 C4 28 C3");

    public static readonly CheckCode IsBeaconPreNow = Check("IsBeaconPreNow",
        "40 53 48 83 EC 20 " + MetadataReady + CurrentSave + "48 8B D8 48 85 C0 74 2B 83 78 24 01 75 25 " + ClassReady +
        "83 BB 64 01 00 00 02 0F 94 C0 48 83 C4 20 5B C3 32 C0 48 83 C4 20 5B C3");

    public static readonly CheckCode IsBeaconTextNow = Check("IsBeaconTextNow",
        "48 83 EC 28 " + MetadataReady + CurrentSave + "48 85 C0 74 15 83 78 24 01 7C 0F 83 B8 64 01 00 00 02 0F 94 C0 48 83 C4 28 C3 32 C0 48 83 C4 28 C3");

    public static readonly CheckCode IsBeaconHome = Check("IsBeaconHome",
        "83 F9 01 74 05 83 F9 02 75 05 48 85 D2 75 03 32 C0 C3 83 BA 64 01 00 00 02 0F 94 C0 C3");

    public static readonly CheckCode IsBeaconHomeNow = Check("IsBeaconHomeNow",
        "40 53 48 83 EC 20 " + MetadataReady + CurrentSave + "48 8B D8 48 85 C0 75 06 48 83 C4 20 5B C3 48 8B 0D ?? ?? ?? ?? 48 89 7C 24 30 8B 78 24 " +
        "83 B9 E4 00 00 00 00 75 05 E8 ?? ?? ?? ?? 83 FF 01 74 12 83 FF 02 74 0D 48 8B 7C 24 30 32 C0 48 83 C4 20 5B C3 " +
        "83 BB 64 01 00 00 02 48 8B 7C 24 30 0F 94 C0 48 83 C4 20 5B C3");

    public static readonly CheckCode GetCurrentHomeId = Check("GetCurrentHomeId",
        "48 83 EC 28 " + MetadataReady + CurrentSave + "48 85 C0 75 05 48 83 C4 28 C3 48 8B 0D ?? ?? ?? ?? 48 89 5C 24 30 8B 98 B0 00 00 00 48 89 7C 24 20 " +
        "83 B9 E4 00 00 00 00 8B 78 24 75 05 E8 ?? ?? ?? ?? " + MetadataReady + CurrentSave +
        "83 FF 01 74 05 83 FF 02 75 13 48 85 C0 74 0E 83 B8 64 01 00 00 02 75 05 BB 65 00 00 00 48 8B 7C 24 20 8B C3 48 8B 5C 24 30 48 83 C4 28 C3");

    public static readonly CheckCode GetDisasterBlackId = Check("GetDisasterBlackId",
        "48 83 EC 28 " + MetadataReady + ClassReady + MetadataReady + CurrentSave +
        "48 8B C8 48 85 C0 B8 03 00 00 00 74 0F 83 B9 64 01 00 00 02 BA 30 00 00 00 0F 44 C2 48 83 C4 28 C3");

    public static readonly IReadOnlyList<CheckCode> All = new[]
    {
        IsBeaconRun, IsBeaconPreNow, IsBeaconTextNow, IsBeaconHome, IsBeaconHomeNow, GetCurrentHomeId, GetDisasterBlackId,
    };

    /// <returns>Whether <paramref name="code"/> starts with the whole check.</returns>
    public static bool Matches(CheckCode check, ReadOnlySpan<byte> code)
    {
        if (code.Length < check.Body.Count) return false;

        for (var i = 0; i < check.Body.Count; i++)
        {
            if (check.Body[i] is { } known && code[i] != known) return false;
        }

        return true;
    }

    private static CheckCode Check(string method, string body) =>
        new(method, body.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(ParseByte).ToArray());

    private static byte? ParseByte(string text) => text == "??" ? null : byte.Parse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
}

/// <summary>
/// The jump written over the start of a check: <c>jmp [rip+0]</c> and the 8-byte address right after it. It goes
/// anywhere in memory and leaves every register alone, so the mod's method sees the same arguments the check would.
/// </summary>
public static class JumpCode
{
    public const int Length = 14;

    private static readonly byte[] Opcode = { 0xFF, 0x25, 0, 0, 0, 0 };

    public static byte[] To(long address)
    {
        var code = new byte[Length];

        Opcode.CopyTo(code, 0);

        for (var i = 0; i < 8; i++) code[Opcode.Length + i] = (byte)(address >> (8 * i));

        return code;
    }
}
