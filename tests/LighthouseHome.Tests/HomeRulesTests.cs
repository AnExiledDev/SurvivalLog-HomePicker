using LighthouseHome.Core;
using Xunit;

namespace LighthouseHome.Tests;

public class HomeRulesTests
{
    private static SaveFacts Ours(int chapter, int character = 3) => new(chapter, 0, character, true);

    // The game's answers for saves that aren't ours, read from its code (GameChecks replaces the methods, so these
    // have to stay the same): target 2 is the lighthouse challenge.
    [Theory]
    [InlineData(0, 0, false, false, false, false, 3, 3)]
    [InlineData(1, 0, false, false, false, false, 3, 3)]
    [InlineData(2, 1, false, false, false, false, 3, 3)]
    [InlineData(0, 2, true, false, false, false, 3, 48)]
    [InlineData(1, 2, true, true, true, true, 101, 48)]
    [InlineData(2, 2, true, false, true, true, 101, 48)]
    [InlineData(3, 2, true, false, true, false, 3, 48)]
    public void OtherSavesGetTheGamesAnswer(int chapter, int target, bool isRun, bool isBefore, bool isText, bool isHome, int home, int text)
    {
        SaveFacts? save = new SaveFacts(chapter, target, 3, false);

        Assert.Equal(isRun, HomeRules.IsChallengeRun(save, false));
        Assert.Equal(isRun, HomeRules.IsChallengeRun(save, true));
        Assert.Equal(isBefore, HomeRules.IsBeforeDisasterNow(save));
        Assert.Equal(isText, HomeRules.UsesLighthouseText(save));
        Assert.Equal(isHome, HomeRules.IsHomeNow(save));
        Assert.Equal(home, HomeRules.CurrentHome(save));
        Assert.Equal(text, HomeRules.DisasterText(save));
    }

    [Fact]
    public void NoSaveAnswersTheWayTheGameDoes()
    {
        Assert.False(HomeRules.IsChallengeRun(null, true));
        Assert.False(HomeRules.IsHome(1, null));
        Assert.False(HomeRules.IsHomeNow(null));
        Assert.Equal(0, HomeRules.CurrentHome(null));
        Assert.Equal(3, HomeRules.DisasterText(null));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void OursLivesAtTheLighthouseWithoutBeingAChallenge(int chapter)
    {
        Assert.Equal(101, HomeRules.CurrentHome(Ours(chapter)));
        Assert.True(HomeRules.IsHomeNow(Ours(chapter)));
        Assert.False(HomeRules.IsChallengeRun(Ours(chapter), false));
        Assert.True(HomeRules.IsChallengeRun(Ours(chapter), true));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    [InlineData(101)]
    public void OursIsAtTheOwnHomeInAnyOtherChapter(int chapter)
    {
        Assert.Equal(3, HomeRules.CurrentHome(Ours(chapter)));
        Assert.False(HomeRules.IsHomeNow(Ours(chapter)));
    }

    [Fact]
    public void OurSaveIsANormalRunInPlayAndAChallengeOnlyInTheFileForRemoval()
    {
        Assert.Equal(new RunShape(0, false), RunShape.InPlay(true));
        Assert.Equal(new RunShape(2, true), RunShape.InPlay(false));
        Assert.Equal(new RunShape(2, true), RunShape.InFile(true, true));
        Assert.Null(RunShape.InFile(true, false));
        Assert.Null(RunShape.InFile(false, true));
    }
}
