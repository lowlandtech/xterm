using FluentAssertions;
using LowlandTech.Components.Xterm.Services;

namespace LowlandTech.Components.Xterm.Tests.SPEC0710.ProcessExecution.US01.InputBuffer;

[Trait(Spec.SPEC, "0710")]
[Trait(Spec.US, "01")]
[Trait(Spec.SC, "01")]
public class SC01_WriteAndRead : Scenario
{
    private Services.InputBuffer _buffer = null!;
    private CliWrap.PipeSource _pipeSource = null!;

    protected override void Given()
    {
        _buffer = new Services.InputBuffer();
    }

    protected override void When()
    {
        var act = () => _buffer.Write("test data");
        act.Should().NotThrow();
        _pipeSource = _buffer.ToPipeSource();
    }

    [Fact(DisplayName = "Then the write should succeed without throwing")]
    [Trait(Spec.UAC, "01")]
    public void UAC01_WriteShouldSucceed()
    {
        ArrangeAndAct();
    }

    [Fact(DisplayName = "And ToPipeSource should return a non-null PipeSource")]
    [Trait(Spec.UAC, "02")]
    public void UAC02_ToPipeSourceShouldReturnNonNull()
    {
        ArrangeAndAct();
        _pipeSource.Should().NotBeNull();
    }
}
