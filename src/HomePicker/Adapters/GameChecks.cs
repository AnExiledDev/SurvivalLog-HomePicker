using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using ExiledToolkit;
using GameCore.HotUpdate;
using HomePicker.Core;

namespace HomePicker.Adapters;

/// <summary>
/// Answers seven of the game's lighthouse checks with the mod's own methods (see <see cref="CheckCodes"/> for why they
/// can't be hooked). Each check is found by name from its il2cpp method info. All seven have to match before any is
/// changed, and the change is a jump written over the check's start while the plugin loads, before a save can be
/// open. The game's code after the jump is never run again.
/// </summary>
internal static unsafe class GameChecks
{
    private const uint ExecuteReadWrite = 0x40;
    private const string MethodInfoPrefix = "NativeMethodInfoPtr_";

    private static delegate* unmanaged<IntPtr, IntPtr> _currentSave;

    // One count per thread, so a question on the main thread never changes an answer on another.
    [ThreadStatic]
    private static int _asksAboutHome;

    /// <summary>True once every check is the mod's. Until then the lighthouse can't be offered.</summary>
    public static bool IsInPlace { get; private set; }

    /// <summary>Called around the few game methods that ask "is this the challenge" but mean "is this the lighthouse".</summary>
    public static void EnterHomeQuestion() => _asksAboutHome++;

    public static void LeaveHomeQuestion() => _asksAboutHome = Math.Max(0, _asksAboutHome - 1);

    /// <summary>What the checks need to know about the save that is open, or null without one.</summary>
    public static SaveFacts? CurrentFacts() => FactsOf(_currentSave(IntPtr.Zero));

    /// <returns>Whether all seven checks were changed. When false, none was.</returns>
    public static bool Apply(Action<string> write, Action<string> writeError)
    {
        var undo = new Stack<(IntPtr Start, byte[] Code)>();

        try
        {
            var answers = new (CheckCode Check, IntPtr Answer)[]
            {
                (CheckCodes.IsBeaconRun, (IntPtr)(delegate* unmanaged<IntPtr, byte>)&IsBeaconRun),
                (CheckCodes.IsBeaconPreNow, (IntPtr)(delegate* unmanaged<IntPtr, byte>)&IsBeaconPreNow),
                (CheckCodes.IsBeaconTextNow, (IntPtr)(delegate* unmanaged<IntPtr, byte>)&IsBeaconTextNow),
                (CheckCodes.IsBeaconHome, (IntPtr)(delegate* unmanaged<int, IntPtr, IntPtr, byte>)&IsBeaconHome),
                (CheckCodes.IsBeaconHomeNow, (IntPtr)(delegate* unmanaged<IntPtr, byte>)&IsBeaconHomeNow),
                (CheckCodes.GetCurrentHomeId, (IntPtr)(delegate* unmanaged<IntPtr, int>)&GetCurrentHomeId),
                (CheckCodes.GetDisasterBlackId, (IntPtr)(delegate* unmanaged<IntPtr, int>)&GetDisasterBlackId),
            };

            var currentSave = MethodStart("get_CurrentSave");
            var starts = answers.Select(answer => MethodStart(answer.Check.Method)).ToArray();

            if (currentSave == IntPtr.Zero || starts.Contains(IntPtr.Zero))
            {
                writeError("could not find the game's lighthouse checks (a game update?), so the lighthouse can't be picked");

                return false;
            }

            var changed = answers.Where((answer, i) => !CheckCodes.Matches(answer.Check, Read(starts[i], answer.Check.Body.Count))).Select(answer => answer.Check.Method).ToList();

            if (changed.Count > 0)
            {
                writeError($"the game's code for {string.Join(", ", changed)} is not the code this mod knows (a game update?), so the lighthouse can't be picked");

                return false;
            }

            _currentSave = (delegate* unmanaged<IntPtr, IntPtr>)currentSave;

            for (var i = 0; i < answers.Length; i++)
            {
                undo.Push((starts[i], Read(starts[i], JumpCode.Length)));
                Write(starts[i], JumpCode.To((long)answers[i].Answer), write);
            }

            foreach (var (check, _) in answers) Claims.ChangedBytes(Plugin.Guid, typeof(ChallengeHomeRules), check.Method, 0, JumpCode.Length);

            IsInPlace = true;
            write("the game's seven lighthouse checks now know about lighthouse homes");

            return true;
        }
        catch (Exception ex)
        {
            writeError("could not change the game's lighthouse checks, so the lighthouse can't be picked: " + ex);
            PutBack(undo, writeError);

            return IsInPlace;
        }
    }

