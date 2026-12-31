using Xunit;

namespace LighthouseHome.Tests;

/// <summary>
/// Every hook the mod places is on a game method the game still runs, and takes the arguments that method has now.
/// Tagged GameBuild so update-check.py runs it after every game update.
/// </summary>
[Trait("Category", "GameBuild")]
public class HookTargetsGameBuildTests
{
    [Fact]
    public void EveryHookIsOnAMethodTheGameRunsAndTakesItsArguments()
    {
        var (hooks, unread) = ModHooks.InMod();

        Assert.Empty(unread);
        Assert.True(hooks.Count >= 36, $"only {hooks.Count} hooks were read");
        Assert.Empty(hooks.SelectMany(Problems));
    }

    [Fact]
    public void AHookOnAMethodThatIsGoneIsCaught()
    {
        const string source = """
            hooks.Patch(typeof(Old), typeof(ChallengeHomeRules), "NothingHere", postfix: nameof(Show), consequence: IfMissed);
            private static void Show(int __0)
            """;

        Assert.NotEmpty(Problems(Assert.Single(ModHooks.In(source).Hooks)));
    }

    [Theory]
    [InlineData("ref int __0")]
    [InlineData("string __0")]
    [InlineData("int __5")]
    [InlineData("int nothing")]
    [InlineData("ref bool __result")]
    public void AHookThatTakesTheWrongArgumentIsCaught(string argument)
    {
        var source = $"""
            hooks.Patch(typeof(Old), typeof(ChallengeHomeRules), "ResolveHomeId", postfix: nameof(Show), consequence: IfMissed);
            private static void Show({argument})
            """;

        Assert.NotEmpty(Problems(Assert.Single(ModHooks.In(source).Hooks)));
    }

    // The interop DLL counts no caller for these. GameKey.IsEventBlockedForCurrentSave ends by calling the first,
    // TimedPlaybackManager.OnEventRegister signs the next two up for the game's events, and GameSaveManager.SaveCountDownEnd
    // calls the last.
    private static readonly HashSet<string> CalledAnyway = new()
    {
        "ChallengeHomeRules.IsPureEndlessMoodEventNow",
        "TimedPlaybackManager.OnVetEvacDepartPlay",
        "TimedPlaybackManager.OnVetHoldEndingPlay",
        "GameSaveManager.CapturePrepRecord",
    };

    private static IEnumerable<string> Problems(ModHook hook)
    {
        var name = hook.Type + "." + hook.Method;
        var methods = GameTypes.Methods(hook.Type, hook.Method).Where(method => hook.Overload == null || method.Parameters.Select(parameter => parameter.Type).SequenceEqual(hook.Overload)).ToList();

        if (methods.Count != 1) return new[] { $"{name}: the game has {methods.Count} methods like that, not 1" };

        var target = methods[0];
        var problems = hook.Parameters.Select(parameter => Problem(hook, target, parameter)).OfType<string>().Select(problem => $"{name}: {problem}").ToList();

        // Calls to a virtual method go through the base class, so they are not counted on it.
        if (target.Callers == 0 && !target.IsVirtual && !CalledAnyway.Contains(name)) problems.Add($"{name}: nothing in the game calls it");

        return problems;
    }

    private static string? Problem(ModHook hook, GameMethod target, HookParameter parameter)
    {
        if (parameter.Name == "__state") return null;
        if (parameter.Name == "__instance") return parameter.Type == hook.Type ? null : $"__instance is a {hook.Type}, not a {parameter.Type}";
        if (parameter.Name == "__result") return parameter.Type == target.Returns ? null : $"it returns {target.Returns}, not {parameter.Type}";

        var argument = parameter.Name.StartsWith("__")
            ? target.Parameters.ElementAtOrDefault(int.Parse(parameter.Name[2..]))
            : target.Parameters.FirstOrDefault(candidate => candidate.Name == parameter.Name);

        if (argument == null) return $"it has no argument {parameter.Name}";
        if (argument.Type != parameter.Type) return $"{parameter.Name} is a {argument.Type}, not a {parameter.Type}";

        // A prefix may take a plain argument by reference, to change what the game's method gets.
        return argument.IsByRef == parameter.IsByRef || (hook.IsPrefix && parameter.IsByRef) ? null : $"{parameter.Name} is {(argument.IsByRef ? "" : "not ")}passed by reference";
    }
}
