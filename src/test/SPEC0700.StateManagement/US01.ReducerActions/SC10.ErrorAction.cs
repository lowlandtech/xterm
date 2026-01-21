using FluentAssertions;
using LowlandTech.Components.Xterm.State;

namespace LowlandTech.Components.Xterm.Tests.SPEC0700.StateManagement.US01.ReducerActions;

[Trait(Spec.SPEC, "0700")]
[Trait(Spec.US, "01")]
[Trait(Spec.SC, "10")]
public class SC10_ErrorAction : Scenario
{
    private TerminalState _initialState = null!;
    private TerminalState _resultState = null!;

    protected override void Given()
    {
        _initialState = TerminalState.Initial;
        _initialState.LastError.Should().BeEmpty();
    }

    protected override void When()
    {
        var action = new TerminalAction.Error("Connection failed");
        _resultState = TerminalReducer.Reduce(_initialState, action);
    }

    [Fact(DisplayName = "Then LastError should be 'Connection failed'")]
    [Trait(Spec.UAC, "21")]
    public void UAC21_LastErrorShouldBeSet()
    {
        ArrangeAndAct();
        _resultState.LastError.Should().Be("Connection failed");
    }

    [Fact(DisplayName = "And IsRunning should be unchanged")]
    [Trait(Spec.UAC, "22")]
    public void UAC22_IsRunningShouldBeUnchanged()
    {
        ArrangeAndAct();
        _resultState.IsRunning.Should().Be(_initialState.IsRunning);
    }
}
