# Product Requirements Document: Interactive Terminal Component

## Overview

**Product Name:** LowlandTech.Components.Xterm
**Version:** 1.0.0
**Target Framework:** .NET 10.0
**Document Date:** January 2026

### Summary

Create a Blazor component that provides an interactive terminal experience by integrating:
- **CliWrap** for process execution and stream management
- **XtermBlazor** (or custom xterm.js wrapper) for terminal UI rendering

The component will allow users to execute shell commands and interact with processes through a web-based terminal interface with full stdin/stdout/stderr support.

---

## Goals

1. Provide a ready-to-use Blazor component for interactive terminal sessions
2. Support bidirectional communication (user input → process stdin, process stdout → terminal display)
3. Handle long-running processes with real-time output streaming
4. Support cancellation and graceful process termination
5. Provide configurable terminal appearance and behavior

---

## Architecture

### Component Hierarchy

```
┌─────────────────────────────────────────────────────────────┐
│                    InteractiveTerminal                       │
│  (Main component - orchestrates everything)                  │
├─────────────────────────────────────────────────────────────┤
│                                                              │
│  ┌─────────────────────┐    ┌─────────────────────────────┐ │
│  │   Xterm Component   │    │    ProcessExecutor          │ │
│  │   (UI Layer)        │◄──►│    (CliWrap Wrapper)        │ │
│  │                     │    │                             │ │
│  │  - Renders terminal │    │  - Manages process lifecycle│ │
│  │  - Captures input   │    │  - Handles stdin pipe       │ │
│  │  - Displays output  │    │  - Streams stdout/stderr    │ │
│  └─────────────────────┘    └─────────────────────────────┘ │
│                                                              │
└─────────────────────────────────────────────────────────────┘
```

### Data Flow

```
User Types → OnData Event → InputBuffer → PipeSource → Process Stdin
                                                            │
Process Stdout ← PipeTarget.ToDelegate ← OutputHandler ◄───┘
      │
      ▼
Terminal.Write() → Xterm UI → User Sees Output
```

---

## Component Specifications

### 1. InteractiveTerminal Component

**File:** `src/lib/InteractiveTerminal.razor`

#### Parameters

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `Shell` | `string` | Platform-dependent | Shell executable (cmd.exe, bash, pwsh) |
| `WorkingDirectory` | `string?` | `null` | Initial working directory |
| `EnvironmentVariables` | `Dictionary<string, string?>?` | `null` | Additional environment variables |
| `Options` | `TerminalOptions` | Default theme | Xterm terminal options |
| `Addons` | `HashSet<string>` | `["addon-fit"]` | Xterm addons to load |
| `AutoStart` | `bool` | `true` | Start shell on component initialization |
| `Class` | `string?` | `null` | CSS class for container |
| `Style` | `string?` | `null` | Inline styles for container |

#### Events

| Event | Type | Description |
|-------|------|-------------|
| `OnProcessStarted` | `EventCallback<int>` | Fired when process starts (provides PID) |
| `OnProcessExited` | `EventCallback<int>` | Fired when process exits (provides exit code) |
| `OnOutputReceived` | `EventCallback<string>` | Fired for each stdout chunk |
| `OnErrorReceived` | `EventCallback<string>` | Fired for each stderr chunk |
| `OnTerminalReady` | `EventCallback` | Fired when terminal is initialized |

#### Public Methods

| Method | Signature | Description |
|--------|-----------|-------------|
| `StartAsync` | `Task StartAsync(CancellationToken ct = default)` | Start the shell process |
| `StopAsync` | `Task StopAsync(bool graceful = true)` | Stop the running process |
| `SendInputAsync` | `Task SendInputAsync(string input)` | Send input to process stdin |
| `SendLineAsync` | `Task SendLineAsync(string line)` | Send input with newline |
| `ClearAsync` | `Task ClearAsync()` | Clear terminal display |
| `WriteAsync` | `Task WriteAsync(string text)` | Write directly to terminal (not stdin) |
| `FocusAsync` | `Task FocusAsync()` | Focus the terminal |

---

### 2. ProcessExecutor Service

**File:** `src/lib/Services/ProcessExecutor.cs`

This internal service wraps CliWrap to manage process lifecycle.

```csharp
public interface IProcessExecutor : IAsyncDisposable
{
    int? ProcessId { get; }
    bool IsRunning { get; }

    event Action<string>? OnStdOut;
    event Action<string>? OnStdErr;
    event Action<int>? OnExited;

    Task StartAsync(ProcessOptions options, CancellationToken ct = default);
    Task WriteInputAsync(string input, CancellationToken ct = default);
    Task StopAsync(bool graceful = true, CancellationToken ct = default);
}

public record ProcessOptions
{
    public required string TargetFile { get; init; }
    public string[]? Arguments { get; init; }
    public string? WorkingDirectory { get; init; }
    public Dictionary<string, string?>? EnvironmentVariables { get; init; }
    public Encoding? InputEncoding { get; init; }
    public Encoding? OutputEncoding { get; init; }
}
```

#### Implementation Details

The ProcessExecutor will use CliWrap's event stream API for real-time output:

