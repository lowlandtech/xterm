using Bunit;
using FluentAssertions;
using LowlandTech.Components.Xterm.Components;
using LowlandTech.Components.Xterm.State;

namespace LowlandTech.Components.Xterm.Tests.SPEC0720.TerminalComponent.US01.ComponentRendering;

[Trait(Spec.SPEC, "0720")]
[Trait(Spec.US, "01")]
[Trait(Spec.SC, "01")]
public class SC01_StoreIsInitialized : TestContext
{
    [Fact(DisplayName = "Then Store should not be null")]
    [Trait(Spec.UAC, "01")]
    public void UAC01_StoreShouldNotBeNull()
    {
        var component = new InteractiveTerminal();
        component.Store.Should().NotBeNull();
    }

    [Fact(DisplayName = "And Store.State should equal TerminalState.Initial")]
    [Trait(Spec.UAC, "02")]
    public void UAC02_StoreStateShouldEqualInitial()
    {
        var component = new InteractiveTerminal();
        component.Store.State.Should().Be(TerminalState.Initial);
    }
}
