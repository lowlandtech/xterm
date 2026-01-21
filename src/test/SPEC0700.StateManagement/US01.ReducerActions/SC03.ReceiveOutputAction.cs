using FluentAssertions;
using LowlandTech.Components.Xterm.State;

namespace LowlandTech.Components.Xterm.Tests.SPEC0700.StateManagement.US01.ReducerActions;

[Trait(Spec.SPEC, "0700")]
[Trait(Spec.US, "01")]
[Trait(Spec.SC, "03")]
public class SC03_ReceiveOutputAction : Scenario
{
    private TerminalState _initialState = null!;
    private TerminalState _resultState = null!;

    protected override void Given()
    {
        _initialState = TerminalState.Initial with { IsRunning = true, OutputBuffer = "Hello " };
        _initialState.IsRunning.Should().BeTrue();
        _initialState.OutputBuffer.Should().Be("Hello ");
    }

    protected override void When()
    {
        var action = new TerminalAction.ReceiveOutput("World");
        _resultState = TerminalReducer.Reduce(_initialState, action);
    }

    [Fact(DisplayName = "Then OutputBuffer should be 'Hello World'")]
    [Trait(Spec.UAC, "06")]
    public void UAC06_OutputBufferShouldBeHelloWorld()
    {
        ArrangeAndAct();
        _resultState.OutputBuffer.Should().Be("Hello World");
    }

    [Fact(DisplayName = "And IsRunning should be unchanged")]
    [Trait(Spec.UAC, "07")]
    public void UAC07_IsRunningShouldBeUnchanged()
    {
        ArrangeAndAct();
        _resultState.IsRunning.Should().Be(_initialState.IsRunning);
    }
}
