using LowlandTech.Components.Xterm.Themes;

namespace LowlandTech.Components.Xterm.State;

/// <summary>
/// Represents the immutable state of a terminal instance.
/// </summary>
public sealed record TerminalState
{
    /// <summary>
    /// Gets whether a shell process is currently running.
    /// </summary>
    public bool IsRunning { get; init; }

    /// <summary>
    /// Gets the process ID of the running shell, if any.
    /// </summary>
    public int? ProcessId { get; init; }

    /// <summary>
    /// Gets the accumulated standard output buffer.
    /// </summary>
    public string OutputBuffer { get; init; } = string.Empty;

    /// <summary>
    /// Gets the accumulated standard error buffer.
    /// </summary>
    public string ErrorBuffer { get; init; } = string.Empty;

    /// <summary>
    /// Gets the exit code of the last completed process.
    /// </summary>
    public int ExitCode { get; init; }

    /// <summary>
    /// Gets whether the process has exited.
    /// </summary>
    public bool HasExited { get; init; }

    /// <summary>
    /// Gets the current terminal theme.
    /// </summary>
    public TerminalTheme Theme { get; init; } = TerminalThemes.Dark;

    /// <summary>
    /// Gets the last error message, if any.
    /// </summary>
    public string LastError { get; init; } = string.Empty;

    /// <summary>
    /// Gets the shell command being executed.
    /// </summary>
    public string? Shell { get; init; }

    /// <summary>
    /// Gets the working directory.
    /// </summary>
    public string? WorkingDirectory { get; init; }

    /// <summary>
    /// Gets the initial state.
    /// </summary>
    public static TerminalState Initial => new();
}
