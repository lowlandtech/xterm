using System.Text;
using CliWrap;
using CliWrap.EventStream;

namespace LowlandTech.Components.Xterm.Services;

/// <summary>
/// Process executor implementation using CliWrap for shell process management.
/// </summary>
public sealed class ProcessExecutor : IProcessExecutor
{
    private readonly object _lock = new();
    private CancellationTokenSource? _cts;
    private Task? _executionTask;
    private Action<string>? _inputWriter;
    private bool _disposed;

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

    /// <inheritdoc />
    public async Task StartAsync(string shell, string? workingDirectory = null, CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (IsRunning)
        {
            throw new InvalidOperationException("A process is already running.");
        }

        lock (_lock)
        {
            _cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        }

        var inputBuffer = new InputBuffer();
        _inputWriter = inputBuffer.Write;

        var cmd = Cli.Wrap(shell)
            .WithWorkingDirectory(workingDirectory ?? Environment.CurrentDirectory)
            .WithStandardInputPipe(inputBuffer.ToPipeSource())
            .WithValidation(CommandResultValidation.None);

        IsRunning = true;

        _executionTask = Task.Run(async () =>
        {
            try
            {
                await foreach (var cmdEvent in cmd.ListenAsync(_cts.Token))
                {
                    switch (cmdEvent)
                    {
                        case StartedCommandEvent started:
                            ProcessId = started.ProcessId;
                            ProcessStarted?.Invoke(started.ProcessId);
                            break;

                        case StandardOutputCommandEvent stdOut:
                            OutputReceived?.Invoke(stdOut.Text);
                            break;

                        case StandardErrorCommandEvent stdErr:
                            ErrorReceived?.Invoke(stdErr.Text);
                            break;

                        case ExitedCommandEvent exited:
                            IsRunning = false;
                            ProcessExited?.Invoke(exited.ExitCode);
                            break;
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // Expected when stopping
            }
            finally
            {
                IsRunning = false;
                ProcessId = null;
            }
        }, _cts.Token);
    }

    /// <inheritdoc />
    public async Task SendInputAsync(string data, CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (!IsRunning)
        {
            throw new InvalidOperationException("No process is currently running.");
        }

        if (_inputWriter is null)
        {
            throw new InvalidOperationException("Input pipe is not available.");
        }

        _inputWriter(data);
        await Task.CompletedTask;
    }

    /// <inheritdoc />
    public async Task StopAsync(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        CancellationTokenSource? cts;
        Task? executionTask;

        lock (_lock)
        {
            cts = _cts;
            executionTask = _executionTask;
        }

        if (cts is not null)
        {
            await cts.CancelAsync();

            if (executionTask is not null)
            {
                try
                {
                    await executionTask.WaitAsync(TimeSpan.FromSeconds(5), cancellationToken);
                }
                catch (TimeoutException)
                {
                    // Process didn't exit gracefully, continue anyway
                }
                catch (OperationCanceledException)
                {
                    // Expected
                }
            }
        }

        IsRunning = false;
        ProcessId = null;
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        try
        {
            await StopAsync();
        }
        catch
        {
            // Ignore errors during disposal
        }

        lock (_lock)
        {
            _cts?.Dispose();
            _cts = null;
            _executionTask = null;
        }
    }
}
