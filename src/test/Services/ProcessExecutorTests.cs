using FluentAssertions;
using LowlandTech.Components.Xterm.Services;

namespace LowlandTech.Components.Xterm.Tests.Services;

public class ProcessExecutorTests
{
    [Fact]
    public async Task IsRunning_IsFalseInitially()
    {
        // Arrange & Act
        await using var executor = new ProcessExecutor();

        // Assert
        executor.IsRunning.Should().BeFalse();
    }

    [Fact]
    public async Task ProcessId_IsNullInitially()
    {
        // Arrange & Act
        await using var executor = new ProcessExecutor();

        // Assert
        executor.ProcessId.Should().BeNull();
    }

    [Fact]
    public async Task StartAsync_ThrowsWhenAlreadyRunning()
    {
        // Arrange
        await using var executor = new ProcessExecutor();
        await executor.StartAsync("cmd", cancellationToken: new CancellationTokenSource(100).Token);

        // Act & Assert
        var act = async () => await executor.StartAsync("cmd");
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*already running*");
    }

    [Fact]
    public async Task SendInputAsync_ThrowsWhenNotRunning()
    {
        // Arrange
        await using var executor = new ProcessExecutor();

        // Act & Assert
        var act = async () => await executor.SendInputAsync("test");
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*currently running*");
    }

    [Fact]
    public async Task StopAsync_DoesNotThrowWhenNotRunning()
    {
        // Arrange
        await using var executor = new ProcessExecutor();

        // Act & Assert
        var act = async () => await executor.StopAsync();
        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task DisposeAsync_CanBeCalledMultipleTimes()
    {
        // Arrange
        var executor = new ProcessExecutor();

        // Act & Assert
        var act = async () =>
        {
            await executor.DisposeAsync();
            await executor.DisposeAsync();
        };
        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task StartAsync_ThrowsAfterDispose()
    {
        // Arrange
        var executor = new ProcessExecutor();
        await executor.DisposeAsync();

        // Act & Assert
        var act = async () => await executor.StartAsync("cmd");
        await act.Should().ThrowAsync<ObjectDisposedException>();
    }

    [Fact]
    public async Task SendInputAsync_ThrowsAfterDispose()
    {
        // Arrange
        var executor = new ProcessExecutor();
        await executor.DisposeAsync();

        // Act & Assert
        var act = async () => await executor.SendInputAsync("test");
        await act.Should().ThrowAsync<ObjectDisposedException>();
    }

    [Fact]
    public async Task StopAsync_ThrowsAfterDispose()
    {
        // Arrange
        var executor = new ProcessExecutor();
        await executor.DisposeAsync();

        // Act & Assert
        var act = async () => await executor.StopAsync();
        await act.Should().ThrowAsync<ObjectDisposedException>();
    }

    // Integration test - requires actual shell
    [Fact(Skip = "Integration test - requires shell")]
    public async Task StartAsync_StartsProcess_AndReceivesOutput()
    {
        // Arrange
        await using var executor = new ProcessExecutor();
        var outputReceived = new TaskCompletionSource<string>();
        var processStarted = new TaskCompletionSource<int>();

        executor.OutputReceived += output => outputReceived.TrySetResult(output);
        executor.ProcessStarted += pid => processStarted.TrySetResult(pid);

        // Act
        await executor.StartAsync("cmd", cancellationToken: default);

        // Wait for process to start
        var pid = await processStarted.Task.WaitAsync(TimeSpan.FromSeconds(5));

        // Assert
        executor.IsRunning.Should().BeTrue();
        pid.Should().BeGreaterThan(0);
    }
}