```csharp
// Pseudo-implementation
public async Task StartAsync(ProcessOptions options, CancellationToken ct)
{
    var cmd = Cli.Wrap(options.TargetFile)
        .WithArguments(options.Arguments ?? [])
        .WithWorkingDirectory(options.WorkingDirectory ?? "")
        .WithEnvironmentVariables(builder =>
        {
            foreach (var (key, value) in options.EnvironmentVariables ?? [])
                builder.Set(key, value);
        })
        .WithStandardInputPipe(PipeSource.Create(async (stream, token) =>
        {
            // Continuously read from input channel and write to process
            await foreach (var input in _inputChannel.Reader.ReadAllAsync(token))
            {
                await stream.WriteAsync(Encoding.UTF8.GetBytes(input), token);
                await stream.FlushAsync(token);
            }
        }))
        .WithValidation(CommandResultValidation.None);

    await foreach (var evt in cmd.ListenAsync(ct))
    {
        switch (evt)
        {
            case StartedCommandEvent started:
                ProcessId = started.ProcessId;
                break;
            case StandardOutputCommandEvent stdout:
                OnStdOut?.Invoke(stdout.Text);
                break;
            case StandardErrorCommandEvent stderr:
                OnStdErr?.Invoke(stderr.Text);
                break;
            case ExitedCommandEvent exited:
                OnExited?.Invoke(exited.ExitCode);
                break;
        }
    }
}
```

---

### 3. InputBuffer Service

**File:** `src/lib/Services/InputBuffer.cs`

Handles input buffering and line editing support.

```csharp
public interface IInputBuffer
{
    void Append(string data);
    void AppendLine(string line);
    bool TryFlush(out string? data);
    void Clear();
}
```

---

### 4. TerminalThemes Static Class

**File:** `src/lib/Themes/TerminalThemes.cs`

Predefined terminal themes for easy configuration.

```csharp
public static class TerminalThemes
{
    public static TerminalOptions Default => new()
    {
        CursorBlink = true,
        CursorStyle = CursorStyle.Block,
        FontFamily = "Cascadia Code, Consolas, monospace",
        FontSize = 14,
        Theme = new()
        {
            Background = "#1e1e1e",
            Foreground = "#d4d4d4",
            Cursor = "#aeafad",
            // ... ANSI colors
        }
    };

    public static TerminalOptions Monokai => new() { /* ... */ };
    public static TerminalOptions Dracula => new() { /* ... */ };
    public static TerminalOptions SolarizedDark => new() { /* ... */ };
    public static TerminalOptions SolarizedLight => new() { /* ... */ };
}
```

---

## BlazingStory Integration

