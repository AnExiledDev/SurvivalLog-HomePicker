using System;
using ExiledToolkit.Game;
using GameCore.HotUpdate;
using GameCore.HotUpdate.Battle.Logic;
using GameCore.HotUpdate.Battle.Show;
using GameCore.HotUpdate.ReduxUI;
using HomePicker.Core;

namespace HomePicker.Adapters;

/// <summary>
/// The rest of the game's questions about home, the ones a normal hook works on. Each only changes an answer for a save
/// of ours. Together with <see cref="GameChecks"/> they make the game treat the picked home as home, and the
/// lighthouse without the challenge around it.
/// </summary>
internal static class HomeHooks
{
    private static PatchKit _hooks = null!;

    /// <returns>Whether the hooks a picked home can't do without are in place.</returns>
    public static bool Apply(PatchKit hooks)
    {
        _hooks = hooks;

        const string noHome = "no other home can be picked";
        const string noPlanCards = "plan cards for building spots the lighthouse doesn't have can come up";
        const string noMood = "some events don't come up at the lighthouse";
        const string noBlock = "quests for the survivor's old home can come up in the picked one";
        const string noQuestion = "some building spots, travel times or wake-up pictures at the lighthouse are wrong";
        const string noStory = "the challenge's story messages can come up at the lighthouse";
        const string noCutscene = "the disaster cutscene shows the survivor's old home";

        var hooked = hooks.Patch(typeof(HomeHooks), typeof(ChallengeHomeRules), "ResolveHomeId", postfix: nameof(AfterResolveHome), consequence: noHome);

        hooked &= hooks.Patch(typeof(HomeHooks), typeof(ChallengeHomeRules), "IsBeaconPostHome", postfix: nameof(AfterIsHomeAfterDisaster), consequence: noHome);

        hooked &= hooks.Patch(typeof(HomeHooks), typeof(ConfigManager), "ResolveSceneName", prefix: nameof(BeforePickScene), consequence: noHome);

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

        hooks.Patch(typeof(HomeHooks), typeof(TimedPlaybackManager), "ResolveAnimForCurrentRole", postfix: nameof(AfterPickWeather), consequence: "rain and snow look wrong in the warehouse, or in another home when the Warehouse Manager lives there");
        hooks.Patch(typeof(HomeHooks), typeof(GameCore.HotUpdate.Battle.Logic.DynamicNpc), "TryAttachLife", prefix: nameof(BeforeNeighborsDay), consequence: "neighbors can walk through walls in a picked home");
        hooks.Patch(typeof(HomeHooks), typeof(HomeVisitSaveBuilder), "CanShareHome", postfix: nameof(AfterCanShareHome), consequence: "a visitor to a picked home sees the survivor's own home instead");
        hooks.Patch(typeof(HomeHooks), typeof(EndlessManager), "EnsureVeteranPlaygroundOpen", postfix: nameof(AfterOpenParadeGround), consequence: "the parade ground of the Veteran's home stays closed in endless mode for anybody else");

        return hooked;
    }

    /// <summary>The game picks the scene by survivor. Survivors' homes have the survivor's id, so the picked home goes in its place.</summary>
    private static void BeforePickScene(int __0, ref int __1, bool __2)
    {
        if (!__2 && NormalHome(__0, __1) is > 0 and var home) __1 = home;
    }

    /// <returns>The survivor's home the open save lives in, or 0. Somebody else's home (<paramref name="character"/>) is a visit and none of our business.</returns>
    private static int NormalHome(int chapter, int character)
    {
        var facts = OpenFacts();

        return facts is { } save && save.Character == character && HomeRules.PickedHome(chapter, facts) is > 0 and var home && home != Homes.Lighthouse ? home : 0;
    }

    private static void AfterResolveHome(int __0, int __1, ref int __result)
    {
        if (HomeRules.IsHome(__0, FactsNow())) __result = HomeRules.LighthouseHome;
        else if (NormalHome(__0, __1) is > 0 and var home) __result = home;
    }

    private static void AfterIsHomeAfterDisaster(int __0, GameSaveData __1, ref bool __result)
    {
        if (__0 == HomeRules.AfterDisaster && HomeSaves.HomeInPlay(__1) == Homes.Lighthouse) __result = true;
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
        if (!__result && OpenFacts() is { Home: > 0 } save && HomeEvents.IsBlocked(__0, save.Home, save.Character)) __result = true;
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
            if (HomeSaves.OpenHome() > 0) WebGm._SkipTimeline_k__BackingField = true;
        }
        catch (Exception ex)
        {
            _hooks.Fail("skipping the disaster cutscene", ex);
        }
    }

    /// <summary>The game has one weather film per survivor, filmed for that survivor's home.</summary>
    private static void AfterPickWeather(Config_Weather __0, ref string __result)
    {
        try
        {
            if (HomeSaves.OpenHome() is not (> 0 and var home) || home == Homes.Lighthouse) return;
            if (__0?._Anim_k__BackingField is { } films && home <= films.Count) __result = films[home - 1];
        }
        catch (Exception ex)
        {
            _hooks.Fail("picking the weather for a picked home", ex);
        }
    }

    // The neighbors' daily walks are laid out for the survivor's own home. The game leaves them out at the lighthouse too.
    private static bool BeforeNeighborsDay() => HomeSaves.OpenHome() == 0;

    // The visitor's game doesn't know about the picked home, so it would put this furniture in the wrong house.
    private static void AfterCanShareHome(GameSaveData __0, ref bool __result)
    {
        if (__result && HomeSaves.HomeInPlay(__0) > 0) __result = false;
    }

    private static void AfterOpenParadeGround(int __0, int __1)
    {
        try
        {
            if (HomeSaves.OpenHome() != Homes.Veteran || HomeSaves.Open is not { } save || GameKey.GetEndlessKind(save) is not (EndlessKind.Pure or EndlessKind.Story)) return;
            if (GameSingleton.Existing<BattleLogicWorld>() is not { _TagManager: { } tags } world || world._GameTimeManager?.WorldStateType != WorldStateType.PostDisaster || tags.HasTag(HomeChanges.ParadeGroundTag)) return;
            if (GameSingleton.Existing<ConfigManager>()?._Config_Event_Dict is not { } events || !events.ContainsKey(HomeChanges.ParadeGroundEvent)) return;

            var row = events[HomeChanges.ParadeGroundEvent];

            if (!HomeChanges.IsParadeGroundDue(__0, __1, row._DataMin_k__BackingField, (int)row._TimeMin_k__BackingField)) return;

            var opened = new Il2CppSystem.Collections.Generic.List<string>();

            opened.Add(HomeChanges.ParadeGroundTag);
            tags.AddTags(opened);
        }
        catch (Exception ex)
        {
            _hooks.Fail("opening the parade ground", ex);
        }
    }

    /// <summary>Also right when <see cref="GameChecks"/> isn't in place, so a save in a survivor's home still loads there.</summary>
    private static SaveFacts? OpenFacts() => GameChecks.IsInPlace ? GameChecks.CurrentFacts() : HomeSaves.FactsOf(HomeSaves.Open);

    private static SaveFacts? FactsNow() => GameChecks.IsInPlace ? GameChecks.CurrentFacts() : null;

    private static bool IsNormalRunNow() => FactsNow() is { Home: Homes.Lighthouse, ChallengeTarget: RunShape.NoChallenge };
}
