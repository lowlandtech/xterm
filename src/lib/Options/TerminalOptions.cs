using LowlandTech.Components.Xterm.Themes;

namespace LowlandTech.Components.Xterm.Options;

/// <summary>
/// Configuration options for the interactive terminal component.
/// </summary>
public sealed record TerminalOptions
{
    /// <summary>
    /// Gets or sets the shell executable to use. Defaults to platform-appropriate shell.
    /// </summary>
    public string Shell { get; init; } = GetDefaultShell();

    /// <summary>
    /// Gets or sets the working directory. Defaults to current directory.
    /// </summary>
    public string? WorkingDirectory { get; init; }

    /// <summary>
    /// Gets or sets whether to automatically start the shell when the component is rendered.
    /// </summary>
    public bool AutoStart { get; init; } = true;

    /// <summary>
    /// Gets or sets the terminal theme.
    /// </summary>
    public TerminalTheme Theme { get; init; } = TerminalThemes.Dark;

    /// <summary>
    /// Gets or sets the font family.
    /// </summary>
    public string FontFamily { get; init; } = "Consolas, 'Courier New', monospace";

    /// <summary>
    /// Gets or sets the font size in pixels.
    /// </summary>
    public int FontSize { get; init; } = 14;

    /// <summary>
    /// Gets or sets the line height multiplier.
    /// </summary>
    public double LineHeight { get; init; } = 1.2;

    /// <summary>
    /// Gets or sets the cursor style.
    /// </summary>
    public CursorStyle CursorStyle { get; init; } = CursorStyle.Block;

    /// <summary>
    /// Gets or sets whether the cursor should blink.
    /// </summary>
    public bool CursorBlink { get; init; } = true;

    /// <summary>
    /// Gets or sets the number of rows. 0 means auto-fit.
    /// </summary>
    public int Rows { get; init; }

    /// <summary>
    /// Gets or sets the number of columns. 0 means auto-fit.
    /// </summary>
    public int Cols { get; init; }

    /// <summary>
    /// Gets or sets the scrollback buffer size.
    /// </summary>
    public int Scrollback { get; init; } = 1000;

    /// <summary>
    /// Gets the default shell for the current platform.
    /// </summary>
    private static string GetDefaultShell()
    {
        if (OperatingSystem.IsWindows())
        {
            return "pwsh";
        }

        return Environment.GetEnvironmentVariable("SHELL") ?? "/bin/bash";
    }
}
