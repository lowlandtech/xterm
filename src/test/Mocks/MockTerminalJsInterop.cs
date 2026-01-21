using LowlandTech.Components.Xterm.Interop;
using LowlandTech.Components.Xterm.Options;
using LowlandTech.Components.Xterm.Themes;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace LowlandTech.Components.Xterm.Tests.Mocks;

/// <summary>
/// Mock terminal JavaScript interop for testing purposes.
/// </summary>
public sealed class MockTerminalJsInterop : ITerminalJsInterop
{
    /// <summary>
    /// Gets whether the terminal has been initialized.
    /// </summary>
    public bool IsInitialized { get; private set; }

    /// <summary>
    /// Gets the list of data that was written to the terminal.
    /// </summary>
    public List<string> WrittenData { get; } = [];

    /// <summary>
    /// Gets the list of lines that were written to the terminal.
    /// </summary>
    public List<string> WrittenLines { get; } = [];

    /// <summary>
    /// Gets whether clear was called.
    /// </summary>
    public bool WasCleared { get; private set; }

    /// <summary>
    /// Gets whether focus was called.
    /// </summary>
    public bool WasFocused { get; private set; }

    /// <summary>
    /// Gets whether fit was called.
    /// </summary>
    public bool WasFitted { get; private set; }

    /// <summary>
    /// Gets whether the terminal was disposed.
    /// </summary>
    public bool WasDisposed { get; private set; }

    /// <summary>
    /// Gets the current theme.
    /// </summary>
    public TerminalTheme? CurrentTheme { get; private set; }

    /// <summary>
    /// Gets the options used during initialization.
    /// </summary>
    public TerminalOptions? InitOptions { get; private set; }

    /// <summary>
    /// Gets or sets whether a .NET reference was provided.
    /// </summary>
    public bool HasDotNetRef { get; private set; }

    /// <inheritdoc />
    public ValueTask InitializeAsync<T>(ElementReference element, TerminalOptions options, DotNetObjectReference<T> dotNetRef) where T : class
    {
        IsInitialized = true;
        InitOptions = options;
        HasDotNetRef = dotNetRef is not null;
        CurrentTheme = options.Theme;
        return ValueTask.CompletedTask;
    }

    /// <inheritdoc />
    public ValueTask WriteAsync(string data)
    {
        WrittenData.Add(data);
        return ValueTask.CompletedTask;
    }

    /// <inheritdoc />
    public ValueTask WriteLineAsync(string data)
    {
        WrittenLines.Add(data);
        return ValueTask.CompletedTask;
    }

    /// <inheritdoc />
    public ValueTask ClearAsync()
    {
        WasCleared = true;
        WrittenData.Clear();
        WrittenLines.Clear();
        return ValueTask.CompletedTask;
    }

    /// <inheritdoc />
    public ValueTask SetThemeAsync(TerminalTheme theme)
    {
        CurrentTheme = theme;
        return ValueTask.CompletedTask;
    }

    /// <inheritdoc />
    public ValueTask FocusAsync()
    {
        WasFocused = true;
        return ValueTask.CompletedTask;
    }

    /// <inheritdoc />
    public ValueTask ScrollToBottomAsync()
    {
        return ValueTask.CompletedTask;
    }

    /// <inheritdoc />
    public ValueTask FitAsync()
    {
        WasFitted = true;
        return ValueTask.CompletedTask;
    }

    /// <inheritdoc />
    public ValueTask DisposeTerminalAsync()
    {
        WasDisposed = true;
        return ValueTask.CompletedTask;
    }

    /// <inheritdoc />
    public ValueTask DisposeAsync()
    {
        WasDisposed = true;
        return ValueTask.CompletedTask;
    }

    /// <summary>
    /// Resets all tracked state.
    /// </summary>
    public void Reset()
    {
        IsInitialized = false;
        WrittenData.Clear();
        WrittenLines.Clear();
        WasCleared = false;
        WasFocused = false;
        WasFitted = false;
        WasDisposed = false;
        CurrentTheme = null;
        InitOptions = null;
        HasDotNetRef = false;
    }
}
