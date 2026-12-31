using LighthouseHome.Core;
using Xunit;

namespace LighthouseHome.Tests;

public class CountdownCopiesTests
{
    // 0 is a normal run and 2 is the lighthouse challenge.
    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public void ALighthouseRunNeverUsesTheNumberOfAnotherKindOfRun(int gameNumber)
    {
        Assert.NotEqual(gameNumber, CountdownCopies.NumberFor(gameNumber, true));
        Assert.Equal(gameNumber, CountdownCopies.NumberFor(gameNumber, false));
    }

    [Fact]
    public void TheEndlessScreenTakesTheNumberAsNoChallenge()
    {
        Assert.True(CountdownCopies.Number <= 0);
        Assert.True(CountdownCopies.IsLighthouse(CountdownCopies.Number));
        Assert.False(CountdownCopies.IsLighthouse(0));
        Assert.False(CountdownCopies.IsLighthouse(2));
    }

    [Fact]
    public void LighthouseCopiesAreListedOnceAfterTheOwnHomeOnes()
    {
        Assert.True(CountdownCopies.ComesAfter(0));
        Assert.False(CountdownCopies.ComesAfter(2));
        Assert.False(CountdownCopies.ComesAfter(CountdownCopies.Number));
    }
}
