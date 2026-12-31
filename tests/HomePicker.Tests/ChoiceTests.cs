using HomePicker.Core;
using Xunit;

namespace HomePicker.Tests;

public class ChoiceTests
{
    private const int Home = Homes.Veteran;

    [Fact]
    public void ThePickGoesToTheSaveItWasMadeForAndOnlyOnce()
    {
        var choice = new Choice();

        choice.Pick(Home);
        choice.Bind("save-a", true);

        Assert.Equal(Choice.OwnHome, choice.Take("save-b"));
        Assert.Equal(Home, choice.Take("save-a"));
        Assert.Equal(Choice.OwnHome, choice.Take("save-a"));
    }

    [Fact]
    public void TheNextRunStartsAtTheOwnHomeAgain()
    {
        var choice = new Choice();

        choice.Pick(Home);
        choice.Bind("save-a", true);
        choice.Bind("save-b", true);

        Assert.Equal(Choice.OwnHome, choice.Home);
        Assert.Equal(Choice.OwnHome, choice.Take("save-a"));
        Assert.Equal(Choice.OwnHome, choice.Take("save-b"));
    }

    [Fact]
    public void AChallengeRunNeverGetsThePick()
    {
        var choice = new Choice();

        choice.Pick(Home);
        choice.Bind("save-a", false);

        Assert.Equal(Choice.OwnHome, choice.Take("save-a"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void ARunWithNoFileNameGetsNothing(string? file)
    {
        var choice = new Choice();

        choice.Pick(Home);
        choice.Bind(file, true);

        Assert.Equal(Choice.OwnHome, choice.Take(file));
    }

    [Fact]
    public void TheLastPickCounts()
    {
        var choice = new Choice();

        choice.Pick(Home);
        choice.Pick(Homes.Lighthouse);
        choice.Bind("save-a", true);

        Assert.Equal(Homes.Lighthouse, choice.Take("save-a"));

        choice.Pick(Home);
        choice.Pick(Choice.OwnHome);
        choice.Bind("save-b", true);

        Assert.Equal(Choice.OwnHome, choice.Take("save-b"));
    }
}
