using FluentAssertions;
using LowlandTech.Components.Xterm.Services;

namespace LowlandTech.Components.Xterm.Tests.SPEC0710.ProcessExecution.US02.ProcessExecutor;

[Trait(Spec.SPEC, "0710")]
[Trait(Spec.US, "02")]
[Trait(Spec.SC, "06")]
public class SC06_DisposeAsyncCanBeCalledMultipleTimes : Scenario
{
    private Services.ProcessExecutor _executor = null!;

    protected override void Given()
    {
        _executor = new Services.ProcessExecutor();
    }

    [Fact(DisplayName = "Then no exception should be thrown")]
    [Trait(Spec.UAC, "11")]
    public async Task UAC11_ShouldNotThrow()
    {
        ArrangeAndAct();
        var act = async () =>
        {
            await _executor.DisposeAsync();
            await _executor.DisposeAsync();
        };
        await act.Should().NotThrowAsync();
    }

    public override void Dispose()
    {
        _executor?.DisposeAsync().AsTask().GetAwaiter().GetResult();
        base.Dispose();
    }
}
