# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

This is **LowlandTech.Xterm**, a Blazor component library that provides an interactive terminal component combining:
- **xterm.js** for terminal rendering
- **CliWrap** for process execution
- **Redux-like state management** (no external libraries)
- **BlazingStory** for component documentation
- **shadcn/ui-inspired styling**

The project targets .NET 10.0.

## Repository Structure

```
src/lib/                          # Component Library
├── Components/
│   ├── InteractiveTerminal.razor      # Main terminal component
│   └── InteractiveTerminal.razor.cs   # Component logic
├── State/
│   ├── IStore.cs                      # Generic store interface
│   ├── TerminalState.cs               # Immutable state record
│   ├── TerminalAction.cs              # Action discriminated union
│   ├── TerminalReducer.cs             # Pure reducer function
│   └── TerminalStore.cs               # Thread-safe store
├── Services/
│   ├── IProcessExecutor.cs            # Process executor interface
│   ├── ProcessExecutor.cs             # CliWrap implementation
│   └── InputBuffer.cs                 # Input pipe buffer
├── Themes/
│   ├── TerminalTheme.cs               # Theme record
│   └── TerminalThemes.cs              # Predefined themes
├── Options/
│   ├── TerminalOptions.cs             # Configuration options
│   └── CursorStyle.cs                 # Cursor style enum
├── Interop/
│   ├── ITerminalJsInterop.cs          # JS interop interface
│   └── TerminalJsInterop.cs           # xterm.js wrapper
└── wwwroot/js/
    └── terminalInterop.js             # xterm.js ES module

src/app/                          # BlazingStory Sample App (Blazor Server)
├── Components/
│   ├── App.razor                      # BlazingStoryApp host
│   └── Pages/
│       ├── IndexPage.razor            # Main page
│       └── IFramePage.razor           # Story iframe page
├── Stories/
│   ├── InteractiveTerminal.stories.razor
│   ├── InteractiveTerminal.Themes.stories.razor
│   ├── InteractiveTerminal.Events.stories.razor
│   └── InteractiveTerminal.Advanced.stories.razor
└── wwwroot/
    └── app.css                        # shadcn/ui variables

src/e2e/                          # E2E Test Project (Playwright + WebApplicationFactory)
├── Infrastructure/
│   ├── BlazorWebApplicationFactory.cs  # Custom factory using Kestrel
│   ├── PlaywrightFixture.cs           # Shared Playwright browser fixture
│   └── E2EScenario.cs                 # Base class for E2E tests
├── SPEC0001.HomePage/                 # Home page E2E tests
├── SPEC0002.InteractiveTerminal/      # Terminal E2E tests
└── Spec.cs                            # Trait constants for traceability

src/test/                         # Unit Test Project
├── State/
│   ├── TerminalReducerTests.cs
│   └── TerminalStoreTests.cs
├── Services/
│   ├── ProcessExecutorTests.cs
│   └── InputBufferTests.cs
├── Components/
│   └── InteractiveTerminalTests.cs
└── Mocks/
    ├── MockProcessExecutor.cs
    └── MockTerminalJsInterop.cs

samples/                          # Reference implementations
├── blazingstory/                 # BlazingStory reference
└── cliwrap/                      # CliWrap reference
```

## Build Commands

```sh
# Build entire solution
dotnet build xterm.slnx

# Build specific project
dotnet build src/lib/LowlandTech.Components.Xterm.csproj

# Run all tests
dotnet test xterm.slnx

# Run tests by category
dotnet test src/test/LowlandTech.Components.Xterm.Tests.csproj --filter "FullyQualifiedName~State"
dotnet test src/test/LowlandTech.Components.Xterm.Tests.csproj --filter "FullyQualifiedName~Services"

# Run sample application (BlazingStory)
dotnet run --project src/app/LowlandTech.Sample.csproj

# Run E2E tests
dotnet test src/e2e/LowlandTech.Xterm.E2ETests.csproj
```

## Architecture

### State Management Pattern

The library uses a Redux-like pattern without external dependencies:

