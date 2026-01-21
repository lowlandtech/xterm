using FluentAssertions;
using LowlandTech.Components.Xterm.State;

namespace LowlandTech.Components.Xterm.Tests.SPEC0700.StateManagement.US02.StoreOperations;

[Trait(Spec.SPEC, "0700")]
[Trait(Spec.US, "02")]
[Trait(Spec.SC, "02")]
public class SC02_DispatchUpdatesState : Scenario
{
    protected override void When()
    {
        Store.Dispatch(new TerminalAction.Start("pwsh"));
    }

    [Fact(DisplayName = "Then State should be updated")]
    [Trait(Spec.UAC, "03")]
    public void UAC03_StateShouldBeUpdated()
    {
        ArrangeAndAct();
        Store.State.Should().NotBe(TerminalState.Initial);
    }

    [Fact(DisplayName = "And IsRunning should be true")]
    [Trait(Spec.UAC, "04")]
    public void UAC04_IsRunningShouldBeTrue()
    {
        ArrangeAndAct();
        Store.State.IsRunning.Should().BeTrue();
    }

    [Fact(DisplayName = "And Shell should be 'pwsh'")]
    [Trait(Spec.UAC, "05")]
    public void UAC05_ShellShouldBePwsh()
    {
        ArrangeAndAct();
        Store.State.Shell.Should().Be("pwsh");
    }
}
