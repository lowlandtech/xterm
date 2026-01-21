using FluentAssertions;
using LowlandTech.Components.Xterm.Services;

namespace LowlandTech.Components.Xterm.Tests.SPEC0710.ProcessExecution.US01.InputBuffer;

[Trait(Spec.SPEC, "0710")]
[Trait(Spec.US, "01")]
[Trait(Spec.SC, "02")]
public class SC02_WriteAsync : Scenario
{
    private Services.InputBuffer _buffer = null!;
    private CliWrap.PipeSource _pipeSource = null!;

    protected override void Given()
    {
        _buffer = new Services.InputBuffer();
    }

    protected override async Task WhenAsync()
    {
        var act = async () => await _buffer.WriteAsync("test data");
        await act.Should().NotThrowAsync();
        _pipeSource = _buffer.ToPipeSource();
    }

    [Fact(DisplayName = "Then the write should succeed without throwing")]
    [Trait(Spec.UAC, "03")]
    public async Task UAC03_WriteAsyncShouldSucceed()
    {
        await ArrangeAndActAsync();
    }

    [Fact(DisplayName = "And ToPipeSource should return a non-null PipeSource")]
    [Trait(Spec.UAC, "04")]
    public async Task UAC04_ToPipeSourceShouldReturnNonNull()
    {
        await ArrangeAndActAsync();
        _pipeSource.Should().NotBeNull();
    }
}
