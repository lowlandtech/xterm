using FluentAssertions;
using LowlandTech.Components.Xterm.Services;

namespace LowlandTech.Components.Xterm.Tests.SPEC0710.ProcessExecution.US01.InputBuffer;

[Trait(Spec.SPEC, "0710")]
[Trait(Spec.US, "01")]
[Trait(Spec.SC, "04")]
public class SC04_WriteThrowsOnNull : Scenario
{
    private Services.InputBuffer _buffer = null!;

    protected override void Given()
    {
        _buffer = new Services.InputBuffer();
    }

    [Fact(DisplayName = "Then an ArgumentNullException should be thrown")]
    [Trait(Spec.UAC, "06")]
    public void UAC06_WriteShouldThrowArgumentNullException()
    {
        ArrangeAndAct();
        var act = () => _buffer.Write(null!);
        act.Should().Throw<ArgumentNullException>();
    }
}
