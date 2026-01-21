using FluentAssertions;
using LowlandTech.Components.Xterm.State;

namespace LowlandTech.Components.Xterm.Tests.SPEC0700.StateManagement.US01.ReducerActions;

[Trait(Spec.SPEC, "0700")]
[Trait(Spec.US, "01")]
[Trait(Spec.SC, "05")]
public class SC05_ProcessStartedAction : Scenario
{
    private TerminalState _initialState = null!;
    private TerminalState _resultState = null!;

    protected override void Given()
    {
        _initialState = TerminalState.Initial with { IsRunning = true, Shell = "pwsh" };
        _initialState.IsRunning.Should().BeTrue();
        _initialState.Shell.Should().Be("pwsh");
        _initialState.ProcessId.Should().BeNull();
    }

    protected override void When()
    {
        var action = new TerminalAction.ProcessStarted(12345);
        _resultState = TerminalReducer.Reduce(_initialState, action);
    }

    [Fact(DisplayName = "Then ProcessId should be 12345")]
    [Trait(Spec.UAC, "10")]
    public void UAC10_ProcessIdShouldBeSet()
    {
        ArrangeAndAct();
        _resultState.ProcessId.Should().Be(12345);
    }

    [Fact(DisplayName = "And IsRunning should remain true")]
    [Trait(Spec.UAC, "11")]
    public void UAC11_IsRunningShouldRemainTrue()
    {
        ArrangeAndAct();
        _resultState.IsRunning.Should().BeTrue();
    }
}