The component will be presented using [BlazingStory](https://github.com/jsakamoto/BlazingStory), a Storybook clone for Blazor. This provides an interactive UI catalog for developing and documenting the component in isolation.

### Project Structure

```
src/
├── lib/                                    # Component library
│   └── LowlandTech.Components.Xterm.csproj
├── app/                                    # BlazingStory application
│   ├── LowlandTech.Sample.csproj
│   ├── Program.cs
│   ├── App.razor
│   ├── _Imports.razor
│   ├── Shared/
│   │   ├── DefaultLayout.razor             # Default story layout
│   │   └── FullScreenLayout.razor          # Full-screen terminal layout
│   └── Stories/
│       └── InteractiveTerminal.stories.razor
└── test/
    └── LowlandTech.Components.Xterm.Tests.csproj
```

### BlazingStory App Setup

#### App.razor

```razor
<BlazingStoryApp Assemblies="[typeof(App).Assembly]"
                 DefaultLayout="typeof(DefaultLayout)"
                 EnableHotReloading="true">
</BlazingStoryApp>
```

#### Program.cs

```csharp
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using LowlandTech.Sample;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

await builder.Build().RunAsync();
```

#### _Imports.razor

```razor
@using System.Net.Http
@using System.Net.Http.Json
@using Microsoft.AspNetCore.Components.Forms
@using Microsoft.AspNetCore.Components.Routing
@using Microsoft.AspNetCore.Components.Web
@using Microsoft.AspNetCore.Components.Web.Virtualization
@using Microsoft.AspNetCore.Components.WebAssembly.Http
@using Microsoft.JSInterop
@using BlazingStory.Components
@using BlazingStory.Types
@using LowlandTech.Components.Xterm
@using LowlandTech.Sample
@using LowlandTech.Sample.Shared
@using LowlandTech.Sample.Stories
```

### Story Layouts

#### Shared/DefaultLayout.razor

```razor
<div style="padding: 1rem;">
    @ChildContent
</div>

@code {
    [Parameter]
    public RenderFragment? ChildContent { get; set; }
}
```

#### Shared/FullScreenLayout.razor

```razor
<div style="position: absolute; inset: 1rem;">
    @ChildContent
</div>

@code {
    [Parameter]
    public RenderFragment? ChildContent { get; set; }
}
```

### Component Stories

#### Stories/InteractiveTerminal.stories.razor

```razor
@attribute [Stories("Components/InteractiveTerminal")]

<Stories TComponent="InteractiveTerminal" Layout="typeof(FullScreenLayout)">

    @* Configure control types for parameters *@
    <ArgType For="_ => _.Shell" Control="ControlType.Text" />
    <ArgType For="_ => _.WorkingDirectory" Control="ControlType.Text" />
    <ArgType For="_ => _.AutoStart" Control="ControlType.Boolean" />

    @* Story: Default - Basic interactive shell *@
    <Story Name="Default">
        <Description>
            A basic interactive terminal with default settings.
            The shell starts automatically and accepts user input.
        </Description>
        <Arguments>
            <Arg For="_ => _.AutoStart" Value="true" />
        </Arguments>
        <Template>
            <InteractiveTerminal @attributes="context.Args" />
        </Template>
    </Story>

    @* Story: PowerShell - Windows PowerShell terminal *@
    <Story Name="PowerShell">
        <Description>
            Terminal configured to use PowerShell as the shell.
        </Description>
        <Arguments>
            <Arg For="_ => _.Shell" Value='"pwsh"' />
            <Arg For="_ => _.AutoStart" Value="true" />
        </Arguments>
        <Template>
            <InteractiveTerminal @attributes="context.Args" />
        </Template>
    </Story>

    @* Story: CMD - Windows Command Prompt *@
    <Story Name="Command Prompt">
        <Description>
            Terminal configured to use Windows Command Prompt.
        </Description>
        <Arguments>
            <Arg For="_ => _.Shell" Value='"cmd.exe"' />
            <Arg For="_ => _.AutoStart" Value="true" />
        </Arguments>
        <Template>
            <InteractiveTerminal @attributes="context.Args" />
        </Template>
    </Story>

    @* Story: Manual Start - Terminal that doesn't auto-start *@
    <Story Name="Manual Start">
        <Description>
            Terminal with AutoStart disabled. Use the Start button to begin the session.
        </Description>
        <Arguments>
            <Arg For="_ => _.AutoStart" Value="false" />
        </Arguments>
        <Template>
            <div>
                <button @onclick="StartTerminal" disabled="@_isRunning">Start Terminal</button>
                <button @onclick="StopTerminal" disabled="@(!_isRunning)">Stop Terminal</button>
            </div>
            <InteractiveTerminal @ref="_terminal"
                                 @attributes="context.Args"
                                 OnProcessStarted="@(_ => { _isRunning = true; StateHasChanged(); })"
                                 OnProcessExited="@(_ => { _isRunning = false; StateHasChanged(); })" />

            @code {
                private InteractiveTerminal? _terminal;
                private bool _isRunning;

                private async Task StartTerminal() => await _terminal!.StartAsync();
                private async Task StopTerminal() => await _terminal!.StopAsync();
            }
        </Template>
    </Story>

    @* Story: Custom Working Directory *@
    <Story Name="Custom Working Directory">
        <Description>
            Terminal starting in a specific working directory.
        </Description>
        <Arguments>
            <Arg For="_ => _.WorkingDirectory" Value='"C:\\Users"' />
            <Arg For="_ => _.AutoStart" Value="true" />
        </Arguments>
        <Template>
            <InteractiveTerminal @attributes="context.Args" />
        </Template>
    </Story>

</Stories>
```

#### Stories/InteractiveTerminal.Themes.stories.razor

```razor
@attribute [Stories("Components/InteractiveTerminal/Themes")]

<Stories TComponent="InteractiveTerminal" Layout="typeof(FullScreenLayout)">

    @* Story: Default Theme *@
    <Story Name="Default Theme">
        <Description>
            Terminal with the default dark theme (VS Code inspired).
        </Description>
        <Template>
            <InteractiveTerminal Options="TerminalThemes.Default" @attributes="context.Args" />
        </Template>
    </Story>

    @* Story: Monokai Theme *@
    <Story Name="Monokai">
        <Description>
            Terminal with Monokai color scheme.
        </Description>
        <Template>
            <InteractiveTerminal Options="TerminalThemes.Monokai" @attributes="context.Args" />
        </Template>
    </Story>

    @* Story: Dracula Theme *@
    <Story Name="Dracula">
        <Description>
            Terminal with Dracula color scheme.
        </Description>
        <Template>
            <InteractiveTerminal Options="TerminalThemes.Dracula" @attributes="context.Args" />
        </Template>
    </Story>

    @* Story: Solarized Dark Theme *@
    <Story Name="Solarized Dark">
        <Description>
            Terminal with Solarized Dark color scheme.
        </Description>
        <Template>
            <InteractiveTerminal Options="TerminalThemes.SolarizedDark" @attributes="context.Args" />
        </Template>
    </Story>

    @* Story: Solarized Light Theme *@
    <Story Name="Solarized Light">
        <Description>
            Terminal with Solarized Light color scheme for bright environments.
        </Description>
        <Template>
            <InteractiveTerminal Options="TerminalThemes.SolarizedLight" @attributes="context.Args" />
        </Template>
    </Story>

    @* Story: Custom Theme *@
    <Story Name="Custom Theme">
        <Description>
            Terminal with a custom theme configuration.
        </Description>
        <Template>
            <InteractiveTerminal Options="_customOptions" @attributes="context.Args" />

            @code {
                private TerminalOptions _customOptions = new()
                {
                    CursorBlink = true,
                    CursorStyle = CursorStyle.Underline,
                    FontSize = 16,
                    FontFamily = "Fira Code, monospace",
                    Theme = new()
                    {
                        Background = "#0d1117",
                        Foreground = "#c9d1d9",
                        Cursor = "#58a6ff",
                        CursorAccent = "#0d1117",
                        SelectionBackground = "#264f78",
                        Black = "#484f58",
                        Red = "#ff7b72",
                        Green = "#3fb950",
                        Yellow = "#d29922",
                        Blue = "#58a6ff",
                        Magenta = "#bc8cff",
                        Cyan = "#39c5cf",
                        White = "#b1bac4",
                    }
                };
            }
        </Template>
    </Story>

</Stories>
```

#### Stories/InteractiveTerminal.Events.stories.razor

```razor
@attribute [Stories("Components/InteractiveTerminal/Events")]

<Stories TComponent="InteractiveTerminal" Layout="typeof(DefaultLayout)">

    @* Story: Event Logging *@
    <Story Name="Event Logging">
        <Description>
            Demonstrates all terminal events with a live event log.
            Interact with the terminal to see events fire in real-time.
        </Description>
        <Template>
            <div style="display: grid; grid-template-columns: 1fr 300px; gap: 1rem; height: 400px;">
                <div style="border: 1px solid #333; border-radius: 4px; overflow: hidden;">
                    <InteractiveTerminal @ref="_terminal"
                                         OnTerminalReady="@(() => Log("OnTerminalReady", "Terminal initialized"))"
                                         OnProcessStarted="@(pid => Log("OnProcessStarted", $"PID: {pid}"))"
                                         OnProcessExited="@(code => Log("OnProcessExited", $"Exit code: {code}"))"
                                         OnOutputReceived="@(s => Log("OnOutputReceived", s.TrimEnd()))"
                                         OnErrorReceived="@(s => Log("OnErrorReceived", s.TrimEnd()))"
                                         @attributes="context.Args" />
                </div>

                <div style="background: #1e1e1e; border-radius: 4px; padding: 0.5rem; overflow-y: auto;">
                    <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 0.5rem;">
                        <strong style="color: #fff;">Event Log</strong>
                        <button @onclick="ClearLog" style="font-size: 0.75rem;">Clear</button>
                    </div>
                    @foreach (var entry in _eventLog.TakeLast(50).Reverse())
                    {
                        <div style="font-family: monospace; font-size: 0.75rem; color: #ccc; margin-bottom: 0.25rem; word-break: break-all;">
                            <span style="color: #888;">@entry.Time</span>
                            <span style="color: #4fc1ff;">@entry.Event</span>:
                            <span>@entry.Data</span>
                        </div>
                    }
                </div>
            </div>

            @code {
                private InteractiveTerminal? _terminal;
                private List<(string Time, string Event, string Data)> _eventLog = new();

                private void Log(string eventName, string data)
                {
                    _eventLog.Add((DateTime.Now.ToString("HH:mm:ss.fff"), eventName, data));
                    StateHasChanged();
                }

                private void ClearLog()
                {
                    _eventLog.Clear();
                    StateHasChanged();
                }
            }
        </Template>
    </Story>

    @* Story: Process Lifecycle *@
    <Story Name="Process Lifecycle">
        <Description>
            Demonstrates starting, stopping, and restarting the terminal process.
        </Description>
        <Arguments>
            <Arg For="_ => _.AutoStart" Value="false" />
        </Arguments>
        <Template>
            <div style="margin-bottom: 1rem;">
                <button @onclick="Start" disabled="@_isRunning">Start</button>
                <button @onclick="Stop" disabled="@(!_isRunning)">Stop (Graceful)</button>
                <button @onclick="Kill" disabled="@(!_isRunning)">Kill (Force)</button>
                <span style="margin-left: 1rem; color: @(_isRunning ? "green" : "gray");">
                    @(_isRunning ? "● Running" : "○ Stopped")
                </span>
            </div>

            <div style="height: 300px; border: 1px solid #333; border-radius: 4px; overflow: hidden;">
                <InteractiveTerminal @ref="_terminal"
                                     OnProcessStarted="@(_ => { _isRunning = true; StateHasChanged(); })"
                                     OnProcessExited="@(_ => { _isRunning = false; StateHasChanged(); })"
                                     @attributes="context.Args" />
            </div>

            @code {
                private InteractiveTerminal? _terminal;
                private bool _isRunning;

                private async Task Start() => await _terminal!.StartAsync();
                private async Task Stop() => await _terminal!.StopAsync(graceful: true);
                private async Task Kill() => await _terminal!.StopAsync(graceful: false);
            }
        </Template>
    </Story>

</Stories>
```

#### Stories/InteractiveTerminal.Advanced.stories.razor

```razor
@attribute [Stories("Components/InteractiveTerminal/Advanced")]

<Stories TComponent="InteractiveTerminal" Layout="typeof(DefaultLayout)">

    @* Story: Multiple Terminals *@
    <Story Name="Multiple Terminals">
        <Description>
            Multiple terminal instances running side by side with different shells.
        </Description>
        <Template>
            <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 1rem; height: 400px;">
                <div>
                    <h4 style="margin: 0 0 0.5rem 0; color: #ccc;">PowerShell</h4>
                    <div style="height: calc(100% - 2rem); border: 1px solid #333; border-radius: 4px; overflow: hidden;">
                        <InteractiveTerminal Shell="pwsh" Options="TerminalThemes.Default" />
                    </div>
                </div>
                <div>
                    <h4 style="margin: 0 0 0.5rem 0; color: #ccc;">Command Prompt</h4>
                    <div style="height: calc(100% - 2rem); border: 1px solid #333; border-radius: 4px; overflow: hidden;">
                        <InteractiveTerminal Shell="cmd.exe" Options="TerminalThemes.Monokai" />
                    </div>
                </div>
            </div>
        </Template>
    </Story>

    @* Story: Programmatic Input *@
    <Story Name="Programmatic Input">
        <Description>
            Send commands to the terminal programmatically using the SendLineAsync method.
        </Description>
        <Template>
            <div style="margin-bottom: 1rem; display: flex; gap: 0.5rem;">
                <input @bind="_command" placeholder="Enter command..." style="flex: 1; padding: 0.5rem;" />
                <button @onclick="SendCommand">Send</button>
                <button @onclick="Clear">Clear Terminal</button>
            </div>

            <div style="height: 300px; border: 1px solid #333; border-radius: 4px; overflow: hidden;">
                <InteractiveTerminal @ref="_terminal" @attributes="context.Args" />
            </div>

            <div style="margin-top: 0.5rem; color: #888; font-size: 0.875rem;">
                Try: <code>echo Hello World</code>, <code>dir</code>, <code>hostname</code>
            </div>

            @code {
                private InteractiveTerminal? _terminal;
                private string _command = "echo Hello from BlazingStory!";

                private async Task SendCommand()
                {
                    if (!string.IsNullOrWhiteSpace(_command))
                    {
                        await _terminal!.SendLineAsync(_command);
                    }
                }

                private async Task Clear() => await _terminal!.ClearAsync();
            }
        </Template>
    </Story>

    @* Story: Environment Variables *@
    <Story Name="Environment Variables">
        <Description>
            Terminal with custom environment variables set.
        </Description>
        <Template>
            <InteractiveTerminal EnvironmentVariables="_envVars" @attributes="context.Args" />

            @code {
                private Dictionary<string, string?> _envVars = new()
                {
                    ["MY_APP_NAME"] = "BlazingStory Terminal Demo",
                    ["MY_APP_VERSION"] = "1.0.0",
                    ["MY_APP_ENV"] = "development"
                };
            }
        </Template>
    </Story>

</Stories>
```

### Dependencies for BlazingStory App

**src/app/LowlandTech.Sample.csproj:**
```xml
<Project Sdk="Microsoft.NET.Sdk.BlazorWebAssembly">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <GenerateDocumentationFile>true</GenerateDocumentationFile>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="BlazingStory" Version="1.0.0-preview.65" />
    <PackageReference Include="Microsoft.AspNetCore.Components.WebAssembly" Version="10.0.2" />
    <PackageReference Include="Microsoft.AspNetCore.Components.WebAssembly.DevServer" Version="10.0.2" PrivateAssets="all" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\lib\LowlandTech.Components.Xterm.csproj" />
  </ItemGroup>

</Project>
```

---

## Test Specifications (bUnit)

### File Structure

```
src/test/
├── InteractiveTerminalTests.cs     # Main component tests
├── ProcessExecutorTests.cs         # Service unit tests
├── InputBufferTests.cs             # Input handling tests
├── Mocks/
│   ├── MockProcessExecutor.cs      # Test double for process execution
│   └── MockJSRuntime.cs            # Mock JS interop
└── Fixtures/
    └── TestContext.cs              # Shared test setup
```

### Test Cases

#### InteractiveTerminalTests.cs

```csharp
namespace LowlandTech.Components.Xterm.Tests;

public class InteractiveTerminalTests : TestContext
{
    public InteractiveTerminalTests()
    {
        // Register mock services
        Services.AddSingleton<IProcessExecutor, MockProcessExecutor>();
        JSInterop.SetupVoid("XtermBlazor.registerTerminal", _ => true);
        JSInterop.Setup<int>("XtermBlazor.getRows", _ => true).SetResult(24);
        JSInterop.Setup<int>("XtermBlazor.getColumns", _ => true).SetResult(80);
    }

    [Fact]
    public void Renders_Terminal_Container()
    {
        // Act
        var cut = RenderComponent<InteractiveTerminal>();

        // Assert
        cut.Find(".interactive-terminal").Should().NotBeNull();
    }

    [Fact]
    public void Applies_Custom_CssClass()
    {
        // Act
        var cut = RenderComponent<InteractiveTerminal>(parameters =>
            parameters.Add(p => p.Class, "my-custom-class"));

        // Assert
        cut.Find(".interactive-terminal").ClassList.Should().Contain("my-custom-class");
    }

    [Fact]
    public async Task AutoStart_True_Starts_Process_OnInitialized()
    {
        // Arrange
        var processStarted = false;

        // Act
        var cut = RenderComponent<InteractiveTerminal>(parameters => parameters
            .Add(p => p.AutoStart, true)
            .Add(p => p.OnProcessStarted, EventCallback.Factory.Create<int>(this, _ => processStarted = true)));

        await cut.InvokeAsync(() => Task.Delay(100));

        // Assert
        processStarted.Should().BeTrue();
    }

    [Fact]
    public async Task AutoStart_False_Does_Not_Start_Process()
    {
        // Arrange
        var processStarted = false;

        // Act
        var cut = RenderComponent<InteractiveTerminal>(parameters => parameters
            .Add(p => p.AutoStart, false)
            .Add(p => p.OnProcessStarted, EventCallback.Factory.Create<int>(this, _ => processStarted = true)));

        await cut.InvokeAsync(() => Task.Delay(100));

        // Assert
        processStarted.Should().BeFalse();
    }

    [Fact]
    public async Task StartAsync_Invokes_OnProcessStarted_Callback()
    {
        // Arrange
        int? receivedPid = null;
        var cut = RenderComponent<InteractiveTerminal>(parameters => parameters
            .Add(p => p.AutoStart, false)
            .Add(p => p.OnProcessStarted, EventCallback.Factory.Create<int>(this, pid => receivedPid = pid)));

        // Act
        await cut.Instance.StartAsync();

        // Assert
        receivedPid.Should().NotBeNull();
    }

    [Fact]
    public async Task SendInputAsync_Writes_To_Process_Stdin()
    {
        // Arrange
        var mockExecutor = Services.GetRequiredService<IProcessExecutor>() as MockProcessExecutor;
        var cut = RenderComponent<InteractiveTerminal>(p => p.Add(x => x.AutoStart, true));
        await cut.InvokeAsync(() => Task.Delay(50));

        // Act
        await cut.Instance.SendInputAsync("test input");

        // Assert
        mockExecutor!.WrittenInputs.Should().Contain("test input");
    }

    [Fact]
    public async Task SendLineAsync_Appends_Newline_To_Input()
    {
        // Arrange
        var mockExecutor = Services.GetRequiredService<IProcessExecutor>() as MockProcessExecutor;
        var cut = RenderComponent<InteractiveTerminal>(p => p.Add(x => x.AutoStart, true));
        await cut.InvokeAsync(() => Task.Delay(50));

        // Act
        await cut.Instance.SendLineAsync("test");

        // Assert
        mockExecutor!.WrittenInputs.Should().Contain(s => s.EndsWith(Environment.NewLine) || s.EndsWith("\n"));
    }

    [Fact]
    public async Task StopAsync_Terminates_Running_Process()
    {
        // Arrange
        var processExited = false;
        var cut = RenderComponent<InteractiveTerminal>(parameters => parameters
            .Add(p => p.AutoStart, true)
            .Add(p => p.OnProcessExited, EventCallback.Factory.Create<int>(this, _ => processExited = true)));

        await cut.InvokeAsync(() => Task.Delay(50));

        // Act
        await cut.Instance.StopAsync();

        // Assert
        processExited.Should().BeTrue();
    }

    [Fact]
    public async Task Process_Stdout_Triggers_OnOutputReceived()
    {
        // Arrange
        var receivedOutput = new List<string>();
        var mockExecutor = Services.GetRequiredService<IProcessExecutor>() as MockProcessExecutor;

        var cut = RenderComponent<InteractiveTerminal>(parameters => parameters
            .Add(p => p.AutoStart, true)
            .Add(p => p.OnOutputReceived, EventCallback.Factory.Create<string>(this, s => receivedOutput.Add(s))));

        await cut.InvokeAsync(() => Task.Delay(50));

        // Act
        mockExecutor!.SimulateStdOut("Hello from process");
        await cut.InvokeAsync(() => Task.Delay(50));

        // Assert
        receivedOutput.Should().Contain("Hello from process");
    }

    [Fact]
    public async Task Process_Stderr_Triggers_OnErrorReceived()
    {
        // Arrange
        var receivedErrors = new List<string>();
        var mockExecutor = Services.GetRequiredService<IProcessExecutor>() as MockProcessExecutor;

        var cut = RenderComponent<InteractiveTerminal>(parameters => parameters
            .Add(p => p.AutoStart, true)
            .Add(p => p.OnErrorReceived, EventCallback.Factory.Create<string>(this, s => receivedErrors.Add(s))));

        await cut.InvokeAsync(() => Task.Delay(50));

        // Act
        mockExecutor!.SimulateStdErr("Error occurred");
        await cut.InvokeAsync(() => Task.Delay(50));

        // Assert
        receivedErrors.Should().Contain("Error occurred");
    }

    [Fact]
    public void Shell_Parameter_Uses_Platform_Default_When_Not_Specified()
    {
        // Act
        var cut = RenderComponent<InteractiveTerminal>();

        // Assert - should not throw, uses platform default
        cut.Instance.Should().NotBeNull();
    }

    [Fact]
    public void Options_Parameter_Configures_Terminal_Appearance()
    {
        // Arrange
        var options = new TerminalOptions
        {
            CursorBlink = true,
            FontSize = 16,
            Theme = new() { Background = "#000000" }
        };

        // Act
        var cut = RenderComponent<InteractiveTerminal>(p => p.Add(x => x.Options, options));

        // Assert
        cut.Instance.Should().NotBeNull();
        // Terminal options passed to Xterm component
    }

    [Fact]
    public async Task ClearAsync_Clears_Terminal_Display()
    {
        // Arrange
        var cut = RenderComponent<InteractiveTerminal>();
        JSInterop.SetupVoid("XtermBlazor.invokeCommand", _ => true);

        // Act
        await cut.Instance.ClearAsync();

        // Assert - verify JS interop was called
        JSInterop.VerifyInvoke("XtermBlazor.invokeCommand");
    }

    [Fact]
    public async Task WriteAsync_Writes_Directly_To_Terminal()
    {
        // Arrange
        var cut = RenderComponent<InteractiveTerminal>();
        JSInterop.SetupVoid("XtermBlazor.write", _ => true);

        // Act
        await cut.Instance.WriteAsync("Direct output");

        // Assert
        JSInterop.VerifyInvoke("XtermBlazor.write");
    }

    [Fact]
    public async Task Disposing_Component_Stops_Process()
    {
        // Arrange
        var mockExecutor = Services.GetRequiredService<IProcessExecutor>() as MockProcessExecutor;
        var cut = RenderComponent<InteractiveTerminal>(p => p.Add(x => x.AutoStart, true));
        await cut.InvokeAsync(() => Task.Delay(50));

        // Act
        cut.Dispose();

        // Assert
        mockExecutor!.StopCalled.Should().BeTrue();
    }
}
```

#### ProcessExecutorTests.cs

```csharp
namespace LowlandTech.Components.Xterm.Tests;

public class ProcessExecutorTests
{
    [Fact]
    public async Task StartAsync_Sets_ProcessId()
    {
        // Arrange
        var executor = new ProcessExecutor();
        var options = new ProcessOptions
        {
            TargetFile = GetEchoCommand(),
            Arguments = ["Hello"]
        };

        // Act
        _ = executor.StartAsync(options);
        await Task.Delay(100);

        // Assert
        executor.ProcessId.Should().NotBeNull();
        executor.ProcessId.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task StartAsync_Raises_OnStdOut_For_Output()
    {
        // Arrange
        var executor = new ProcessExecutor();
        var output = new List<string>();
        executor.OnStdOut += s => output.Add(s);

        var options = new ProcessOptions
        {
            TargetFile = GetEchoCommand(),
            Arguments = ["test output"]
        };

        // Act
        await executor.StartAsync(options);

        // Assert
        output.Should().Contain(s => s.Contains("test output"));
    }

    [Fact]
    public async Task StartAsync_Raises_OnExited_When_Complete()
    {
        // Arrange
        var executor = new ProcessExecutor();
        int? exitCode = null;
        executor.OnExited += code => exitCode = code;

        var options = new ProcessOptions
        {
            TargetFile = GetEchoCommand(),
            Arguments = ["done"]
        };

        // Act
        await executor.StartAsync(options);

        // Assert
        exitCode.Should().Be(0);
    }

    [Fact]
    public async Task WriteInputAsync_Sends_Data_To_Stdin()
    {
        // Arrange
        var executor = new ProcessExecutor();
        var output = new List<string>();
        executor.OnStdOut += s => output.Add(s);

        var options = new ProcessOptions
        {
            TargetFile = GetCatCommand() // reads from stdin and echoes
        };

        var task = executor.StartAsync(options);
        await Task.Delay(100);

        // Act
        await executor.WriteInputAsync("hello from stdin\n");
        await Task.Delay(100);

        // Assert
        output.Should().Contain(s => s.Contains("hello from stdin"));
    }

    [Fact]
    public async Task StopAsync_Terminates_Process()
    {
        // Arrange
        var executor = new ProcessExecutor();
        int? exitCode = null;
        executor.OnExited += code => exitCode = code;

        var options = new ProcessOptions
        {
            TargetFile = GetSleepCommand(),
            Arguments = ["60"]
        };

        var task = executor.StartAsync(options);
        await Task.Delay(100);

        executor.IsRunning.Should().BeTrue();

        // Act
        await executor.StopAsync(graceful: false);

        // Assert
        executor.IsRunning.Should().BeFalse();
        exitCode.Should().NotBeNull();
    }

    [Fact]
    public async Task WorkingDirectory_Is_Applied()
    {
        // Arrange
        var executor = new ProcessExecutor();
        var output = new List<string>();
        executor.OnStdOut += s => output.Add(s);

        var tempDir = Path.GetTempPath();
        var options = new ProcessOptions
        {
            TargetFile = GetPwdCommand(),
            WorkingDirectory = tempDir
        };

        // Act
        await executor.StartAsync(options);

        // Assert
        output.Should().Contain(s => s.Contains(tempDir.TrimEnd(Path.DirectorySeparatorChar)));
    }

    [Fact]
    public async Task EnvironmentVariables_Are_Applied()
    {
        // Arrange
        var executor = new ProcessExecutor();
        var output = new List<string>();
        executor.OnStdOut += s => output.Add(s);

        var options = new ProcessOptions
        {
            TargetFile = GetEnvCommand(),
            Arguments = ["TEST_VAR"],
            EnvironmentVariables = new() { ["TEST_VAR"] = "test_value" }
        };

        // Act
        await executor.StartAsync(options);

        // Assert
        output.Should().Contain(s => s.Contains("test_value"));
    }

    // Platform-specific command helpers
    private static string GetEchoCommand() =>
        OperatingSystem.IsWindows() ? "cmd.exe" : "echo";

    private static string GetCatCommand() =>
        OperatingSystem.IsWindows() ? "more" : "cat";

    private static string GetSleepCommand() =>
        OperatingSystem.IsWindows() ? "timeout" : "sleep";

    private static string GetPwdCommand() =>
        OperatingSystem.IsWindows() ? "cd" : "pwd";

    private static string GetEnvCommand() =>
        OperatingSystem.IsWindows() ? "echo" : "printenv";
}
```

#### InputBufferTests.cs

```csharp
namespace LowlandTech.Components.Xterm.Tests;

public class InputBufferTests
{
    [Fact]
    public void Append_Adds_Data_To_Buffer()
    {
        // Arrange
        var buffer = new InputBuffer();

        // Act
        buffer.Append("test");

        // Assert
        buffer.TryFlush(out var data).Should().BeTrue();
        data.Should().Be("test");
    }

    [Fact]
    public void Append_Multiple_Times_Concatenates_Data()
    {
        // Arrange
        var buffer = new InputBuffer();

        // Act
        buffer.Append("hello ");
        buffer.Append("world");

        // Assert
        buffer.TryFlush(out var data).Should().BeTrue();
        data.Should().Be("hello world");
    }

    [Fact]
    public void AppendLine_Adds_Newline()
    {
        // Arrange
        var buffer = new InputBuffer();

        // Act
        buffer.AppendLine("test");

        // Assert
        buffer.TryFlush(out var data).Should().BeTrue();
        data.Should().EndWith(Environment.NewLine);
    }

    [Fact]
    public void TryFlush_Returns_False_When_Empty()
    {
        // Arrange
        var buffer = new InputBuffer();

        // Act & Assert
        buffer.TryFlush(out var data).Should().BeFalse();
        data.Should().BeNull();
    }

    [Fact]
    public void TryFlush_Clears_Buffer()
    {
        // Arrange
        var buffer = new InputBuffer();
        buffer.Append("test");

        // Act
        buffer.TryFlush(out _);

        // Assert
        buffer.TryFlush(out var data).Should().BeFalse();
        data.Should().BeNull();
    }

    [Fact]
    public void Clear_Empties_Buffer()
    {
        // Arrange
        var buffer = new InputBuffer();
        buffer.Append("test data");

        // Act
        buffer.Clear();

        // Assert
        buffer.TryFlush(out var data).Should().BeFalse();
    }
}
```

#### MockProcessExecutor.cs

```csharp
namespace LowlandTech.Components.Xterm.Tests.Mocks;

public class MockProcessExecutor : IProcessExecutor
{
    public int? ProcessId { get; private set; }
    public bool IsRunning { get; private set; }
    public bool StopCalled { get; private set; }
    public List<string> WrittenInputs { get; } = new();

    public event Action<string>? OnStdOut;
    public event Action<string>? OnStdErr;
    public event Action<int>? OnExited;

    public Task StartAsync(ProcessOptions options, CancellationToken ct = default)
    {
        ProcessId = Random.Shared.Next(1000, 9999);
        IsRunning = true;
        return Task.CompletedTask;
    }

    public Task WriteInputAsync(string input, CancellationToken ct = default)
    {
        WrittenInputs.Add(input);
        return Task.CompletedTask;
    }

    public Task StopAsync(bool graceful = true, CancellationToken ct = default)
    {
        StopCalled = true;
        IsRunning = false;
        OnExited?.Invoke(graceful ? 0 : -1);
        return Task.CompletedTask;
    }

    public void SimulateStdOut(string text) => OnStdOut?.Invoke(text);
    public void SimulateStdErr(string text) => OnStdErr?.Invoke(text);

    public ValueTask DisposeAsync()
    {
        IsRunning = false;
        return ValueTask.CompletedTask;
    }
}
```

---

## Dependencies

### NuGet Packages

**src/lib (LowlandTech.Components.Xterm.csproj):**
```xml
<ItemGroup>
  <PackageReference Include="Microsoft.AspNetCore.Components.Web" Version="10.0.2" />
  <PackageReference Include="CliWrap" Version="3.7.4" />
</ItemGroup>
```

**src/test (LowlandTech.Components.Xterm.Tests.csproj):**
```xml
<ItemGroup>
  <PackageReference Include="bunit" Version="1.35.0" />
  <PackageReference Include="FluentAssertions" Version="7.0.0" />
  <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.14.1" />
  <PackageReference Include="xunit" Version="2.9.3" />
  <PackageReference Include="xunit.runner.visualstudio" Version="3.1.4" />
  <PackageReference Include="coverlet.collector" Version="6.0.4" />
</ItemGroup>

<ItemGroup>
  <ProjectReference Include="..\lib\LowlandTech.Components.Xterm.csproj" />
</ItemGroup>
```

### npm Packages (for xterm.js)

**src/lib/package.json:**
```json
{
  "devDependencies": {
    "@xterm/xterm": "^5.5.0",
    "@xterm/addon-fit": "^0.10.0",
    "@xterm/addon-search": "^0.15.0",
    "@xterm/addon-web-links": "^0.11.0",
    "typescript": "^5.6.0",
    "esbuild": "^0.24.0"
  }
}
```

---

## Implementation Phases

### Phase 1: Core Infrastructure
1. Add CliWrap package reference
2. Create IProcessExecutor interface and implementation
3. Create InputBuffer service
4. Set up JavaScript interop for xterm.js

### Phase 2: Main Component
1. Create InteractiveTerminal.razor component
2. Wire up Xterm component with ProcessExecutor
3. Implement bidirectional stdin/stdout streaming
4. Add all public methods (Start, Stop, SendInput, etc.)

### Phase 3: Themes & Configuration
1. Create TerminalThemes static class
2. Implement TerminalOptions presets
3. Add CSS styles for terminal container

### Phase 4: BlazingStory Integration
1. Convert src/app to BlazingStory WebAssembly project
2. Create story layouts (DefaultLayout, FullScreenLayout)
3. Implement component stories:
   - InteractiveTerminal.stories.razor (core stories)
   - InteractiveTerminal.Themes.stories.razor (theme variations)
   - InteractiveTerminal.Events.stories.razor (event demonstrations)
   - InteractiveTerminal.Advanced.stories.razor (advanced scenarios)

### Phase 5: Testing
1. Set up bUnit test infrastructure
2. Create MockProcessExecutor
3. Implement all test cases
4. Add integration tests for real process execution

---

## Acceptance Criteria

1. **Component renders** and displays an interactive terminal
2. **Shell starts automatically** when AutoStart=true
3. **User input** is sent to process stdin and echoed appropriately
4. **Process output** appears in terminal in real-time
5. **Process errors** (stderr) display in terminal (optionally with different styling)
6. **Cancellation** works - process can be stopped mid-execution
7. **Multiple terminals** can run simultaneously without interference
8. **Themes** apply correctly to terminal appearance
9. **Events fire** at appropriate times with correct data
10. **All tests pass** with >80% code coverage
11. **BlazingStory** presents all component variations with interactive controls
12. **Cleanup** - disposing component stops processes and releases resources

---

## Security Considerations

1. **Command Injection**: The component executes shell commands. Document that users should sanitize any user-provided input before passing to SendLineAsync.
2. **Process Isolation**: Each terminal runs its own process; ensure proper cleanup on dispose.
3. **Resource Limits**: Consider adding optional timeout parameters for long-running processes.
4. **Credential Handling**: If supporting Credentials, ensure passwords are not logged or exposed.

---

## Future Enhancements (Out of Scope for v1.0)

- SSH/remote terminal support
- Session recording/playback
- Split terminal panes
- Command history persistence
- Tab completion support
- Custom prompt handling
- Copy/paste keyboard shortcuts
- Search within terminal buffer
- Terminal serialization/restore
