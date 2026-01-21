using FluentAssertions;
using LowlandTech.Components.Xterm.Services;

namespace LowlandTech.Components.Xterm.Tests.SPEC0710.ProcessExecution.US02.ProcessExecutor;

[Trait(Spec.SPEC, "0710")]
[Trait(Spec.US, "02")]
[Trait(Spec.SC, "01")]
public class SC01_InitialState : Scenario
{
    private Services.ProcessExecutor _executor = null!;

    protected override void Given()
    {
        _executor = new Services.ProcessExecutor();
    }

    [Fact(DisplayName = "Then IsRunning should be false")]
    [Trait(Spec.UAC, "01")]
    public void UAC01_IsRunningShouldBeFalse()
    {
        ArrangeAndAct();
        _executor.IsRunning.Should().BeFalse();
    }

    [Fact(DisplayName = "And ProcessId should be null")]
    [Trait(Spec.UAC, "02")]
    public void UAC02_ProcessIdShouldBeNull()
    {
        ArrangeAndAct();
        _executor.ProcessId.Should().BeNull();
    }

    public override void Dispose()
    {
        _executor?.DisposeAsync().AsTask().GetAwaiter().GetResult();
        base.Dispose();
    }
}
