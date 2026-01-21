namespace LowlandTech.Components.Xterm.Services;

/// <summary>
/// Interface for executing shell processes with streaming I/O.
/// </summary>
public interface IProcessExecutor : IAsyncDisposable
{
    /// <summary>
    /// Gets whether a process is currently running.
    /// </summary>
    bool IsRunning { get; }

    /// <summary>
    /// Gets the process ID of the running process, if any.
    /// </summary>
    int? ProcessId { get; }

    /// <summary>
    /// Event raised when output is received from the process.
    /// </summary>
    event Action<string>? OutputReceived;

    /// <summary>
    /// Event raised when error output is received from the process.
    /// </summary>
    event Action<string>? ErrorReceived;

    /// <summary>
    /// Event raised when the process has started.
    /// </summary>
    event Action<int>? ProcessStarted;

    /// <summary>
    /// Event raised when the process has exited.
    /// </summary>
    event Action<int>? ProcessExited;

    /// <summary>
    /// Starts a shell process.
    /// </summary>
    /// <param name="shell">The shell executable to run (e.g., "pwsh", "bash", "cmd").</param>
    /// <param name="workingDirectory">Optional working directory.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task that completes when the process starts.</returns>
    Task StartAsync(string shell, string? workingDirectory = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends input to the running process.
    /// </summary>
    /// <param name="data">The data to send.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task that completes when the input is sent.</returns>
    Task SendInputAsync(string data, CancellationToken cancellationToken = default);

    /// <summary>
    /// Stops the running process.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task that completes when the process is stopped.</returns>
    Task StopAsync(CancellationToken cancellationToken = default);
}
