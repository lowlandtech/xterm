namespace LowlandTech.Components.Xterm.Themes;

/// <summary>
/// Represents a terminal color theme.
/// </summary>
public sealed record TerminalTheme
{
    /// <summary>
    /// Gets the theme name.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Gets the background color.
    /// </summary>
    public required string Background { get; init; }

    /// <summary>
    /// Gets the foreground (text) color.
    /// </summary>
    public required string Foreground { get; init; }

    /// <summary>
    /// Gets the cursor color.
    /// </summary>
    public required string Cursor { get; init; }

    /// <summary>
    /// Gets the cursor accent color.
    /// </summary>
    public string? CursorAccent { get; init; }

    /// <summary>
    /// Gets the selection background color.
    /// </summary>
    public string? SelectionBackground { get; init; }

    /// <summary>
    /// Gets the selection foreground color.
    /// </summary>
    public string? SelectionForeground { get; init; }

    /// <summary>
    /// Gets the ANSI black color.
    /// </summary>
    public string? Black { get; init; }

    /// <summary>
    /// Gets the ANSI red color.
    /// </summary>
    public string? Red { get; init; }

    /// <summary>
    /// Gets the ANSI green color.
    /// </summary>
    public string? Green { get; init; }

    /// <summary>
    /// Gets the ANSI yellow color.
    /// </summary>
    public string? Yellow { get; init; }

    /// <summary>
    /// Gets the ANSI blue color.
    /// </summary>
    public string? Blue { get; init; }

    /// <summary>
    /// Gets the ANSI magenta color.
    /// </summary>
    public string? Magenta { get; init; }

    /// <summary>
    /// Gets the ANSI cyan color.
    /// </summary>
    public string? Cyan { get; init; }

    /// <summary>
    /// Gets the ANSI white color.
    /// </summary>
    public string? White { get; init; }

    /// <summary>
    /// Gets the ANSI bright black color.
    /// </summary>
    public string? BrightBlack { get; init; }

    /// <summary>
    /// Gets the ANSI bright red color.
    /// </summary>
    public string? BrightRed { get; init; }

    /// <summary>
    /// Gets the ANSI bright green color.
    /// </summary>
    public string? BrightGreen { get; init; }

    /// <summary>
    /// Gets the ANSI bright yellow color.
    /// </summary>
    public string? BrightYellow { get; init; }

    /// <summary>
    /// Gets the ANSI bright blue color.
    /// </summary>
    public string? BrightBlue { get; init; }

    /// <summary>
    /// Gets the ANSI bright magenta color.
    /// </summary>
    public string? BrightMagenta { get; init; }

    /// <summary>
    /// Gets the ANSI bright cyan color.
    /// </summary>
    public string? BrightCyan { get; init; }

    /// <summary>
    /// Gets the ANSI bright white color.
    /// </summary>
    public string? BrightWhite { get; init; }
}
