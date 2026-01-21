using Bunit;
using FluentAssertions;
using LowlandTech.Components.Xterm.Components;

namespace LowlandTech.Components.Xterm.Tests.SPEC0720.TerminalComponent.US01.ComponentRendering;

[Trait(Spec.SPEC, "0720")]
[Trait(Spec.US, "01")]
[Trait(Spec.SC, "02")]
public class SC02_DefaultParametersAreSet : TestContext
{
    [Fact(DisplayName = "Then AutoStart should be true")]
    [Trait(Spec.UAC, "03")]
    public void UAC03_AutoStartShouldBeTrue()
    {
        var component = new InteractiveTerminal();
        component.AutoStart.Should().BeTrue();
    }

    [Fact(DisplayName = "And FontSize should be 14")]
    [Trait(Spec.UAC, "04")]
    public void UAC04_FontSizeShouldBe14()
    {
        var component = new InteractiveTerminal();
        component.FontSize.Should().Be(14);
    }

    [Fact(DisplayName = "And CursorBlink should be true")]
    [Trait(Spec.UAC, "05")]
    public void UAC05_CursorBlinkShouldBeTrue()
    {
        var component = new InteractiveTerminal();
        component.CursorBlink.Should().BeTrue();
    }

    [Fact(DisplayName = "And Height should be '100%'")]
    [Trait(Spec.UAC, "06")]
    public void UAC06_HeightShouldBe100Percent()
    {
        var component = new InteractiveTerminal();
        component.Height.Should().Be("100%");
    }

    [Fact(DisplayName = "And Width should be '100%'")]
    [Trait(Spec.UAC, "07")]
    public void UAC07_WidthShouldBe100Percent()
    {
        var component = new InteractiveTerminal();
        component.Width.Should().Be("100%");
    }
}
