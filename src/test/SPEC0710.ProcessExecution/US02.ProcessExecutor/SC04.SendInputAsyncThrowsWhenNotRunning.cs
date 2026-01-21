using FluentAssertions;
using LowlandTech.Components.Xterm.Services;

namespace LowlandTech.Components.Xterm.Tests.SPEC0710.ProcessExecution.US02.ProcessExecutor;

[Trait(Spec.SPEC, "0710")]
[Trait(Spec.US, "02")]
[Trait(Spec.SC, "04")]
public class SC04_SendInputAsyncThrowsWhenNotRunning : Scenario
{
    private Services.ProcessExecutor _executor = null!;

    protected override void Given()
    {
        _executor = new Services.ProcessExecutor();
    }

    [Fact(DisplayName = "Then an InvalidOperationException should be thrown")]
    [Trait(Spec.UAC, "08")]
    public async Task UAC08_ShouldThrowInvalidOperationException()
    {
        ArrangeAndAct();
        var act = async () => await _executor.SendInputAsync("test");
        await act.Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact(DisplayName = "With message containing 'currently running'")]
    [Trait(Spec.UAC, "09")]
    public async Task UAC09_ErrorMessageShouldContainCurrentlyRunning()
    {
        ArrangeAndAct();
        var act = async () => await _executor.SendInputAsync("test");
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*currently running*");
    }

    public override void Dispose()
    {
        _executor?.DisposeAsync().AsTask().GetAwaiter().GetResult();
        base.Dispose();
    }
}
