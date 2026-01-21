using FluentAssertions;
using LowlandTech.Components.Xterm.State;

namespace LowlandTech.Components.Xterm.Tests.SPEC0700.StateManagement.US01.ReducerActions;

[Trait(Spec.SPEC, "0700")]
[Trait(Spec.US, "01")]
[Trait(Spec.SC, "01")]
public class SC01_StartAction : Scenario
{
    private TerminalState _initialState = null!;
    private TerminalState _resultState = null!;

    protected override void Given()
    {
        _initialState = TerminalState.Initial;
        _initialState.IsRunning.Should().BeFalse();
    }

    protected override void When()
    {
        var action = new TerminalAction.Start("pwsh", "/home");
        _resultState = TerminalReducer.Reduce(_initialState, action);
    }

    [Fact(DisplayName = "Then IsRunning should be true")]
    [Trait(Spec.UAC, "01")]
    public void UAC01_IsRunningShouldBeTrue()
    {
        ArrangeAndAct();
        _resultState.IsRunning.Should().BeTrue();
    }

    [Fact(DisplayName = "And HasExited should be false")]
    [Trait(Spec.UAC, "02")]
    public void UAC02_HasExitedShouldBeFalse()
    {
        ArrangeAndAct();
        _resultState.HasExited.Should().BeFalse();
    }

    [Fact(DisplayName = "And Shell should be 'pwsh'")]
    [Trait(Spec.UAC, "03")]
    public void UAC03_ShellShouldBePwsh()
    {
        ArrangeAndAct();
        _resultState.Shell.Should().Be("pwsh");
    }

    [Fact(DisplayName = "And WorkingDirectory should be '/home'")]
    [Trait(Spec.UAC, "04")]
    public void UAC04_WorkingDirectoryShouldBeHome()
    {
        ArrangeAndAct();
        _resultState.WorkingDirectory.Should().Be("/home");
    }

    [Fact(DisplayName = "And LastError should be empty")]
    [Trait(Spec.UAC, "05")]
    public void UAC05_LastErrorShouldBeEmpty()
    {
        ArrangeAndAct();
        _resultState.LastError.Should().BeEmpty();
    }
}
