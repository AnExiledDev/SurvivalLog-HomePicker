using System;
using ExiledToolkit.Game;
using GameCore.HotUpdate;
using GameCore.HotUpdate.Battle.Logic;
using GameCore.HotUpdate.ReduxUI;
using LighthouseHome.Core;

namespace LighthouseHome.Adapters;

/// <summary>
/// The rest of the game's lighthouse checks, the ones a normal hook works on. Each only changes an answer for a save
/// of ours. Together with <see cref="GameChecks"/> they make the game treat the lighthouse as home without the
/// challenge around it.
/// </summary>
internal static class HomeHooks
{
    private static PatchKit _hooks = null!;

    /// <returns>Whether the hooks a lighthouse home can't do without are in place.</returns>
    public static bool Apply(PatchKit hooks)
    {
        _hooks = hooks;

        const string noHome = "the lighthouse can't be picked";
        const string noPlanCards = "plan cards for building spots the lighthouse doesn't have can come up";
        const string noMood = "some events don't come up at the lighthouse";
        const string noBlock = "quests that build onto a normal home can come up at the lighthouse";
        const string noQuestion = "some building spots, travel times or wake-up pictures at the lighthouse are wrong";
        const string noStory = "the challenge's story messages can come up at the lighthouse";
        const string noCutscene = "the disaster cutscene shows the character's old home";

        var hooked = hooks.Patch(typeof(HomeHooks), typeof(ChallengeHomeRules), "ResolveHomeId", postfix: nameof(AfterResolveHome), consequence: noHome);

        hooked &= hooks.Patch(typeof(HomeHooks), typeof(ChallengeHomeRules), "IsBeaconPostHome", postfix: nameof(AfterIsHomeAfterDisaster), consequence: noHome);

        hooks.Patch(typeof(HomeHooks), typeof(ChallengeHomeRules), "IsUselessSlotPlanCard", postfix: nameof(AfterIsUselessPlanCard), consequence: noPlanCards);
        hooks.Patch(typeof(HomeHooks), typeof(ChallengeHomeRules), "IsPureEndlessMoodEventNow", postfix: nameof(AfterIsMoodEvent), consequence: noMood);
        hooks.Patch(typeof(HomeHooks), typeof(ChallengeHomeRules), "IsOldHomeEventNow", postfix: nameof(AfterIsOldHomeEvent), consequence: noMood);
        hooks.Patch(typeof(HomeHooks), typeof(GameKey), "IsEventBlockedForCurrentSave", postfix: nameof(AfterIsEventBlocked), consequence: noBlock);

        hooks.Patch(typeof(HomeHooks), typeof(Reducer_Web_TipsPopup), "RA_OpenAwake", prefix: nameof(BeforeHomeQuestion), finalizer: nameof(AfterHomeQuestion), consequence: noQuestion);
        hooks.Patch(typeof(HomeHooks), typeof(MapPointRules), "GetTravelTime", prefix: nameof(BeforeHomeQuestion), finalizer: nameof(AfterHomeQuestion), consequence: noQuestion);
        hooks.Patch(typeof(HomeHooks), typeof(Reducer_Web_BuildShop), "CountSubSlotCapacity", prefix: nameof(BeforeHomeQuestion), finalizer: nameof(AfterHomeQuestion), consequence: noQuestion);
        hooks.Patch(typeof(HomeHooks), typeof(Reducer_Web_BuildShop), "FillSlotData", prefix: nameof(BeforeHomeQuestion), finalizer: nameof(AfterHomeQuestion), consequence: noQuestion);

        hooks.Patch(typeof(HomeHooks), typeof(EndlessManager), "TickBeaconStory", prefix: nameof(BeforeChallengeStory), consequence: noStory);
        hooks.Patch(typeof(HomeHooks), typeof(BeaconStory), "TryShow", prefix: nameof(BeforeStoryMessage), consequence: noStory);
        hooks.Patch(typeof(HomeHooks), typeof(Furniture), "SettleBrokenSignalStationTick", prefix: nameof(BeforeChallengeStory), consequence: noStory);
        hooks.Patch(typeof(HomeHooks), typeof(Furniture), "SyncSignalStationEdgeTip", prefix: nameof(BeforeChallengeStory), consequence: noStory);

        hooks.Patch(typeof(HomeHooks), typeof(ConfigManager), "ResolveZaibianTimelineName", postfix: nameof(AfterPickCutscene), consequence: noCutscene);

        return hooked;
    }

    private static void AfterResolveHome(int __0, ref int __result)
    {
        if (HomeRules.IsHome(__0, FactsNow())) __result = HomeRules.LighthouseHome;
    }

    private static void AfterIsHomeAfterDisaster(int __0, GameSaveData __1, ref bool __result)
    {
        if (__0 == HomeRules.AfterDisaster && LighthouseSaves.IsOurs(__1)) __result = true;
    }

    private static void AfterIsUselessPlanCard(int __0, ref bool __result)
    {
        if (!__result && HomeEvents.IsUselessPlanCard(__0) && IsNormalRunNow()) __result = true;
    }

    // The challenge leaves these out for its own story. A normal run gets them all.
    private static void AfterIsMoodEvent(ref bool __result)
    {
        if (__result && IsNormalRunNow()) __result = false;
    }

    private static void AfterIsOldHomeEvent(int __0, ref bool __result)
    {
        if (__result && HomeEvents.IsLetThrough(__0) && IsNormalRunNow()) __result = false;
    }

    private static void AfterIsEventBlocked(int __0, ref bool __result)
    {
        if (!__result && HomeEvents.IsBlocked(__0) && IsNormalRunNow()) __result = true;
    }

    // These methods ask "is this the lighthouse challenge" where they mean "is this the lighthouse".
    private static void BeforeHomeQuestion() => GameChecks.EnterHomeQuestion();

    private static void AfterHomeQuestion() => GameChecks.LeaveHomeQuestion();

    private static bool BeforeChallengeStory() => !IsNormalRunNow();

    private static bool BeforeStoryMessage(ref bool __result)
    {
        if (!IsNormalRunNow()) return true;

        __result = false;

        return false;
    }

    // The game asks for the name right before it looks at the skip flag, and clears the flag again itself.
    private static void AfterPickCutscene()
    {
        try
        {
            if (LighthouseSaves.IsOpenNormalRun()) WebGm._SkipTimeline_k__BackingField = true;
        }
        catch (Exception ex)
        {
            _hooks.Fail("skipping the disaster cutscene", ex);
        }
    }

    private static SaveFacts? FactsNow() => GameChecks.IsInPlace ? GameChecks.CurrentFacts() : null;

    private static bool IsNormalRunNow() => FactsNow() is { IsOurs: true, ChallengeTarget: 0 };
}
