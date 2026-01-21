using FluentAssertions;
using LowlandTech.Components.Xterm.State;
using LowlandTech.Components.Xterm.Themes;

namespace LowlandTech.Components.Xterm.Tests.SPEC0700.StateManagement.US01.ReducerActions;

[Trait(Spec.SPEC, "0700")]
[Trait(Spec.US, "01")]
[Trait(Spec.SC, "09")]
public class SC09_ResetAction : Scenario
{
    private TerminalState _initialState = null!;
    private TerminalState _resultState = null!;

    protected override void Given()
    {
        _initialState = TerminalState.Initial with
        {
            IsRunning = true,
            ProcessId = 12345,
            OutputBuffer = "Some output",
            Theme = TerminalThemes.Dracula
        };
        _initialState.IsRunning.Should().BeTrue();
        _initialState.ProcessId.Should().Be(12345);
        _initialState.OutputBuffer.Should().Be("Some output");
    }

    protected override void When()
    {
        var action = new TerminalAction.Reset();
        _resultState = TerminalReducer.Reduce(_initialState, action);
    }

    [Fact(DisplayName = "Then state should equal TerminalState.Initial")]
    [Trait(Spec.UAC, "17")]
    public void UAC17_StateShouldEqualInitial()
    {
        ArrangeAndAct();
        _resultState.Should().Be(TerminalState.Initial);
    }

    [Fact(DisplayName = "And IsRunning should be false")]
    [Trait(Spec.UAC, "18")]
    public void UAC18_IsRunningShouldBeFalse()
    {
        ArrangeAndAct();
        _resultState.IsRunning.Should().BeFalse();
    }

    [Fact(DisplayName = "And ProcessId should be null")]
    [Trait(Spec.UAC, "19")]
    public void UAC19_ProcessIdShouldBeNull()
    {
        ArrangeAndAct();
        _resultState.ProcessId.Should().BeNull();
    }

    [Fact(DisplayName = "And OutputBuffer should be empty")]
    [Trait(Spec.UAC, "20")]
    public void UAC20_OutputBufferShouldBeEmpty()
    {
        ArrangeAndAct();
        _resultState.OutputBuffer.Should().BeEmpty();
    }
}
