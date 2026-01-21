using FluentAssertions;
using LowlandTech.Components.Xterm.State;

namespace LowlandTech.Components.Xterm.Tests.SPEC0700.StateManagement.US02.StoreOperations;

[Trait(Spec.SPEC, "0700")]
[Trait(Spec.US, "02")]
[Trait(Spec.SC, "09")]
public class SC09_DispatchContinuesOnListenerException : Scenario
{
    private bool _secondListenerCalled = false;
    private readonly List<IDisposable> _subscriptions = [];

    protected override void When()
    {
        _subscriptions.Add(Store.Subscribe(_ => throw new InvalidOperationException()));
        _subscriptions.Add(Store.Subscribe(_ => _secondListenerCalled = true));
        var act = () => Store.Dispatch(new TerminalAction.Start("pwsh"));
        act.Should().NotThrow();
    }

    [Fact(DisplayName = "Then the exception should not propagate")]
    [Trait(Spec.UAC, "15")]
    public void UAC15_ExceptionShouldNotPropagate()
    {
        ArrangeAndAct();
    }

    [Fact(DisplayName = "And other listeners should still be notified")]
    [Trait(Spec.UAC, "16")]
    public void UAC16_OtherListenersShouldBeNotified()
    {
        ArrangeAndAct();
        _secondListenerCalled.Should().BeTrue();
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
