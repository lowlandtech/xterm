using LowlandTech.Components.Xterm.Options;
using LowlandTech.Components.Xterm.Themes;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace LowlandTech.Components.Xterm.Interop;

/// <summary>
/// JavaScript interop implementation for the terminal component.
/// </summary>
public sealed class TerminalJsInterop : ITerminalJsInterop
{
    private readonly Lazy<Task<IJSObjectReference>> _moduleTask;
    private bool _disposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="TerminalJsInterop"/> class.
    /// </summary>
    /// <param name="jsRuntime">The JavaScript runtime.</param>
    public TerminalJsInterop(IJSRuntime jsRuntime)
    {
        _moduleTask = new(() => jsRuntime.InvokeAsync<IJSObjectReference>(
            "import", "./_content/LowlandTech.Components.Xterm/js/terminalInterop.js").AsTask());
    }

    /// <inheritdoc />
    public async ValueTask InitializeAsync<T>(ElementReference element, TerminalOptions options, DotNetObjectReference<T> dotNetRef) where T : class
    {
        var module = await _moduleTask.Value;
        await module.InvokeVoidAsync("initializeTerminal", element, ConvertOptions(options), dotNetRef);
    }

    /// <inheritdoc />
    public async ValueTask WriteAsync(string data)
    {
        var module = await _moduleTask.Value;
        await module.InvokeVoidAsync("write", data);
    }

    /// <inheritdoc />
    public async ValueTask WriteLineAsync(string data)
    {
        var module = await _moduleTask.Value;
        await module.InvokeVoidAsync("writeLine", data);
    }

    /// <inheritdoc />
    public async ValueTask ClearAsync()
    {
        var module = await _moduleTask.Value;
        await module.InvokeVoidAsync("clear");
    }

    /// <inheritdoc />
    public async ValueTask SetThemeAsync(TerminalTheme theme)
    {
        var module = await _moduleTask.Value;
        await module.InvokeVoidAsync("setTheme", ConvertTheme(theme));
    }

    /// <inheritdoc />
    public async ValueTask FocusAsync()
    {
        var module = await _moduleTask.Value;
        await module.InvokeVoidAsync("focus");
    }

    /// <inheritdoc />
    public async ValueTask ScrollToBottomAsync()
    {
        var module = await _moduleTask.Value;
        await module.InvokeVoidAsync("scrollToBottom");
    }

    /// <inheritdoc />
    public async ValueTask FitAsync()
    {
        var module = await _moduleTask.Value;
        await module.InvokeVoidAsync("fit");
    }

    /// <inheritdoc />
    public async ValueTask DisposeTerminalAsync()
    {
        var module = await _moduleTask.Value;
        await module.InvokeVoidAsync("dispose");
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        if (_moduleTask.IsValueCreated)
        {
            try
            {
                var module = await _moduleTask.Value;
                await module.InvokeVoidAsync("dispose");
                await module.DisposeAsync();
            }
            catch (JSDisconnectedException)
            {
                // Circuit disconnected, ignore
            }
        }
    }

    private static object ConvertOptions(TerminalOptions options)
    {
        return new
        {
            fontFamily = options.FontFamily,
            fontSize = options.FontSize,
            lineHeight = options.LineHeight,
            cursorStyle = options.CursorStyle.ToString().ToLowerInvariant(),
            cursorBlink = options.CursorBlink,
            rows = options.Rows > 0 ? options.Rows : (int?)null,
            cols = options.Cols > 0 ? options.Cols : (int?)null,
            scrollback = options.Scrollback,
            theme = ConvertTheme(options.Theme)
        };
    }

    private static object ConvertTheme(TerminalTheme theme)
    {
        return new
        {
            background = theme.Background,
            foreground = theme.Foreground,
            cursor = theme.Cursor,
            cursorAccent = theme.CursorAccent,
            selectionBackground = theme.SelectionBackground,
            selectionForeground = theme.SelectionForeground,
            black = theme.Black,
            red = theme.Red,
            green = theme.Green,
            yellow = theme.Yellow,
            blue = theme.Blue,
            magenta = theme.Magenta,
            cyan = theme.Cyan,
            white = theme.White,
            brightBlack = theme.BrightBlack,
            brightRed = theme.BrightRed,
            brightGreen = theme.BrightGreen,
            brightYellow = theme.BrightYellow,
            brightBlue = theme.BrightBlue,
            brightMagenta = theme.BrightMagenta,
            brightCyan = theme.BrightCyan,
            brightWhite = theme.BrightWhite
        };
    }
}
