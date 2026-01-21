using FluentAssertions;
using LowlandTech.Components.Xterm.State;

namespace LowlandTech.Components.Xterm.Tests.SPEC0700.StateManagement.US02.StoreOperations;

[Trait(Spec.SPEC, "0700")]
[Trait(Spec.US, "02")]
[Trait(Spec.SC, "08")]
public class SC08_DisposePreventsOperations : Scenario
{
    private TerminalStore? _disposedStore = null!;

    protected override void Given()
    {
        _disposedStore = new TerminalStore();
        _disposedStore.Dispose();
    }

    [Fact(DisplayName = "Then Dispatch should throw ObjectDisposedException")]
    [Trait(Spec.UAC, "13")]
    public void UAC13_DispatchShouldThrowObjectDisposedException()
    {
        ArrangeAndAct();
        var act = () => _disposedStore.Dispatch(new TerminalAction.Start("pwsh"));
        act.Should().Throw<ObjectDisposedException>();
    }

    [Fact(DisplayName = "And Subscribe should throw ObjectDisposedException")]
    [Trait(Spec.UAC, "14")]
    public void UAC14_SubscribeShouldThrowObjectDisposedException()
    {
        ArrangeAndAct();
        var act = () => _disposedStore.Subscribe(_ => { });
        act.Should().Throw<ObjectDisposedException>();
    }

    public override void Dispose()
    {
        _disposedStore?.Dispose();
        base.Dispose();
    }
}
