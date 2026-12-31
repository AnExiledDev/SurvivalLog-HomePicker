using HomePicker.Core;
using Xunit;

namespace HomePicker.Tests;

public class CountdownCopiesTests
{
    // These numbers are in the names of players' save files.
    [Theory]
    [InlineData(Homes.Lighthouse, -2)]
    [InlineData(Homes.WageSlave, -3)]
    [InlineData(Homes.Student, -4)]
    [InlineData(Homes.WarehouseManager, -5)]
    [InlineData(Homes.Veteran, -6)]
    public void EveryHomeHasItsOwnNumberThatNeverChanges(int home, int number)
    {
        Assert.Equal(number, CountdownCopies.NumberFor(0, home));
        Assert.Equal(home, CountdownCopies.HomeOf(number));
    }

    // 0 is a normal run and 2 is the lighthouse challenge.
    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(-1)]
    [InlineData(-7)]
    public void ANumberOfAnotherKindOfRunIsLeftAlone(int gameNumber)
    {
        Assert.Equal(gameNumber, CountdownCopies.NumberFor(gameNumber, 0));
        Assert.Equal(0, CountdownCopies.HomeOf(gameNumber));
    }

    [Fact]
    public void CopiesFromPickedHomesAreListedOnceAfterTheOwnHomeOnes()
    {
        Assert.True(CountdownCopies.ComesAfter(0));
        Assert.False(CountdownCopies.ComesAfter(2));
        Assert.All(Homes.All, home => Assert.False(CountdownCopies.ComesAfter(CountdownCopies.NumberOf(home))));
    }
}
