using FluentAssertions;
using LowlandTech.Components.Xterm.State;

namespace LowlandTech.Components.Xterm.Tests.SPEC0700.StateManagement.US02.StoreOperations;

[Trait(Spec.SPEC, "0700")]
[Trait(Spec.US, "02")]
[Trait(Spec.SC, "10")]
public class SC10_MultipleDispatchesAccumulateState : Scenario
{
    protected override void When()
    {
        Store.Dispatch(new TerminalAction.Start("pwsh"));
        Store.Dispatch(new TerminalAction.ProcessStarted(1234));
        Store.Dispatch(new TerminalAction.ReceiveOutput("Hello"));
        Store.Dispatch(new TerminalAction.ReceiveOutput(" World"));
    }

    [Fact(DisplayName = "Then State should reflect all accumulated changes")]
    [Trait(Spec.UAC, "17")]
    public void UAC17_StateShouldReflectAllChanges()
    {
        ArrangeAndAct();
        Store.State.IsRunning.Should().BeTrue();
        Store.State.ProcessId.Should().Be(1234);
        Store.State.OutputBuffer.Should().Be("Hello World");
    }
}
