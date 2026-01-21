using LowlandTech.Sample;
using Microsoft.Playwright;

namespace LowlandTech.Xterm.E2E.Infrastructure;

/// <summary>
/// Base class for E2E scenarios using Playwright + WebApplicationFactory.
/// Follows the Given-When-Then pattern for readable, traceable tests.
/// </summary>
public abstract class E2EScenario : IClassFixture<PlaywrightFixture>, IAsyncLifetime
{
    private readonly PlaywrightFixture _playwrightFixture;
    private BlazorWebApplicationFactory<Program>? _factory;
    private IPage? _page;
    private IBrowserContext? _context;
    private bool _hasActed;

    protected E2EScenario(PlaywrightFixture playwrightFixture)
    {
        _playwrightFixture = playwrightFixture;
    }

    /// <summary>
    /// The base URL of the running Blazor application.
    /// </summary>
    protected string BaseUrl => _factory?.BaseAddress ?? throw new InvalidOperationException("Factory not initialized");

    /// <summary>
    /// The Playwright page for browser interactions.
    /// </summary>
    protected IPage Page => _page ?? throw new InvalidOperationException("Page not initialized");

    /// <summary>
    /// The browser context for this test.
    /// </summary>
    protected IBrowserContext Context => _context ?? throw new InvalidOperationException("Context not initialized");

    /// <summary>
    /// The WebApplicationFactory for accessing services.
    /// </summary>
    protected BlazorWebApplicationFactory<Program> Factory => _factory ?? throw new InvalidOperationException("Factory not initialized");

    public async Task InitializeAsync()
    {
        _factory = new BlazorWebApplicationFactory<Program>();
        
        // Force the factory to start the server by creating a client
        _ = _factory.CreateClient();

        _context = await _playwrightFixture.Browser.NewContextAsync();
        _page = await _context.NewPageAsync();
    }

    public async Task DisposeAsync()
    {
        if (_page != null)
        {
            await _page.CloseAsync();
        }
        if (_context != null)
        {
            await _context.DisposeAsync();
        }
        _factory?.Dispose();
    }

    #region Given-When-Then Pattern

    /// <summary>
    /// Override to set up preconditions (synchronous).
    /// </summary>
    protected virtual void Given() { }

    /// <summary>
    /// Override to set up preconditions (asynchronous).
    /// </summary>
    protected virtual Task GivenAsync() => Task.CompletedTask;

    /// <summary>
    /// Override to execute the action under test (synchronous).
    /// </summary>
    protected virtual void When() { }

    /// <summary>
    /// Override to execute the action under test (asynchronous).
    /// </summary>
    protected virtual Task WhenAsync() => Task.CompletedTask;

    /// <summary>
    /// Executes the Given and When phases. Call this at the start of each Fact/Theory.
    /// </summary>
    protected async Task ArrangeAndActAsync()
    {
        if (!_hasActed)
        {
            Given();
            await GivenAsync();
            When();
            await WhenAsync();
            _hasActed = true;
        }
    }

    #endregion

    #region Navigation Helpers

    /// <summary>
    /// Navigate to a path relative to the base URL.
    /// </summary>
    protected async Task NavigateToAsync(string path = "/")
    {
        var url = path.StartsWith('/') ? $"{BaseUrl}{path}" : $"{BaseUrl}/{path}";
        await Page.GotoAsync(url);
    }

    /// <summary>
    /// Wait for Blazor to finish rendering/hydration.
    /// </summary>
    protected async Task WaitForBlazorAsync(int timeoutMs = 5000)
    {
        // Wait for any loading states to complete
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        
        // Additional wait for Blazor SignalR connection if using Server-Side Blazor
        await Page.WaitForTimeoutAsync(100);
    }

    /// <summary>
    /// Wait for a specific element to be visible.
    /// </summary>
    protected async Task WaitForSelectorAsync(string selector, int timeoutMs = 5000)
    {
        await Page.WaitForSelectorAsync(selector, new PageWaitForSelectorOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = timeoutMs
        });
    }

    #endregion
}
