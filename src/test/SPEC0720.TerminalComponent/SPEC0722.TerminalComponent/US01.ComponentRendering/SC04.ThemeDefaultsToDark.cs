using Bunit;
using FluentAssertions;
using LowlandTech.Components.Xterm.Components;
using LowlandTech.Components.Xterm.Themes;

namespace LowlandTech.Components.Xterm.Tests.SPEC0720.TerminalComponent.US01.ComponentRendering;

[Trait(Spec.SPEC, "0720")]
[Trait(Spec.US, "01")]
[Trait(Spec.SC, "04")]
public class SC04_ThemeDefaultsToDark : TestContext
{
    [Fact(DisplayName = "Then Theme should be TerminalThemes.Dark")]
    [Trait(Spec.UAC, "10")]
    public void UAC10_ThemeShouldBeDark()
    {
        var component = new InteractiveTerminal();
        component.Theme.Should().Be(TerminalThemes.Dark);
    }
}
