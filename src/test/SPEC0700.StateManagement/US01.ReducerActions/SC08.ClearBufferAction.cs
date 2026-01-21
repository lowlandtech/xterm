using FluentAssertions;
using LowlandTech.Components.Xterm.State;

namespace LowlandTech.Components.Xterm.Tests.SPEC0700.StateManagement.US01.ReducerActions;

[Trait(Spec.SPEC, "0700")]
[Trait(Spec.US, "01")]
[Trait(Spec.SC, "08")]
public class SC08_ClearBufferAction : Scenario
{
    private TerminalState _initialState = null!;
    private TerminalState _resultState = null!;

    protected override void Given()
    {
        _initialState = TerminalState.Initial with
        {
            IsRunning = true,
            OutputBuffer = "Some output",
            ErrorBuffer = "Some error"
        };
        _initialState.IsRunning.Should().BeTrue();
        _initialState.OutputBuffer.Should().Be("Some output");
        _initialState.ErrorBuffer.Should().Be("Some error");
    }

    protected override void When()
    {
        var action = new TerminalAction.ClearBuffer();
        _resultState = TerminalReducer.Reduce(_initialState, action);
    }

    [Fact(DisplayName = "Then OutputBuffer should be empty")]
    [Trait(Spec.UAC, "15")]
    public void UAC15_OutputBufferShouldBeEmpty()
    {
        ArrangeAndAct();
        _resultState.OutputBuffer.Should().BeEmpty();
    }

    [Fact(DisplayName = "And ErrorBuffer should be empty")]
    [Trait(Spec.UAC, "16")]
    public void UAC16_ErrorBufferShouldBeEmpty()
    {
        ArrangeAndAct();
        _resultState.ErrorBuffer.Should().BeEmpty();
    }

    [Fact(DisplayName = "And IsRunning should be unchanged")]
    [Trait(Spec.UAC, "17")]
    public void UAC17_IsRunningShouldBeUnchanged()
    {
        ArrangeAndAct();
        _resultState.IsRunning.Should().Be(_initialState.IsRunning);
    }
}
