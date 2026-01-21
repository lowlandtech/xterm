using Bunit;
using FluentAssertions;
using LowlandTech.Components.Xterm.Components;
using LowlandTech.Components.Xterm.State;

namespace LowlandTech.Components.Xterm.Tests.SPEC0720.TerminalComponent.US01.ComponentRendering;

[Trait(Spec.SPEC, "0720")]
[Trait(Spec.US, "01")]
[Trait(Spec.SC, "05")]
public class SC05_StoreDispatchesActions : TestContext
{
    private InteractiveTerminal _component = null!;
    private readonly List<TerminalState> _stateChanges = [];

    protected override void Given()
    {
        _component = new InteractiveTerminal();
        _component.Store.Subscribe(state => _stateChanges.Add(state));
    }

    protected override void When()
    {
        _component.Store.Dispatch(new TerminalAction.Start("pwsh"));
        _component.Store.Dispatch(new TerminalAction.ReceiveOutput("Hello"));
        _component.Store.Dispatch(new TerminalAction.ProcessStarted(1234));
    }

    [Fact(DisplayName = "Then State should be updated for each action")]
    [Trait(Spec.UAC, "11")]
    public void UAC11_StateShouldBeUpdatedForEachAction()
    {
        ArrangeAndAct();
        _stateChanges.Should().HaveCount(3);
    }

    [Fact(DisplayName = "And final state should reflect all changes")]
    [Trait(Spec.UAC, "12")]
    public void UAC12_FinalStateShouldReflectAllChanges()
    {
        ArrangeAndAct();
        var finalState = _stateChanges[^1];
        finalState.IsRunning.Should().BeTrue();
        finalState.OutputBuffer.Should().Be("Hello");
        finalState.ProcessId.Should().Be(1234);
    }
}