    /// <summary>Some of the checks changed and some not would load half a lighthouse.</summary>
    private static void PutBack(Stack<(IntPtr Start, byte[] Code)> undo, Action<string> writeError)
    {
        if (IsInPlace) return;

        foreach (var (start, code) in undo)
        {
            try
            {
                // The write that failed never changed anything.
                if (!Read(start, code.Length).SequenceEqual(code)) Write(start, code, writeError);
            }
            catch (Exception ex)
            {
                writeError("could not put one of the game's lighthouse checks back, so restart the game: " + ex);
            }
        }
    }

    // The game calls these in place of its own checks. The last argument is il2cpp's method info, which nothing uses.
    // An exception must never leave them, and HomeSaves.HomeOf, the only part that could throw, catches its own.

    [UnmanagedCallersOnly]
    private static byte IsBeaconRun(IntPtr method) => Bool(HomeRules.IsChallengeRun(CurrentFacts(), _asksAboutHome > 0));

    [UnmanagedCallersOnly]
    private static byte IsBeaconPreNow(IntPtr method) => Bool(HomeRules.IsBeforeDisasterNow(CurrentFacts()));

    [UnmanagedCallersOnly]
    private static byte IsBeaconTextNow(IntPtr method) => Bool(HomeRules.UsesLighthouseText(CurrentFacts()));

    [UnmanagedCallersOnly]
    private static byte IsBeaconHome(int chapter, IntPtr save, IntPtr method) => Bool(HomeRules.IsHome(chapter, FactsOf(save)));

    [UnmanagedCallersOnly]
    private static byte IsBeaconHomeNow(IntPtr method) => Bool(HomeRules.IsHomeNow(CurrentFacts()));

    [UnmanagedCallersOnly]
    private static int GetCurrentHomeId(IntPtr method) => HomeRules.CurrentHome(CurrentFacts());

    [UnmanagedCallersOnly]
    private static int GetDisasterBlackId(IntPtr method) => HomeRules.DisasterText(CurrentFacts());

    private static byte Bool(bool value) => value ? (byte)1 : (byte)0;

    /// <summary>Some checks run many times a frame (every zombie picking a target), so this reads the save's memory and makes no objects.</summary>
    private static SaveFacts? FactsOf(IntPtr save) => save == IntPtr.Zero
        ? null
        : new SaveFacts(
            *(int*)(save + CheckCodes.SaveChapterAt),
            *(int*)(save + CheckCodes.SaveChallengeAt),
            *(int*)(save + CheckCodes.SaveCharacterAt),
            HomeSaves.HomeOf(save));

    /// <returns>Where the check's code starts, or zero when the interop has no single method info for it.</returns>
    private static IntPtr MethodStart(string method)
    {
        var fields = typeof(ChallengeHomeRules).GetFields(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public)
            .Where(field => field.FieldType == typeof(IntPtr) && field.Name.StartsWith(MethodInfoPrefix + method + "_", StringComparison.Ordinal))
            .ToList();

        if (fields.Count != 1 || fields[0].GetValue(null) is not IntPtr methodInfo || methodInfo == IntPtr.Zero) return IntPtr.Zero;

        return Marshal.ReadIntPtr(methodInfo);
    }

    private static byte[] Read(IntPtr address, int count)
    {
        var bytes = new byte[count];

        Marshal.Copy(address, bytes, 0, count);

        return bytes;
    }

    private static void Write(IntPtr address, byte[] code, Action<string> log)
    {
        var size = new UIntPtr((uint)code.Length);

        if (!VirtualProtect(address, size, ExecuteReadWrite, out var oldProtection)) throw new Win32Exception(Marshal.GetLastWin32Error());

        try
        {
            Marshal.Copy(code, 0, address, code.Length);
            FlushInstructionCache(GetCurrentProcess(), address, size);
        }
        finally
        {
            // A failure here only leaves the code writable, so it is reported and nothing else is undone.
            if (!VirtualProtect(address, size, oldProtection, out _)) log($"could not give the game's code its old memory protection back (error {Marshal.GetLastWin32Error()})");
        }
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool VirtualProtect(IntPtr address, UIntPtr size, uint newProtection, out uint oldProtection);

    [DllImport("kernel32.dll")]
    private static extern bool FlushInstructionCache(IntPtr process, IntPtr address, UIntPtr size);

    [DllImport("kernel32.dll")]
    private static extern IntPtr GetCurrentProcess();
}
