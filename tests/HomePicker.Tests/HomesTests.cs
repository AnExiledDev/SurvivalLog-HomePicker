using HomePicker.Core;
using Xunit;

namespace HomePicker.Tests;

public class HomesTests
{
    // These numbers are in players' saves.
    [Theory]
    [InlineData(Homes.Lighthouse, 1)]
    [InlineData(Homes.WageSlave, 11)]
    [InlineData(Homes.Student, 12)]
    [InlineData(Homes.WarehouseManager, 13)]
    [InlineData(Homes.Veteran, 14)]
    public void TheNumberInASaveNeverChanges(int home, int mark)
    {
        Assert.Equal(mark, Homes.MarkOf(home));
        Assert.Equal(home, Homes.FromMark(mark));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(10)]
    [InlineData(15)]
    [InlineData(101)]
    [InlineData(-1)]
    public void AnUnknownNumberIsNoHome(int mark) => Assert.Equal(0, Homes.FromMark(mark));

    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(4, true)]
    [InlineData(5, false)]
    public void TheFourSurvivorsCanPickAHome(int character, bool canPick) => Assert.Equal(canPick, Homes.CanPick(character));

    // The game counts days from 0, and its table counts them from 1.
    [Theory]
    [InlineData(22, 23, false)]
    [InlineData(23, 7, false)]
    [InlineData(23, 8, true)]
    [InlineData(23, 9, true)]
    [InlineData(24, 0, true)]
    public void TheParadeGroundOpensOnItsDayAndHour(int day, int hour, bool isDue) => Assert.Equal(isDue, HomeChanges.IsParadeGroundDue(day, hour, 24, 8));
}
