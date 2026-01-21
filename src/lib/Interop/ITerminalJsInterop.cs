using LowlandTech.Components.Xterm.Options;
using LowlandTech.Components.Xterm.Themes;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace LowlandTech.Components.Xterm.Interop;

/// <summary>
/// Interface for terminal JavaScript interop.
/// </summary>
public interface ITerminalJsInterop : IAsyncDisposable
{
    /// <summary>
    /// Initializes the terminal in the specified element.
    /// </summary>
    /// <typeparam name="T">The type of the .NET object for callbacks.</typeparam>
    /// <param name="element">The element reference where the terminal will be rendered.</param>
    /// <param name="options">Terminal options.</param>
    /// <param name="dotNetRef">Reference to the .NET object for callbacks.</param>
    /// <returns>A task that completes when the terminal is initialized.</returns>
    ValueTask InitializeAsync<T>(ElementReference element, TerminalOptions options, DotNetObjectReference<T> dotNetRef) where T : class;

    /// <summary>
    /// Writes data to the terminal display.
    /// </summary>
    /// <param name="data">The data to write.</param>
    /// <returns>A task that completes when the data is written.</returns>
    ValueTask WriteAsync(string data);

    /// <summary>
    /// Writes a line to the terminal display.
    /// </summary>
    /// <param name="data">The data to write.</param>
    /// <returns>A task that completes when the line is written.</returns>
    ValueTask WriteLineAsync(string data);

    /// <summary>
    /// Clears the terminal display.
    /// </summary>
    /// <returns>A task that completes when the terminal is cleared.</returns>
    ValueTask ClearAsync();

    /// <summary>
    /// Sets the terminal theme.
    /// </summary>
    /// <param name="theme">The theme to apply.</param>
    /// <returns>A task that completes when the theme is applied.</returns>
    ValueTask SetThemeAsync(TerminalTheme theme);

    /// <summary>
    /// Focuses the terminal.
    /// </summary>
    /// <returns>A task that completes when the terminal is focused.</returns>
    ValueTask FocusAsync();

    /// <summary>
    /// Scrolls to the bottom of the terminal.
    /// </summary>
    /// <returns>A task that completes when scrolled to bottom.</returns>
    ValueTask ScrollToBottomAsync();

    /// <summary>
    /// Fits the terminal to its container.
    /// </summary>
    /// <returns>A task that completes when the terminal is resized.</returns>
    ValueTask FitAsync();

    /// <summary>
    /// Disposes the terminal.
    /// </summary>
    /// <returns>A task that completes when the terminal is disposed.</returns>
    ValueTask DisposeTerminalAsync();
}
