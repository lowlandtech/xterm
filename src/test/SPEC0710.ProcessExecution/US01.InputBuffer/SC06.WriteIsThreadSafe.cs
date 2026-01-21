using FluentAssertions;
using LowlandTech.Components.Xterm.Services;

namespace LowlandTech.Components.Xterm.Tests.SPEC0710.ProcessExecution.US01.InputBuffer;

[Trait(Spec.SPEC, "0710")]
[Trait(Spec.US, "01")]
[Trait(Spec.SC, "06")]
public class SC06_WriteIsThreadSafe : Scenario
{
    private Services.InputBuffer _buffer = null!;
    private readonly List<Exception> _exceptions = [];

    protected override void Given()
    {
        _buffer = new Services.InputBuffer();
    }

    protected override void When()
    {
        Parallel.For(0, 100, i =>
        {
            try
            {
                _buffer.Write($"Line {i}\n");
            }
            catch (Exception ex)
            {
                lock (_exceptions)
                {
                    _exceptions.Add(ex);
                }
            }
        });
    }

    [Fact(DisplayName = "Then no exceptions should be thrown")]
    [Trait(Spec.UAC, "08")]
    public void UAC08_NoExceptionsShouldBeThrown()
    {
        ArrangeAndAct();
        _exceptions.Should().BeEmpty();
    }
}
