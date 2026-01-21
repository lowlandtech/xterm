using LowlandTech.Components.Xterm.Interop;
using LowlandTech.Components.Xterm.Options;
using LowlandTech.Components.Xterm.Services;
using LowlandTech.Components.Xterm.State;
using LowlandTech.Components.Xterm.Themes;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace LowlandTech.Components.Xterm.Components;

/// <summary>
/// Interactive terminal component that combines xterm.js rendering with CliWrap process execution.
/// </summary>
public partial class InteractiveTerminal : ComponentBase, IAsyncDisposable
{
    private ElementReference _terminalElement;
    private ITerminalJsInterop? _jsInterop;
    private IProcessExecutor? _processExecutor;
    private DotNetObjectReference<InteractiveTerminal>? _dotNetRef;
    private IDisposable? _storeSubscription;
    private bool _initialized;
    private bool _disposed;

    /// <summary>
    /// Gets or sets the JavaScript runtime.
    /// </summary>
    [Inject]
    public IJSRuntime JSRuntime { get; set; } = default!;

    /// <summary>
    /// Gets or sets the shell executable to use.
    /// </summary>
    [Parameter]
    public string Shell { get; set; } = TerminalOptions.DefaultShell;

    /// <summary>
    /// Gets or sets the working directory.
    /// </summary>
    [Parameter]
    public string? WorkingDirectory { get; set; }

    /// <summary>
    /// Gets or sets whether to automatically start the shell.
    /// </summary>
    [Parameter]
    public bool AutoStart { get; set; } = true;

    /// <summary>
    /// Gets or sets the terminal theme.
    /// </summary>
    [Parameter]
    public TerminalTheme Theme { get; set; } = TerminalThemes.Dark;

    /// <summary>
    /// Gets or sets the font family.
    /// </summary>
    [Parameter]
    public string FontFamily { get; set; } = "Consolas, 'Courier New', monospace";

    /// <summary>
    /// Gets or sets the font size in pixels.
    /// </summary>
    [Parameter]
    public int FontSize { get; set; } = 14;

    /// <summary>
    /// Gets or sets the cursor style.
    /// </summary>
    [Parameter]
    public CursorStyle CursorStyle { get; set; } = CursorStyle.Block;

    /// <summary>
    /// Gets or sets whether the cursor should blink.
    /// </summary>
    [Parameter]
    public bool CursorBlink { get; set; } = true;

    /// <summary>
    /// Gets or sets the number of rows. 0 means auto-fit.
    /// </summary>
    [Parameter]
    public int Rows { get; set; }

    /// <summary>
    /// Gets or sets the number of columns. 0 means auto-fit.
    /// </summary>
    [Parameter]
    public int Cols { get; set; }

    /// <summary>
    /// Gets or sets the height of the terminal. Defaults to 100%.
    /// </summary>
    [Parameter]
    public string Height { get; set; } = "100%";

    /// <summary>
    /// Gets or sets the width of the terminal. Defaults to 100%.
    /// </summary>
    [Parameter]
    public string Width { get; set; } = "100%";

    /// <summary>
    /// Gets or sets additional CSS class names.
    /// </summary>
    [Parameter]
    public string? Class { get; set; }

    /// <summary>
    /// Event callback when terminal input is received.
    /// </summary>
    [Parameter]
    public EventCallback<string> OnInput { get; set; }

    /// <summary>
    /// Event callback when output is received from the process.
    /// </summary>
    [Parameter]
    public EventCallback<string> OnOutput { get; set; }

    /// <summary>
    /// Event callback when error output is received from the process.
    /// </summary>
    [Parameter]
    public EventCallback<string> OnError { get; set; }

    /// <summary>
    /// Event callback when the process starts.
    /// </summary>
    [Parameter]
    public EventCallback<int> OnProcessStarted { get; set; }

    /// <summary>
    /// Event callback when the process exits.
    /// </summary>
    [Parameter]
    public EventCallback<int> OnProcessExited { get; set; }

    /// <summary>
    /// Gets the terminal state store.
    /// </summary>
    public TerminalStore Store { get; } = new();

    /// <summary>
    /// Gets whether a process is currently running.
    /// </summary>
    public bool IsRunning => Store.State.IsRunning;

    /// <summary>
    /// Gets the computed style string.
    /// </summary>
    private string StyleString => $"height: {Height}; width: {Width};";

    /// <summary>
    /// Gets the default shell for the current platform.
    /// </summary>
    private static class TerminalOptions
    {
        public static string DefaultShell =>
            OperatingSystem.IsWindows() ? "pwsh" : Environment.GetEnvironmentVariable("SHELL") ?? "/bin/bash";
    }

