using FluentAssertions;
using LowlandTech.Components.Xterm.State;
using LowlandTech.Components.Xterm.Themes;

namespace LowlandTech.Components.Xterm.Tests.SPEC0700.StateManagement.US01.ReducerActions;

[Trait(Spec.SPEC, "0700")]
[Trait(Spec.US, "01")]
[Trait(Spec.SC, "07")]
public class SC07_SetThemeAction : Scenario
{
    private TerminalState _initialState = null!;
    private TerminalState _resultState = null!;

    protected override void Given()
    {
        _initialState = TerminalState.Initial;
        _initialState.Theme.Should().Be(TerminalThemes.Dark);
    }

    protected override void When()
    {
        var action = new TerminalAction.SetTheme(TerminalThemes.Monokai);
        _resultState = TerminalReducer.Reduce(_initialState, action);
    }

    [Fact(DisplayName = "Then Theme should be Monokai")]
    [Trait(Spec.UAC, "14")]
    public void UAC14_ThemeShouldBeMonokai()
    {
        ArrangeAndAct();
        _resultState.Theme.Should().Be(TerminalThemes.Monokai);
    }

    [Fact(DisplayName = "And other state properties should be unchanged")]
    [Trait(Spec.UAC, "15")]
    public void UAC15_OtherPropertiesUnchanged()
    {
        ArrangeAndAct();
        _resultState.IsRunning.Should().Be(_initialState.IsRunning);
        _resultState.Shell.Should().Be(_initialState.Shell);
        _resultState.OutputBuffer.Should().Be(_initialState.OutputBuffer);
    }
}
