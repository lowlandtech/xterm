using FluentAssertions;
using LowlandTech.Components.Xterm.Services;

namespace LowlandTech.Components.Xterm.Tests.SPEC0710.ProcessExecution.US01.InputBuffer;

[Trait(Spec.SPEC, "0710")]
[Trait(Spec.US, "01")]
[Trait(Spec.SC, "07")]
public class SC07_CompleteCanBeCalledMultipleTimes : Scenario
{
    private Services.InputBuffer _buffer = null!;

    protected override void Given()
    {
        _buffer = new Services.InputBuffer();
    }

    [Fact(DisplayName = "Then the first call should not throw")]
    [Trait(Spec.UAC, "09")]
    public void UAC09_CompleteShouldNotThrow()
    {
        ArrangeAndAct();
        var act = () =>
        {
            _buffer.Complete();
        };
        act.Should().NotThrow();
    }
}
