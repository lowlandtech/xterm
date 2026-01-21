using Microsoft.Playwright;

namespace LowlandTech.Xterm.E2E.Infrastructure;

/// <summary>
/// Shared fixture that manages Playwright browser lifecycle.
/// Implements IAsyncLifetime for proper async setup/teardown with xUnit.
/// </summary>
public class PlaywrightFixture : IAsyncLifetime
{
    public IPlaywright Playwright { get; private set; } = null!;
    public IBrowser Browser { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        Playwright = await Microsoft.Playwright.Playwright.CreateAsync();
        Browser = await Playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = true,
            // Set to false for debugging:
            // Headless = false,
            // SlowMo = 100,
        });
    }

    public async Task DisposeAsync()
    {
        await Browser.DisposeAsync();
        Playwright.Dispose();
    }
}
