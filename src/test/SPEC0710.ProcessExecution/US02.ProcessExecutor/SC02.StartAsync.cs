using FluentAssertions;
using LowlandTech.Components.Xterm.Services;

namespace LowlandTech.Components.Xterm.Tests.SPEC0710.ProcessExecution.US02.ProcessExecutor;

[Trait(Spec.SPEC, "0710")]
[Trait(Spec.US, "02")]
[Trait(Spec.SC, "02")]
public class SC02_StartAsync : Scenario
{
    private Services.ProcessExecutor _executor = null!;
    private int? _capturedProcessId;

    protected override void Given()
    {
        _executor = new Services.ProcessExecutor();
        _executor.IsRunning.Should().BeFalse();
        _executor.ProcessStarted += pid => _capturedProcessId = pid;
    }

    protected override async Task WhenAsync()
    {
        var cts = new CancellationTokenSource(5000);
        await _executor.StartAsync("cmd", cancellationToken: cts.Token);
        
        await Task.Run(async () =>
        {
            var spinWait = new SpinWait();
            while (_capturedProcessId == null && !cts.Token.IsCancellationRequested)
            {
                spinWait.SpinOnce();
                if (spinWait.Count % 1000 == 0)
                {
                    await Task.Delay(10, cts.Token);
                }
            }
        }, cts.Token);
    }

    [Fact(DisplayName = "Then the process should start")]
    [Trait(Spec.UAC, "03")]
    public async Task UAC03_ProcessShouldStart()
    {
        await ArrangeAndActAsync();
    }

    [Fact(DisplayName = "And IsRunning should become true")]
    [Trait(Spec.UAC, "04")]
    public async Task UAC04_IsRunningShouldBeTrue()
    {
        await ArrangeAndActAsync();
        _executor.IsRunning.Should().BeTrue();
    }

    [Fact(DisplayName = "And ProcessId should not be null")]
    [Trait(Spec.UAC, "05")]
    public async Task UAC05_ProcessIdShouldNotBeNull()
    {
        await ArrangeAndActAsync();
        _capturedProcessId.Should().NotBeNull();
        _executor.ProcessId.Should().NotBeNull();
    }

    public override void Dispose()
    {
        _executor?.DisposeAsync().AsTask().GetAwaiter().GetResult();
        base.Dispose();
    }
}
