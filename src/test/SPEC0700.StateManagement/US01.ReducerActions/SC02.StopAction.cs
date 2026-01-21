using FluentAssertions;
using LowlandTech.Components.Xterm.State;

namespace LowlandTech.Components.Xterm.Tests.SPEC0700.StateManagement.US01.ReducerActions;

[Trait(Spec.SPEC, "0700")]
[Trait(Spec.US, "01")]
[Trait(Spec.SC, "02")]
public class SC02_StopAction : Scenario
{
    private TerminalState _initialState = null!;
    private TerminalState _resultState = null!;

    protected override void Given()
    {
        _initialState = TerminalState.Initial with { IsRunning = true, ProcessId = 12345 };
        _initialState.IsRunning.Should().BeTrue();
        _initialState.ProcessId.Should().Be(12345);
    }

    protected override void When()
    {
        var action = new TerminalAction.Stop();
        _resultState = TerminalReducer.Reduce(_initialState, action);
    }

    [Fact(DisplayName = "Then IsRunning should be false")]
    [Trait(Spec.UAC, "04")]
    public void UAC04_IsRunningShouldBeFalse()
    {
        ArrangeAndAct();
        _resultState.IsRunning.Should().BeFalse();
    }

    [Fact(DisplayName = "And ProcessId should be null")]
    [Trait(Spec.UAC, "05")]
    public void UAC05_ProcessIdShouldBeNull()
    {
        ArrangeAndAct();
        _resultState.ProcessId.Should().BeNull();
    }
}
