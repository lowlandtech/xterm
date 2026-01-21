using FluentAssertions;
using LowlandTech.Components.Xterm.State;

namespace LowlandTech.Components.Xterm.Tests.SPEC0700.StateManagement.US02.StoreOperations;

[Trait(Spec.SPEC, "0700")]
[Trait(Spec.US, "02")]
[Trait(Spec.SC, "01")]
public class SC01_InitialState : Scenario
{
    [Fact(DisplayName = "Then State should equal TerminalState.Initial")]
    [Trait(Spec.UAC, "01")]
    public void UAC01_StateShouldEqualInitial()
    {
        Store.State.Should().Be(TerminalState.Initial);
    }

    [Fact(DisplayName = "And IsRunning should be false")]
    [Trait(Spec.UAC, "02")]
    public void UAC02_IsRunningShouldBeFalse()
    {
        Store.State.IsRunning.Should().BeFalse();
    }

    [Fact(DisplayName = "And ProcessId should be null")]
    [Trait(Spec.UAC, "03")]
    public void UAC03_ProcessIdShouldBeNull()
    {
        Store.State.ProcessId.Should().BeNull();
    }
}
