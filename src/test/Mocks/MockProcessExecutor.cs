using LowlandTech.Components.Xterm.Services;

namespace LowlandTech.Components.Xterm.Tests.Mocks;

/// <summary>
/// Mock process executor for testing purposes.
/// </summary>
public sealed class MockProcessExecutor : IProcessExecutor
{
    private readonly Queue<string> _outputQueue = new();
    private readonly Queue<string> _errorQueue = new();
    private int _processIdCounter = 1000;

    /// <inheritdoc />
    public bool IsRunning { get; private set; }

    /// <inheritdoc />
    public int? ProcessId { get; private set; }

    /// <inheritdoc />
    public event Action<string>? OutputReceived;

    /// <inheritdoc />
    public event Action<string>? ErrorReceived;

    /// <inheritdoc />
    public event Action<int>? ProcessStarted;

    /// <inheritdoc />
    public event Action<int>? ProcessExited;

    /// <summary>
    /// Gets the list of inputs that were sent.
    /// </summary>
    public List<string> SentInputs { get; } = [];

    /// <summary>
    /// Gets the shell that was started.
    /// </summary>
    public string? StartedShell { get; private set; }

    /// <summary>
    /// Gets the working directory that was used.
    /// </summary>
    public string? StartedWorkingDirectory { get; private set; }

    /// <summary>
    /// Gets or sets whether to simulate a startup failure.
    /// </summary>
    public bool SimulateStartFailure { get; set; }

    /// <summary>
    /// Gets or sets the exit code to return when stopping.
    /// </summary>
    public int ExitCode { get; set; }

    /// <summary>
    /// Queues output to be sent when the process starts.
    /// </summary>
    public void QueueOutput(string output)
    {
        _outputQueue.Enqueue(output);
    }

    /// <summary>
    /// Queues error output to be sent when the process starts.
    /// </summary>
    public void QueueError(string error)
    {
        _errorQueue.Enqueue(error);
    }

    /// <summary>
    /// Simulates receiving output.
    /// </summary>
    public void SimulateOutput(string output)
    {
        OutputReceived?.Invoke(output);
    }

    /// <summary>
    /// Simulates receiving error output.
    /// </summary>
    public void SimulateError(string error)
    {
        ErrorReceived?.Invoke(error);
    }

    /// <inheritdoc />
    public Task StartAsync(string shell, string? workingDirectory = null, CancellationToken cancellationToken = default)
    {
        if (SimulateStartFailure)
        {
            throw new InvalidOperationException("Simulated start failure");
        }

        if (IsRunning)
        {
            throw new InvalidOperationException("A process is already running.");
        }

        StartedShell = shell;
        StartedWorkingDirectory = workingDirectory;
        IsRunning = true;
        ProcessId = _processIdCounter++;

        ProcessStarted?.Invoke(ProcessId.Value);

        // Drain queued output
        while (_outputQueue.Count > 0)
        {
            OutputReceived?.Invoke(_outputQueue.Dequeue());
        }

        while (_errorQueue.Count > 0)
        {
            ErrorReceived?.Invoke(_errorQueue.Dequeue());
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task SendInputAsync(string data, CancellationToken cancellationToken = default)
    {
        if (!IsRunning)
        {
            throw new InvalidOperationException("No process is currently running.");
        }

        SentInputs.Add(data);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task StopAsync(CancellationToken cancellationToken = default)
    {
        if (IsRunning)
        {
            IsRunning = false;
            var pid = ProcessId;
            ProcessId = null;
            ProcessExited?.Invoke(ExitCode);
        }

        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public ValueTask DisposeAsync()
    {
        IsRunning = false;
        ProcessId = null;
        return ValueTask.CompletedTask;
    }
}
