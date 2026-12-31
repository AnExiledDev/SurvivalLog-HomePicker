using System.Linq;
using System.Text.Json;
using HomePicker.Core;
using Xunit;

namespace HomePicker.Tests;

public class PageCallsTests
{
    private static readonly string Script = File.ReadAllText(Repo.Above("src", "HomePicker", "page.js"));

    [Fact]
    public void ThePageGetsTheOwnHomeOfEachCardAndEveryHome()
    {
        var data = JsonDocument.Parse(PageData.Build(new[] { 1, 0, 3 })).RootElement;

        Assert.Equal(new[] { 1, 0, 3 }, data.GetProperty("own").EnumerateArray().Select(card => card.GetInt32()));
        Assert.Equal(Homes.All, data.GetProperty("homes").EnumerateArray().Select(home => home.GetInt32()));
        Assert.Equal(0, JsonDocument.Parse(PageData.Build(new int[0])).RootElement.GetProperty("own").GetArrayLength());
    }

    [Theory]
    [InlineData("slmod|home|pick|1", 1)]
    [InlineData("slmod|home|pick|101", 101)]
    [InlineData("slmod|home|pick|0", null)]
    [InlineData("slmod|home|pick|5", null)]
    [InlineData("slmod|home|pick|", null)]
    [InlineData("slmod|home|101", null)]
    [InlineData("slmod|home|cancel", null)]
    [InlineData("slmod|other|pick|1", null)]
    [InlineData(null, null)]
    public void OnlyAHomeIsAPick(string? message, int? home) => Assert.Equal(home, PageMessage.PickIn(message));

    [Fact]
    public void ThePageScriptAndTheModUseTheSameNames()
    {
        Assert.Contains($"PREFIX = '{PageMessage.Prefix}'", Script);
        Assert.Contains("send('pick|' + picked)", Script);
        Assert.Contains($"send('{PageMessage.Cancel[PageMessage.Prefix.Length..]}')", Script);
        Assert.Contains("window.__slhome =", Script);
        Assert.Contains("window.__slhomeWords", Script);
        Assert.Contains("w.__slhome.go(101)", PageCalls.Go(101));
    }

    [Fact]
    public void EveryHomeHasAPictureANameAndALineAboutIt()
    {
        var words = PageTexts.Words.Script(false);

        foreach (var home in Homes.All)
        {
            Assert.Contains($"{home}: {{ src: ", Script);
            Assert.Contains($"name{home}", words);
            Assert.Contains($"about{home}", words);
        }
    }

    // The pictures are the game's, so an update could take one away.
    [Fact]
    [Trait("Category", "GameBuild")]
    public void TheGameStillHasEveryPicture()
    {
        var page = Repo.Above("game-ref", "WebUI", "Res");

        Assert.True(Directory.Exists(page), page);
        Assert.All(System.Text.RegularExpressions.Regex.Matches(Script, "src: '([^']+)'").Select(match => match.Groups[1].Value), picture =>
            Assert.NotEmpty(Directory.EnumerateFiles(Directory.GetParent(page)!.FullName, Path.GetFileName(picture), SearchOption.AllDirectories)));
    }
}
