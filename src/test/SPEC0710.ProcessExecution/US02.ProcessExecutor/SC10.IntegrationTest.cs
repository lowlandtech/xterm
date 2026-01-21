using FluentAssertions;
using LowlandTech.Components.Xterm.Services;

namespace LowlandTech.Components.Xterm.Tests.SPEC0710.ProcessExecution.US02.ProcessExecutor;

[Trait(Spec.SPEC, "0710")]
[Trait(Spec.US, "02")]
[Trait(Spec.SC, "10")]
public class SC10_IntegrationTest : Scenario
{
    private Services.ProcessExecutor _executor = null!;
    private readonly TaskCompletionSource<int> _processStarted = new();

    protected override void Given()
    {
        _executor = new Services.ProcessExecutor();
        _executor.ProcessStarted += pid => _processStarted.TrySetResult(pid);
    }

    protected override async Task WhenAsync()
    {
        await _executor.StartAsync("cmd", cancellationToken: default);
        await _processStarted.Task.WaitAsync(TimeSpan.FromSeconds(5));
    }

    [Fact(DisplayName = "Then IsRunning should be true")]
    [Trait(Spec.UAC, "15")]
    public async Task UAC15_IsRunningShouldBeTrue()
    {
        await ArrangeAndActAsync();
        _executor.IsRunning.Should().BeTrue();
    }

    [Fact(DisplayName = "And ProcessId should be greater than 0")]
    [Trait(Spec.UAC, "16")]
    public async Task UAC16_ProcessIdShouldBeGreaterThanZero()
    {
        await ArrangeAndActAsync();
        var pid = await _processStarted.Task;
        pid.Should().BeGreaterThan(0);
    }

    public override void Dispose()
    {
        _executor?.DisposeAsync().AsTask().GetAwaiter().GetResult();
        base.Dispose();
    }
}
