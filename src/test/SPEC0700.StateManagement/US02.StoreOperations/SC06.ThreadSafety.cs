using FluentAssertions;
using LowlandTech.Components.Xterm.State;

namespace LowlandTech.Components.Xterm.Tests.SPEC0700.StateManagement.US02.StoreOperations;

[Trait(Spec.SPEC, "0700")]
[Trait(Spec.US, "02")]
[Trait(Spec.SC, "06")]
public class SC06_ThreadSafety : Scenario
{
    private readonly List<Exception> _exceptions = [];

    protected override void When()
    {
        Parallel.For(0, 100, i =>
        {
            try
            {
                Store.Dispatch(new TerminalAction.ReceiveOutput($"Line {i}\n"));
                _ = Store.State;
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
    [Trait(Spec.UAC, "10")]
    public void UAC10_NoExceptionsShouldBeThrown()
    {
        ArrangeAndAct();
        _exceptions.Should().BeEmpty();
    }

    [Fact(DisplayName = "And State should be consistent")]
    [Trait(Spec.UAC, "11")]
    public void UAC11_StateShouldBeConsistent()
    {
        ArrangeAndAct();
        Store.State.OutputBuffer.Should().Contain("Line");
    }
}
