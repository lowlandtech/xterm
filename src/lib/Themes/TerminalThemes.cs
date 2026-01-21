namespace LowlandTech.Components.Xterm.Themes;

/// <summary>
/// Provides pre-defined terminal themes.
/// </summary>
public static class TerminalThemes
{
    /// <summary>
    /// Dark theme (default).
    /// </summary>
    public static TerminalTheme Dark { get; } = new()
    {
        Name = "Dark",
        Background = "#1e1e1e",
        Foreground = "#d4d4d4",
        Cursor = "#ffffff",
        CursorAccent = "#000000",
        SelectionBackground = "#264f78",
        Black = "#000000",
        Red = "#cd3131",
        Green = "#0dbc79",
        Yellow = "#e5e510",
        Blue = "#2472c8",
        Magenta = "#bc3fbc",
        Cyan = "#11a8cd",
        White = "#e5e5e5",
        BrightBlack = "#666666",
        BrightRed = "#f14c4c",
        BrightGreen = "#23d18b",
        BrightYellow = "#f5f543",
        BrightBlue = "#3b8eea",
        BrightMagenta = "#d670d6",
        BrightCyan = "#29b8db",
        BrightWhite = "#ffffff"
    };

    /// <summary>
    /// Light theme.
    /// </summary>
    public static TerminalTheme Light { get; } = new()
    {
        Name = "Light",
        Background = "#ffffff",
        Foreground = "#383a42",
        Cursor = "#526eff",
        CursorAccent = "#ffffff",
        SelectionBackground = "#add6ff",
        Black = "#000000",
        Red = "#e45649",
        Green = "#50a14f",
        Yellow = "#c18401",
        Blue = "#4078f2",
        Magenta = "#a626a4",
        Cyan = "#0184bc",
        White = "#a0a1a7",
        BrightBlack = "#5c6370",
        BrightRed = "#e06c75",
        BrightGreen = "#98c379",
        BrightYellow = "#d19a66",
        BrightBlue = "#61afef",
        BrightMagenta = "#c678dd",
        BrightCyan = "#56b6c2",
        BrightWhite = "#ffffff"
    };

    /// <summary>
    /// Monokai theme.
    /// </summary>
    public static TerminalTheme Monokai { get; } = new()
    {
        Name = "Monokai",
        Background = "#272822",
        Foreground = "#f8f8f2",
        Cursor = "#f8f8f0",
        CursorAccent = "#272822",
        SelectionBackground = "#49483e",
        Black = "#272822",
        Red = "#f92672",
        Green = "#a6e22e",
        Yellow = "#f4bf75",
        Blue = "#66d9ef",
        Magenta = "#ae81ff",
        Cyan = "#a1efe4",
        White = "#f8f8f2",
        BrightBlack = "#75715e",
        BrightRed = "#f92672",
        BrightGreen = "#a6e22e",
        BrightYellow = "#f4bf75",
        BrightBlue = "#66d9ef",
        BrightMagenta = "#ae81ff",
        BrightCyan = "#a1efe4",
        BrightWhite = "#f9f8f5"
    };

    /// <summary>
    /// Dracula theme.
    /// </summary>
    public static TerminalTheme Dracula { get; } = new()
    {
        Name = "Dracula",
        Background = "#282a36",
        Foreground = "#f8f8f2",
        Cursor = "#f8f8f2",
        CursorAccent = "#282a36",
        SelectionBackground = "#44475a",
        Black = "#21222c",
        Red = "#ff5555",
        Green = "#50fa7b",
        Yellow = "#f1fa8c",
        Blue = "#bd93f9",
        Magenta = "#ff79c6",
        Cyan = "#8be9fd",
        White = "#f8f8f2",
        BrightBlack = "#6272a4",
        BrightRed = "#ff6e6e",
        BrightGreen = "#69ff94",
        BrightYellow = "#ffffa5",
        BrightBlue = "#d6acff",
        BrightMagenta = "#ff92df",
        BrightCyan = "#a4ffff",
        BrightWhite = "#ffffff"
    };

    /// <summary>
    /// Gets all available themes.
    /// </summary>
    public static IReadOnlyList<TerminalTheme> All { get; } = [Dark, Light, Monokai, Dracula];

    /// <summary>
    /// Gets a theme by name.
    /// </summary>
    /// <param name="name">The theme name (case-insensitive).</param>
    /// <returns>The theme if found; otherwise, the Dark theme.</returns>
    public static TerminalTheme GetByName(string name) =>
        All.FirstOrDefault(t => t.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) ?? Dark;
}
