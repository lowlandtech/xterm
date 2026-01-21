using FluentAssertions;
using LowlandTech.Components.Xterm.Services;

namespace LowlandTech.Components.Xterm.Tests.SPEC0710.ProcessExecution.US01.InputBuffer;

[Trait(Spec.SPEC, "0710")]
[Trait(Spec.US, "01")]
[Trait(Spec.SC, "03")]
public class SC03_MultipleWrites : Scenario
{
    private Services.InputBuffer _buffer = null!;

    protected override void Given()
    {
        _buffer = new Services.InputBuffer();
    }

    protected override void When()
    {
        Parallel.For(0, 100, i =>
        {
            var act = () => _buffer.Write($"Line {i}\n");
            act.Should().NotThrow();
        });
    }

    [Fact(DisplayName = "Then all writes should succeed without throwing")]
    [Trait(Spec.UAC, "05")]
    public void UAC05_AllWritesShouldSucceed()
    {
        ArrangeAndAct();
    }
}
