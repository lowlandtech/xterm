using FluentAssertions;
using LowlandTech.Components.Xterm.State;

namespace LowlandTech.Components.Xterm.Tests.SPEC0700.StateManagement.US02.StoreOperations;

[Trait(Spec.SPEC, "0700")]
[Trait(Spec.US, "02")]
[Trait(Spec.SC, "07")]
public class SC07_SubscribeDoesNotNotifyOnUnchangedState : Scenario
{
    private int _notificationCount = 0;
    private IDisposable? _subscription = null!;

    protected override void When()
    {
        _subscription = Store.Subscribe(_ => _notificationCount++);
        Store.Dispatch(new TerminalAction.SendInput("test"));
    }

    [Fact(DisplayName = "Then my callback should not be invoked")]
    [Trait(Spec.UAC, "12")]
    public void UAC12_CallbackShouldNotBeInvoked()
    {
        ArrangeAndAct();
        _notificationCount.Should().Be(0);
    }

    public override void Dispose()
    {
        _subscription?.Dispose();
        base.Dispose();
    }
}
