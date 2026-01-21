using FluentAssertions;
using LowlandTech.Components.Xterm.Services;

namespace LowlandTech.Components.Xterm.Tests.SPEC0710.ProcessExecution.US02.ProcessExecutor;

[Trait(Spec.SPEC, "0710")]
[Trait(Spec.US, "02")]
[Trait(Spec.SC, "03")]
public class SC03_StartAsyncThrowsWhenAlreadyRunning : Scenario
{
    private Services.ProcessExecutor _executor = null!;

    protected override async Task GivenAsync()
    {
        _executor = new Services.ProcessExecutor();
        await _executor.StartAsync("cmd", cancellationToken: new CancellationTokenSource(100).Token);
        _executor.IsRunning.Should().BeTrue();
    }

    protected override async Task WhenAsync()
    {
        var act = async () => await _executor.StartAsync("cmd");
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*already running*");
    }

    [Fact(DisplayName = "Then an InvalidOperationException should be thrown")]
    [Trait(Spec.UAC, "06")]
    public async Task UAC06_ShouldThrowInvalidOperationException()
    {
        await ArrangeAndActAsync();
    }

    [Fact(DisplayName = "With message containing 'already running'")]
    [Trait(Spec.UAC, "07")]
    public async Task UAC07_ErrorMessageShouldContainAlreadyRunning()
    {
        await ArrangeAndActAsync();
    }

    public override void Dispose()
    {
        _executor?.DisposeAsync().AsTask().GetAwaiter().GetResult();
        base.Dispose();
    }
}