    /// <inheritdoc />
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender && !_initialized)
        {
            _initialized = true;
            await InitializeAsync();
        }
    }

    private async Task InitializeAsync()
    {
        _dotNetRef = DotNetObjectReference.Create(this);
        _jsInterop = new TerminalJsInterop(JSRuntime);

        var options = new Options.TerminalOptions
        {
            Shell = Shell,
            WorkingDirectory = WorkingDirectory,
            AutoStart = AutoStart,
            Theme = Theme,
            FontFamily = FontFamily,
            FontSize = FontSize,
            CursorStyle = CursorStyle,
            CursorBlink = CursorBlink,
            Rows = Rows,
            Cols = Cols
        };

        await _jsInterop.InitializeAsync(_terminalElement, options, _dotNetRef);

        // Subscribe to store changes for reactive updates
        _storeSubscription = Store.Subscribe(OnStateChanged);

        if (AutoStart)
        {
            await StartAsync();
        }
    }

    /// <summary>
    /// Starts the shell process.
    /// </summary>
    public async Task StartAsync()
    {
        if (_processExecutor is not null)
        {
            return;
        }

        _processExecutor = new ProcessExecutor();

        _processExecutor.OutputReceived += OnOutputReceived;
        _processExecutor.ErrorReceived += OnErrorReceived;
        _processExecutor.ProcessStarted += OnProcessStartedHandler;
        _processExecutor.ProcessExited += OnProcessExitedHandler;

        Store.Dispatch(new TerminalAction.Start(Shell, WorkingDirectory));

        try
        {
            await _processExecutor.StartAsync(Shell, WorkingDirectory);
        }
        catch (Exception ex)
        {
            Store.Dispatch(new TerminalAction.Error(ex.Message));
            if (_jsInterop is not null)
            {
                await _jsInterop.WriteLineAsync($"\x1b[31mError: {ex.Message}\x1b[0m");
            }
        }
    }

    /// <summary>
    /// Stops the shell process.
    /// </summary>
    public async Task StopAsync()
    {
        if (_processExecutor is null)
        {
            return;
        }

        Store.Dispatch(new TerminalAction.Stop());
        await _processExecutor.StopAsync();

        await CleanupProcessExecutor();
    }

    /// <summary>
    /// Writes data to the terminal display.
    /// </summary>
    /// <param name="data">The data to write.</param>
    public async Task WriteAsync(string data)
    {
        if (_jsInterop is not null)
        {
            await _jsInterop.WriteAsync(data);
        }
    }

    /// <summary>
    /// Writes a line to the terminal display.
    /// </summary>
    /// <param name="data">The data to write.</param>
    public async Task WriteLineAsync(string data)
    {
        if (_jsInterop is not null)
        {
            await _jsInterop.WriteLineAsync(data);
        }
    }

    /// <summary>
    /// Clears the terminal display.
    /// </summary>
    public async Task ClearAsync()
    {
        Store.Dispatch(new TerminalAction.ClearBuffer());
        if (_jsInterop is not null)
        {
            await _jsInterop.ClearAsync();
        }
    }

    /// <summary>
    /// Sets the terminal theme.
    /// </summary>
    /// <param name="theme">The theme to apply.</param>
    public async Task SetThemeAsync(TerminalTheme theme)
    {
        Store.Dispatch(new TerminalAction.SetTheme(theme));
        if (_jsInterop is not null)
        {
            await _jsInterop.SetThemeAsync(theme);
        }
    }

    /// <summary>
    /// Focuses the terminal.
    /// </summary>
    public async Task FocusAsync()
    {
        if (_jsInterop is not null)
        {
            await _jsInterop.FocusAsync();
        }
    }

    /// <summary>
    /// Fits the terminal to its container.
    /// </summary>
    public async Task FitAsync()
    {
        if (_jsInterop is not null)
        {
            await _jsInterop.FitAsync();
        }
    }

    /// <summary>
    /// Called from JavaScript when terminal input is received.
    /// </summary>
    [JSInvokable]
    public async Task OnTerminalInput(string data)
    {
        Store.Dispatch(new TerminalAction.SendInput(data));

        await OnInput.InvokeAsync(data);

        if (_processExecutor?.IsRunning == true)
        {
            await _processExecutor.SendInputAsync(data);
        }
    }

    private void OnOutputReceived(string data)
    {
        Store.Dispatch(new TerminalAction.ReceiveOutput(data));
        InvokeAsync(async () =>
        {
            await OnOutput.InvokeAsync(data);
            if (_jsInterop is not null)
            {
                await _jsInterop.WriteAsync(data);
            }
        });
    }

    private void OnErrorReceived(string data)
    {
        Store.Dispatch(new TerminalAction.ReceiveError(data));
        InvokeAsync(async () =>
        {
            await OnError.InvokeAsync(data);
            if (_jsInterop is not null)
            {
                // Write error in red
                await _jsInterop.WriteAsync($"\x1b[31m{data}\x1b[0m");
            }
        });
    }

    private void OnProcessStartedHandler(int processId)
    {
        Store.Dispatch(new TerminalAction.ProcessStarted(processId));
        InvokeAsync(async () => await OnProcessStarted.InvokeAsync(processId));
    }

    private void OnProcessExitedHandler(int exitCode)
    {
        Store.Dispatch(new TerminalAction.ProcessExited(exitCode));
        InvokeAsync(async () =>
        {
            await OnProcessExited.InvokeAsync(exitCode);
            await CleanupProcessExecutor();
        });
    }

    private void OnStateChanged(TerminalState state)
    {
        // Reactive state updates can be handled here if needed
        InvokeAsync(StateHasChanged);
    }

    private async Task CleanupProcessExecutor()
    {
        if (_processExecutor is not null)
        {
            _processExecutor.OutputReceived -= OnOutputReceived;
            _processExecutor.ErrorReceived -= OnErrorReceived;
            _processExecutor.ProcessStarted -= OnProcessStartedHandler;
            _processExecutor.ProcessExited -= OnProcessExitedHandler;
            await _processExecutor.DisposeAsync();
            _processExecutor = null;
        }
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        _storeSubscription?.Dispose();

        await CleanupProcessExecutor();

        if (_jsInterop is not null)
        {
            await _jsInterop.DisposeAsync();
        }

        _dotNetRef?.Dispose();
        Store.Dispose();
    }
}