```csharp
// State - Immutable record
public sealed record TerminalState
{
    public bool IsRunning { get; init; }
    public int? ProcessId { get; init; }
    public string OutputBuffer { get; init; } = string.Empty;
    // ...
}

// Actions - Discriminated union
public abstract record TerminalAction
{
    public sealed record Start(string Shell, string? WorkingDirectory = null) : TerminalAction;
    public sealed record ReceiveOutput(string Data) : TerminalAction;
    public sealed record ProcessExited(int ExitCode) : TerminalAction;
    // ...
}

// Reducer - Pure function
public static TerminalState Reduce(TerminalState state, TerminalAction action) => action switch
{
    TerminalAction.Start start => state with { IsRunning = true, Shell = start.Shell },
    TerminalAction.ReceiveOutput output => state with { OutputBuffer = state.OutputBuffer + output.Data },
    // ...
};

// Store - Thread-safe with subscriptions
var store = new TerminalStore();
store.Subscribe(state => Console.WriteLine(state.IsRunning));
store.Dispatch(new TerminalAction.Start("pwsh"));
```

### Component Usage

```razor
<InteractiveTerminal
    Shell="pwsh"
    AutoStart="true"
    Theme="TerminalThemes.Dark"
    OnInput="@HandleInput"
    OnOutput="@HandleOutput"
    OnProcessExited="@HandleExit" />
```

### Available Themes

- `TerminalThemes.Dark` (default)
- `TerminalThemes.Light`
- `TerminalThemes.Monokai`
- `TerminalThemes.Dracula`

### JavaScript Interop

The library uses lazy-loaded ES modules for xterm.js:

```csharp
private readonly Lazy<Task<IJSObjectReference>> _moduleTask;
// Loads from: ./_content/LowlandTech.Components.Xterm/js/terminalInterop.js
```

xterm.js is loaded from CDN at runtime:
- `@xterm/xterm@5.5.0`
- `@xterm/addon-fit@0.10.0`

## Testing

### Unit Tests (src/test)

- **Framework**: xUnit with `xunit.runner.visualstudio`
- **Assertions**: FluentAssertions
- **Component Testing**: bUnit
- **Coverage**: coverlet.collector

#### Test Categories

- `State/` - Redux state management tests (reducer, store)
- `Services/` - Process executor and input buffer tests
- `Components/` - bUnit component tests
- `Mocks/` - Test doubles for interfaces

### E2E Tests (src/e2e)

- **Framework**: xUnit
- **Browser Automation**: Playwright
- **Test Server**: WebApplicationFactory with Kestrel
- **Pattern**: Given-When-Then (GWT) for readable tests

#### Architecture

The E2E tests use a custom `BlazorWebApplicationFactory` that:

1. Starts the Blazor Server application with Kestrel (not TestServer)
2. Binds to a dynamically assigned port
3. Provides the base URL for Playwright to connect to
4. Follows the pattern from [Daniel Donbavand's guide](https://danieldonbavand.com/2022/06/13/using-playwright-with-the-webapplicationfactory-to-test-a-blazor-application/)

#### Test Structure

```
SPEC####.[Feature]/
└── US##.[UserStory]/
    ├── US##.[UserStory].feature    # BDD-style scenario description
    └── SC##.[Scenario].cs          # Scenario implementation with xUnit
```

#### Writing E2E Tests

Inherit from `E2EScenario` and implement the GWT pattern:

```csharp
public class MyE2ETest : E2EScenario, IClassFixture<PlaywrightFixture>
{
    public MyE2ETest(PlaywrightFixture fixture) : base(fixture) { }

    // Setup preconditions
    protected override Task GivenAsync() => NavigateToAsync("/");

    // Execute action
    protected override Task WhenAsync() => WaitForBlazorAsync();

    [Fact]
    public async Task Then_ElementExists()
    {
        await ArrangeAndActAsync();
        var element = await Page.QuerySelectorAsync(".my-selector");
        Assert.NotNull(element);
    }
}
```

#### Setup Requirements

Before running E2E tests, install Playwright browsers:

```sh
cd src/e2e
dotnet playwright install chromium
```

## Dependencies

### Component Library (src/lib)
- `Microsoft.AspNetCore.Components.Web` - Blazor components
- `CliWrap` - Process execution

### Sample App (src/app)
- `BlazingStory` - Component documentation

### Test Project (src/test)
- `bunit` - Blazor component testing
- `FluentAssertions` - Fluent assertion library
- `xunit` - Test framework

### E2E Test Project (src/e2e)
- `Microsoft.Playwright` - Browser automation
- `Microsoft.AspNetCore.Mvc.Testing` - WebApplicationFactory for test hosting
- `xunit` - Test framework

## CSS Variables

The project uses shadcn/ui-inspired CSS variables:

```css
:root {
    --background: 0 0% 100%;
    --foreground: 222.2 84% 4.9%;
    --primary: 222.2 47.4% 11.2%;
    --terminal-bg: #1e1e1e;
    --terminal-fg: #d4d4d4;
    /* ... */
}
```
