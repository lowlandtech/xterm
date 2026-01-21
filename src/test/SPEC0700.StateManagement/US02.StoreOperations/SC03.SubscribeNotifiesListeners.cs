using FluentAssertions;
using LowlandTech.Components.Xterm.State;

namespace LowlandTech.Components.Xterm.Tests.SPEC0700.StateManagement.US02.StoreOperations;

[Trait(Spec.SPEC, "0700")]
[Trait(Spec.US, "02")]
[Trait(Spec.SC, "03")]
public class SC03_SubscribeNotifiesListeners : Scenario
{
    private TerminalState? _receivedState = null!;
    private IDisposable? _subscription = null!;

    protected override void When()
    {
        _subscription = Store.Subscribe(state => _receivedState = state);
        Store.Dispatch(new TerminalAction.Start("pwsh"));
    }

    [Fact(DisplayName = "Then my subscription callback should be invoked")]
    [Trait(Spec.UAC, "05")]
    public void UAC05_CallbackShouldBeInvoked()
    {
        ArrangeAndAct();
        _receivedState.Should().NotBeNull();
    }

    [Fact(DisplayName = "And the received state should have IsRunning = true")]
    [Trait(Spec.UAC, "06")]
    public void UAC06_ReceivedStateShouldHaveIsRunningTrue()
    {
        ArrangeAndAct();
        _receivedState!.IsRunning.Should().BeTrue();
    }

    public override void Dispose()
    {
        _subscription?.Dispose();
        base.Dispose();
    }
}
