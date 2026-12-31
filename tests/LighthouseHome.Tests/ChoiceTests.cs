using LighthouseHome.Core;
using Xunit;

namespace LighthouseHome.Tests;

public class ChoiceTests
{
    [Fact]
    public void ThePickGoesToTheSaveItWasMadeForAndOnlyOnce()
    {
        var choice = new Choice();

        choice.Pick(true);
        choice.Bind("save-a", true);

        Assert.False(choice.Take("save-b"));
        Assert.True(choice.Take("save-a"));
        Assert.False(choice.Take("save-a"));
    }

    [Fact]
    public void TheNextRunStartsAtTheOwnHomeAgain()
    {
        var choice = new Choice();

        choice.Pick(true);
        choice.Bind("save-a", true);
        choice.Bind("save-b", true);

        Assert.False(choice.WantsLighthouse);
        Assert.False(choice.Take("save-a"));
        Assert.False(choice.Take("save-b"));
    }

    [Fact]
    public void AChallengeRunNeverGetsThePick()
    {
        var choice = new Choice();

        choice.Pick(true);
        choice.Bind("save-a", false);

        Assert.False(choice.Take("save-a"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void ARunWithNoFileNameGetsNothing(string? file)
    {
        var choice = new Choice();

        choice.Pick(true);
        choice.Bind(file, true);

        Assert.False(choice.Take(file));
    }

    [Fact]
    public void PickingTheOwnHomeAgainTakesThePickBack()
    {
        var choice = new Choice();

        choice.Pick(true);
        choice.Pick(false);
        choice.Bind("save-a", true);

        Assert.False(choice.Take("save-a"));
    }

    [Fact]
    public void AMessageFromThePageIsAPickOrNothing()
    {
        Assert.True(PageMessage.PickIn("slmod|lighthouse|home|1"));
        Assert.False(PageMessage.PickIn("slmod|lighthouse|home|0"));
        Assert.Null(PageMessage.PickIn("slmod|lighthouse|home|2"));
        Assert.Null(PageMessage.PickIn(null));
        Assert.Equal("""{"canLiveThere":[true,false],"lighthouse":true}""", PageData.Build(new[] { true, false }, true));
    }
}
