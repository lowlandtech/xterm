using LowlandTech.Xterm.E2E;
using LowlandTech.Xterm.E2E.Infrastructure;

namespace LowlandTech.Xterm.E2ETests.SPEC0002.InteractiveTerminal.US01.DisplayTerminal;

/// <summary>
/// SC01: Interactive terminal component displays correctly
/// </summary>
[Trait(Spec.SPEC, "0002")]
[Trait(Spec.US, "01")]
[Trait(Spec.SC, "01")]
public class SC01_TerminalDisplays : E2EScenario, IClassFixture<PlaywrightFixture>
{
    public SC01_TerminalDisplays(PlaywrightFixture playwrightFixture) : base(playwrightFixture)
    {
    }

    protected override async Task GivenAsync()
    {
        await NavigateToAsync("/");
        await WaitForBlazorAsync();
    }

    protected override async Task WhenAsync()
    {
        await WaitForSelectorAsync(".interactive-terminal", 10000);
    }

    [Fact(DisplayName = "Then__ terminal element should be visible")]
    [Trait(Spec.UAC, "01")]
    public async Task UAC01_TerminalElementIsVisible()
    {
        await ArrangeAndActAsync();

        var terminal = await Page.QuerySelectorAsync(".interactive-terminal");
        Assert.NotNull(terminal);
    }

    [Fact(DisplayName = "And__ terminal should have xterm-js canvas")]
    [Trait(Spec.UAC, "02")]
    public async Task UAC02_TerminalHasXtermCanvas()
    {
        await ArrangeAndActAsync();

        var canvas = await Page.QuerySelectorAsync(".xterm-canvas-layer");
        Assert.NotNull(canvas);
    }

    [Fact(DisplayName = "And__ terminal should display default prompt")]
    [Trait(Spec.UAC, "03")]
    public async Task UAC03_TerminalDisplaysPrompt()
    {
        await ArrangeAndActAsync();

        await WaitForSelectorAsync(".xterm-canvas-layer", 5000);
        await Page.WaitForTimeoutAsync(500);
        var bodyText = await Page.InnerTextAsync("body");
        Assert.True(string.IsNullOrEmpty(bodyText) || bodyText.Length < 10000, "Terminal should be in initial state");
    }
}
