using LighthouseHome.Core;
using Xunit;

namespace LighthouseHome.Tests;

public class PageLoopTests
{
    private readonly PageLoop _loop = new();

    private PageSend Answer(double now, string answer)
    {
        Assert.Equal(PageSend.Nothing, _loop.Step(now, answer));

        return _loop.Step(now, null);
    }

    [Fact]
    public void TheChoiceGoesInAsSoonAsTheScreenIsOpen()
    {
        Assert.Equal(PageSend.Probe, _loop.Step(0, null));
        Assert.Equal(PageSend.Install, Answer(0.1, PageAnswer.Missing));
        Assert.False(_loop.IsInstalled);

        Assert.Equal(PageSend.Nothing, Answer(0.2, PageAnswer.Ok));
        Assert.True(_loop.IsInstalled);
    }

    [Fact]
    public void AClosedScreenIsOnlyAskedAgainAfterASecond()
    {
        _loop.Step(0, null);

        Assert.Equal(PageSend.Nothing, Answer(0.5, PageAnswer.NoPage));
        Assert.Equal(PageSend.Nothing, _loop.Step(1.4, null));
        Assert.Equal(PageSend.Probe, _loop.Step(1.5, null));
    }

    [Fact]
    public void AScreenThatLoadsAgainGetsTheChoiceAgain()
    {
        Install();

        Assert.Equal(PageSend.Probe, _loop.Step(2, null));
        Assert.Equal(PageSend.Install, Answer(2.1, PageAnswer.Missing));
        Assert.False(_loop.IsInstalled);
    }

    [Fact]
    public void OnlyOneCallIsOutAtATime()
    {
        _loop.Step(0, null);

        Assert.Equal(PageSend.Nothing, _loop.Step(3, null));
        Assert.Equal(PageSend.Nothing, _loop.Step(PageLoop.AnswerWaitSeconds, null));
        Assert.Equal(PageSend.Probe, _loop.Step(PageLoop.AnswerWaitSeconds + PageLoop.ProbeSeconds, null));
    }

    [Fact]
    public void AScriptThatFailsIsNotSentAgainRightAway()
    {
        _loop.Step(0, null);
        Answer(0, PageAnswer.Missing);

        Assert.Equal(PageSend.Nothing, Answer(0, "error: broken"));
        Assert.False(_loop.IsInstalled);

        for (var now = 1.0; now < PageLoop.InstallRetrySeconds; now++)
        {
            Assert.Equal(PageSend.Probe, _loop.Step(now, null));
            Assert.Equal(PageSend.Nothing, Answer(now, PageAnswer.Missing));
        }

        Assert.Equal(PageSend.Install, _loop.Step(PageLoop.InstallRetrySeconds, null));
    }

    [Fact]
    public void OpeningTheScreenAgainSendsTheNewDataAtOnce()
    {
        Install();
        _loop.Refresh();

        Assert.Equal(PageSend.Install, _loop.Step(0.3, null));
    }

    [Fact]
    public void ACallThatNeverLeftIsTriedAgainAfterASecond()
    {
        _loop.Step(0, null);
        _loop.NotSent(0);

        Assert.Equal(PageSend.Nothing, _loop.Step(0.9, null));
        Assert.Equal(PageSend.Probe, _loop.Step(1, null));
    }

    private void Install()
    {
        _loop.Step(0, null);
        Answer(0, PageAnswer.Missing);
        Answer(0, PageAnswer.Ok);
        Assert.True(_loop.IsInstalled);
    }
}
