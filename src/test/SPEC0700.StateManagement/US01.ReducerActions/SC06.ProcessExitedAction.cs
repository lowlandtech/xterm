using FluentAssertions;
using LowlandTech.Components.Xterm.State;

namespace LowlandTech.Components.Xterm.Tests.SPEC0700.StateManagement.US01.ReducerActions;

[Trait(Spec.SPEC, "0700")]
[Trait(Spec.US, "01")]
[Trait(Spec.SC, "06")]
public class SC06_ProcessExitedAction : Scenario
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
        var action = new TerminalAction.ProcessExited(0);
        _resultState = TerminalReducer.Reduce(_initialState, action);
    }

    [Fact(DisplayName = "Then IsRunning should be false")]
    [Trait(Spec.UAC, "11")]
    public void UAC11_IsRunningShouldBeFalse()
    {
        ArrangeAndAct();
        _resultState.IsRunning.Should().BeFalse();
    }

    [Fact(DisplayName = "And HasExited should be true")]
    [Trait(Spec.UAC, "12")]
    public void UAC12_HasExitedShouldBeTrue()
    {
        ArrangeAndAct();
        _resultState.HasExited.Should().BeTrue();
    }

    [Fact(DisplayName = "And ExitCode should be 0")]
    [Trait(Spec.UAC, "13")]
    public void UAC13_ExitCodeShouldBeZero()
    {
        ArrangeAndAct();
        _resultState.ExitCode.Should().Be(0);
    }

    [Fact(DisplayName = "And ProcessId should be null")]
    [Trait(Spec.UAC, "14")]
    public void UAC14_ProcessIdShouldBeNull()
    {
        ArrangeAndAct();
        _resultState.ProcessId.Should().BeNull();
    }
}
