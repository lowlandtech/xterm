using FluentAssertions;
using LowlandTech.Components.Xterm.Services;

namespace LowlandTech.Components.Xterm.Tests.SPEC0710.ProcessExecution.US02.ProcessExecutor;

[Trait(Spec.SPEC, "0710")]
[Trait(Spec.US, "02")]
[Trait(Spec.SC, "09")]
public class SC09_StopAsyncThrowsAfterDispose : Scenario
{
    private Services.ProcessExecutor _executor = null!;

    protected override async Task GivenAsync()
    {
        _executor = new Services.ProcessExecutor();
        await _executor.DisposeAsync();
    }

    [Fact(DisplayName = "Then an ObjectDisposedException should be thrown")]
    [Trait(Spec.UAC, "14")]
    public async Task UAC14_ShouldThrowObjectDisposedException()
    {
        await ArrangeAndActAsync();
        var act = async () => await _executor.StopAsync();
        await act.Should().ThrowAsync<ObjectDisposedException>();
    }
}
