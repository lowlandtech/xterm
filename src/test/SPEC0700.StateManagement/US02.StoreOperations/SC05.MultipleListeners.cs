using FluentAssertions;
using LowlandTech.Components.Xterm.State;

namespace LowlandTech.Components.Xterm.Tests.SPEC0700.StateManagement.US02.StoreOperations;

[Trait(Spec.SPEC, "0700")]
[Trait(Spec.US, "02")]
[Trait(Spec.SC, "05")]
public class SC05_MultipleListeners : Scenario
{
    private readonly List<TerminalState> _notifications = [];
    private readonly List<IDisposable> _subscriptions = [];

    protected override void When()
    {
        _subscriptions.Add(Store.Subscribe(state => _notifications.Add(state)));
        _subscriptions.Add(Store.Subscribe(state => _notifications.Add(state)));
        Store.Dispatch(new TerminalAction.Start("pwsh"));
    }

    [Fact(DisplayName = "Then all listeners should be notified")]
    [Trait(Spec.UAC, "08")]
    public void UAC08_AllListenersShouldBeNotified()
    {
        ArrangeAndAct();
        _notifications.Should().HaveCount(2);
    }

    [Fact(DisplayName = "And each listener should receive the same state")]
    [Trait(Spec.UAC, "09")]
    public void UAC09_EachListenerShouldReceiveSameState()
    {
        ArrangeAndAct();
        _notifications.Should().AllSatisfy(s => s.IsRunning.Should().BeTrue());
    }

    public override void Dispose()
    {
        foreach (var subscription in _subscriptions)
        {
            subscription.Dispose();
        }
        base.Dispose();
    }
}
