using Bunit;
using FluentAssertions;
using LowlandTech.Components.Xterm.Components;
using LowlandTech.Components.Xterm.State;

namespace LowlandTech.Components.Xterm.Tests.SPEC0720.TerminalComponent.US01.ComponentRendering;

[Trait(Spec.SPEC, "0720")]
[Trait(Spec.US, "01")]
[Trait(Spec.SC, "03")]
public class SC03_IsRunningReflectsStoreState : TestContext
{
    private InteractiveTerminal _component = null!;

    protected override void Given()
    {
        _component = new InteractiveTerminal();
    }

    [Fact(DisplayName = "Then IsRunning should be false initially")]
    [Trait(Spec.UAC, "08")]
    public void UAC08_IsRunningShouldBeFalseInitially()
    {
        _component = new InteractiveTerminal();
        _component.IsRunning.Should().BeFalse();
    }

    [Fact(DisplayName = "And IsRunning should be true after Start action")]
    [Trait(Spec.UAC, "09")]
    public void UAC09_IsRunningShouldBeTrueAfterStartAction()
    {
        _component = new InteractiveTerminal();
        _component.Store.Dispatch(new TerminalAction.Start("pwsh"));
        _component.IsRunning.Should().BeTrue();
    }
}
