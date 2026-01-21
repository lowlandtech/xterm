using FluentAssertions;
using LowlandTech.Components.Xterm.State;

namespace LowlandTech.Components.Xterm.Tests.SPEC0700.StateManagement.US02.StoreOperations;

[Trait(Spec.SPEC, "0700")]
[Trait(Spec.US, "02")]
[Trait(Spec.SC, "11")]
public class SC11_SubscriptionCanBeDisposedMultipleTimes : Scenario
{
    private IDisposable? _subscription = null!;

    protected override void Given()
    {
        _subscription = Store.Subscribe(_ => { });
    }

    [Fact(DisplayName = "Then no exception should be thrown")]
    [Trait(Spec.UAC, "18")]
    public void UAC18_NoExceptionShouldBeThrown()
    {
        ArrangeAndAct();
        var act = () =>
        {
            _subscription!.Dispose();
            _subscription.Dispose();
        };
        act.Should().NotThrow();
    }

    public override void Dispose()
    {
        _subscription?.Dispose();
        base.Dispose();
    }
}
