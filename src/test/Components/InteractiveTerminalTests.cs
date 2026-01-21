using Bunit;
using FluentAssertions;
using LowlandTech.Components.Xterm.Components;
using LowlandTech.Components.Xterm.State;
using LowlandTech.Components.Xterm.Themes;

namespace LowlandTech.Components.Xterm.Tests.Components;

public class InteractiveTerminalTests : TestContext
{
    [Fact]
    public void Store_IsInitialized()
    {
        // Act - Create component directly without rendering (to avoid JS interop)
        var component = new InteractiveTerminal();

        // Assert
        component.Store.Should().NotBeNull();
        component.Store.State.Should().Be(TerminalState.Initial);
    }

    [Fact]
    public void DefaultParameters_AreSet()
    {
        // Act
        var component = new InteractiveTerminal();

        // Assert
        component.AutoStart.Should().BeTrue();
        component.FontSize.Should().Be(14);
        component.CursorBlink.Should().BeTrue();
        component.Height.Should().Be("100%");
        component.Width.Should().Be("100%");
    }

    [Fact]
    public void IsRunning_ReflectsStoreState()
    {
        // Arrange
        var component = new InteractiveTerminal();

        // Act - Initially not running
        component.IsRunning.Should().BeFalse();

        // Update store directly
        component.Store.Dispatch(new TerminalAction.Start("pwsh"));

        // Assert
        component.IsRunning.Should().BeTrue();
    }

    [Fact]
    public void Theme_DefaultsToDark()
    {
        // Act
        var component = new InteractiveTerminal();

        // Assert
        component.Theme.Should().Be(TerminalThemes.Dark);
    }

    [Fact]
    public void Store_DispatchesActions()
    {
        // Arrange
        var component = new InteractiveTerminal();
        var stateChanges = new List<TerminalState>();
        using var _ = component.Store.Subscribe(state => stateChanges.Add(state));

        // Act
        component.Store.Dispatch(new TerminalAction.Start("pwsh"));
        component.Store.Dispatch(new TerminalAction.ReceiveOutput("Hello"));
        component.Store.Dispatch(new TerminalAction.ProcessStarted(1234));

        // Assert
        stateChanges.Should().HaveCount(3);
        stateChanges[^1].IsRunning.Should().BeTrue();
        stateChanges[^1].OutputBuffer.Should().Be("Hello");
        stateChanges[^1].ProcessId.Should().Be(1234);
    }
}
