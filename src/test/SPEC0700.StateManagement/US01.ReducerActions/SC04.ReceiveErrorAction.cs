using FluentAssertions;
using LowlandTech.Components.Xterm.State;

namespace LowlandTech.Components.Xterm.Tests.SPEC0700.StateManagement.US01.ReducerActions;

[Trait(Spec.SPEC, "0700")]
[Trait(Spec.US, "01")]
[Trait(Spec.SC, "04")]
public class SC04_ReceiveErrorAction : Scenario
{
    private TerminalState _initialState = null!;
    private TerminalState _resultState = null!;

    protected override void Given()
    {
        _initialState = TerminalState.Initial with { IsRunning = true, ErrorBuffer = "Error: " };
        _initialState.IsRunning.Should().BeTrue();
        _initialState.ErrorBuffer.Should().Be("Error: ");
    }

    protected override void When()
    {
        var action = new TerminalAction.ReceiveError("File not found");
        _resultState = TerminalReducer.Reduce(_initialState, action);
    }

    [Fact(DisplayName = "Then ErrorBuffer should be 'Error: File not found'")]
    [Trait(Spec.UAC, "08")]
    public void UAC08_ErrorBufferShouldBeUpdated()
    {
        ArrangeAndAct();
        _resultState.ErrorBuffer.Should().Be("Error: File not found");
    }

    [Fact(DisplayName = "And IsRunning should be unchanged")]
    [Trait(Spec.UAC, "09")]
    public void UAC09_IsRunningShouldBeUnchanged()
    {
        ArrangeAndAct();
        _resultState.IsRunning.Should().Be(_initialState.IsRunning);
    }
}
