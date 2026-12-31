using System.Linq;
using System.Text.Json;
using LighthouseHome.Core;
using Xunit;

namespace LighthouseHome.Tests;

public class PageCallsTests
{
    [Fact]
    public void ThePageGetsOneAnswerForEachCard()
    {
        var data = JsonDocument.Parse(PageData.Build(new[] { true, false, true }, true)).RootElement;

        Assert.Equal(new[] { true, false, true }, data.GetProperty("canLiveThere").EnumerateArray().Select(card => card.GetBoolean()));
        Assert.True(data.GetProperty("lighthouse").GetBoolean());
        Assert.Equal(0, JsonDocument.Parse(PageData.Build(new bool[0], false)).RootElement.GetProperty("canLiveThere").GetArrayLength());
    }

    [Theory]
    [InlineData("slmod|lighthouse|home|1", true)]
    [InlineData("slmod|lighthouse|home|0", false)]
    [InlineData("slmod|lighthouse|home|", null)]
    [InlineData("slmod|lighthouse|home|11", null)]
    [InlineData("slmod|other|home|1", null)]
    [InlineData(null, null)]
    public void OnlyTheTwoButtonsPickAHome(string? message, bool? lighthouse) => Assert.Equal(lighthouse, PageMessage.PickIn(message));

    [Fact]
    public void ThePageScriptSendsTheMessagesTheModReads()
    {
        var script = File.ReadAllText(Repo.Above("src", "LighthouseHome", "page.js"));

        Assert.Contains($"PREFIX = '{PageMessage.Prefix}'", script);
        Assert.Contains("__sllighthouse", script);
    }
}
