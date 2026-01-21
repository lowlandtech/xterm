using FluentAssertions;
using LowlandTech.Components.Xterm.Services;

namespace LowlandTech.Components.Xterm.Tests.SPEC0710.ProcessExecution.US02.ProcessExecutor;

[Trait(Spec.SPEC, "0710")]
[Trait(Spec.US, "02")]
[Trait(Spec.SC, "05")]
public class SC05_StopAsyncDoesNotThrowWhenNotRunning : Scenario
{
    private Services.ProcessExecutor _executor = null!;

    protected override void Given()
    {
        _executor = new Services.ProcessExecutor();
    }

    [Fact(DisplayName = "Then no exception should be thrown")]
    [Trait(Spec.UAC, "10")]
    public async Task UAC10_ShouldNotThrow()
    {
        ArrangeAndAct();
        var act = async () => await _executor.StopAsync();
        await act.Should().NotThrowAsync();
    }

    public override void Dispose()
    {
        _executor?.DisposeAsync().AsTask().GetAwaiter().GetResult();
        base.Dispose();
    }
}
