using LowlandTech.Xterm.E2E;
using LowlandTech.Xterm.E2E.Infrastructure;

namespace LowlandTech.Xterm.E2ETests.SPEC0001.HomePage.US01.HomePageLoad;

/// <summary>
/// SC01: Home page loads successfully
/// </summary>
[Trait(Spec.SPEC, "0001")]
[Trait(Spec.US, "01")]
[Trait(Spec.SC, "01")]
public class SC01_HomePageLoads : E2EScenario, IClassFixture<PlaywrightFixture>
{
    public SC01_HomePageLoads(PlaywrightFixture playwrightFixture) : base(playwrightFixture)
    {
    }

    protected override async Task GivenAsync()
    {
        await NavigateToAsync("/");
        await WaitForBlazorAsync();
    }

    protected override async Task WhenAsync()
    {
        await WaitForBlazorAsync();
    }

    [Fact(DisplayName = "Then__ page title should contain 'LowlandTech.Xterm'")]
    [Trait(Spec.UAC, "01")]
    public async Task UAC01_PageTitleShouldContainXterm()
    {
        await ArrangeAndActAsync();

        var title = await Page.TitleAsync();
        Assert.Contains("LowlandTech.Xterm", title);
    }

    [Fact(DisplayName = "And__ page should display BlazingStory app")]
    [Trait(Spec.UAC, "02")]
    public async Task UAC02_PageShouldDisplayBlazingStory()
    {
        await ArrangeAndActAsync();

        await WaitForSelectorAsync(".blazingstory-app", 10000);
        var appElement = await Page.QuerySelectorAsync(".blazingstory-app");
        Assert.NotNull(appElement);
    }
}
