using LowlandTech.Components.Xterm.Themes;

namespace LowlandTech.Components.Xterm.State;

/// <summary>
/// Base type for terminal actions following the discriminated union pattern.
/// </summary>
public abstract record TerminalAction
{
    private TerminalAction() { }

    /// <summary>
    /// Action to start a shell process.
    /// </summary>
    /// <param name="Shell">The shell executable to run.</param>
    /// <param name="WorkingDirectory">Optional working directory.</param>
    public sealed record Start(string Shell, string? WorkingDirectory = null) : TerminalAction;

    /// <summary>
    /// Action to stop the running shell process.
    /// </summary>
    public sealed record Stop : TerminalAction;

    /// <summary>
    /// Action to send input to the shell process.
    /// </summary>
    /// <param name="Data">The input data to send.</param>
    public sealed record SendInput(string Data) : TerminalAction;

    /// <summary>
    /// Action indicating output was received from the shell.
    /// </summary>
    /// <param name="Data">The output data received.</param>
    public sealed record ReceiveOutput(string Data) : TerminalAction;

    /// <summary>
    /// Action indicating error output was received from the shell.
    /// </summary>
    /// <param name="Data">The error data received.</param>
    public sealed record ReceiveError(string Data) : TerminalAction;

    /// <summary>
    /// Action indicating the shell process has started.
    /// </summary>
    /// <param name="ProcessId">The process ID.</param>
    public sealed record ProcessStarted(int ProcessId) : TerminalAction;

    /// <summary>
    /// Action indicating the shell process has exited.
    /// </summary>
    /// <param name="ExitCode">The exit code.</param>
    public sealed record ProcessExited(int ExitCode) : TerminalAction;

    /// <summary>
    /// Action to change the terminal theme.
    /// </summary>
    /// <param name="Theme">The new theme.</param>
    public sealed record SetTheme(TerminalTheme Theme) : TerminalAction;

    /// <summary>
    /// Action to clear the output and error buffers.
    /// </summary>
    public sealed record ClearBuffer : TerminalAction;

    /// <summary>
    /// Action to reset the terminal to its initial state.
    /// </summary>
    public sealed record Reset : TerminalAction;

    /// <summary>
    /// Action indicating an error occurred.
    /// </summary>
    /// <param name="Message">The error message.</param>
    public sealed record Error(string Message) : TerminalAction;
}
