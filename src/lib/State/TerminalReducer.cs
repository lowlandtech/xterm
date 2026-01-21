namespace LowlandTech.Components.Xterm.State;

/// <summary>
/// Pure reducer function for terminal state transitions.
/// </summary>
public static class TerminalReducer
{
    /// <summary>
    /// Reduces the current state and an action into a new state.
    /// </summary>
    /// <param name="state">The current state.</param>
    /// <param name="action">The action to apply.</param>
    /// <returns>The new state.</returns>
    public static TerminalState Reduce(TerminalState state, TerminalAction action) => action switch
    {
        TerminalAction.Start start => state with
        {
            IsRunning = true,
            HasExited = false,
            Shell = start.Shell,
            WorkingDirectory = start.WorkingDirectory,
            LastError = string.Empty
        },

        TerminalAction.Stop => state with
        {
            IsRunning = false,
            ProcessId = null
        },

        TerminalAction.SendInput => state, // Input handling is side-effect, no state change

        TerminalAction.ReceiveOutput output => state with
        {
            OutputBuffer = state.OutputBuffer + output.Data
        },

        TerminalAction.ReceiveError error => state with
        {
            ErrorBuffer = state.ErrorBuffer + error.Data
        },

        TerminalAction.ProcessStarted started => state with
        {
            ProcessId = started.ProcessId
        },

        TerminalAction.ProcessExited exited => state with
        {
            IsRunning = false,
            HasExited = true,
            ExitCode = exited.ExitCode,
            ProcessId = null
        },

        TerminalAction.SetTheme theme => state with
        {
            Theme = theme.Theme
        },

        TerminalAction.ClearBuffer => state with
        {
            OutputBuffer = string.Empty,
            ErrorBuffer = string.Empty
        },

        TerminalAction.Reset => TerminalState.Initial,

        TerminalAction.Error err => state with
        {
            LastError = err.Message
        },

        _ => state
    };
}
