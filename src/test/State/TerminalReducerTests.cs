using FluentAssertions;
using LowlandTech.Components.Xterm.State;
using LowlandTech.Components.Xterm.Themes;

namespace LowlandTech.Components.Xterm.Tests.State;

public class TerminalReducerTests
{
    [Fact]
    public void Reduce_StartAction_SetsIsRunningAndShell()
    {
        // Arrange
        var state = TerminalState.Initial;
        var action = new TerminalAction.Start("pwsh", "/home/user");

        // Act
        var newState = TerminalReducer.Reduce(state, action);

        // Assert
        newState.IsRunning.Should().BeTrue();
        newState.Shell.Should().Be("pwsh");
        newState.WorkingDirectory.Should().Be("/home/user");
        newState.HasExited.Should().BeFalse();
        newState.LastError.Should().BeEmpty();
    }

    [Fact]
    public void Reduce_StopAction_SetsIsRunningToFalse()
    {
        // Arrange
        var state = TerminalState.Initial with { IsRunning = true };
        var action = new TerminalAction.Stop();

        // Act
        var newState = TerminalReducer.Reduce(state, action);

        // Assert
        newState.IsRunning.Should().BeFalse();
    }

    [Fact]
    public void Reduce_ReceiveOutputAction_AppendsToOutputBuffer()
    {
        // Arrange
        var state = TerminalState.Initial with { OutputBuffer = "Hello " };
        var action = new TerminalAction.ReceiveOutput("World");

        // Act
        var newState = TerminalReducer.Reduce(state, action);

        // Assert
        newState.OutputBuffer.Should().Be("Hello World");
    }

    [Fact]
    public void Reduce_ReceiveErrorAction_AppendsToErrorBuffer()
    {
        // Arrange
        var state = TerminalState.Initial with { ErrorBuffer = "Error: " };
        var action = new TerminalAction.ReceiveError("File not found");

        // Act
        var newState = TerminalReducer.Reduce(state, action);

        // Assert
        newState.ErrorBuffer.Should().Be("Error: File not found");
    }

    [Fact]
    public void Reduce_ProcessStartedAction_SetsProcessId()
    {
        // Arrange
        var state = TerminalState.Initial with { IsRunning = true };
        var action = new TerminalAction.ProcessStarted(12345);

        // Act
        var newState = TerminalReducer.Reduce(state, action);

        // Assert
        newState.ProcessId.Should().Be(12345);
    }

    [Fact]
    public void Reduce_ProcessExitedAction_UpdatesExitState()
    {
        // Arrange
        var state = TerminalState.Initial with { IsRunning = true, ProcessId = 12345 };
        var action = new TerminalAction.ProcessExited(0);

        // Act
        var newState = TerminalReducer.Reduce(state, action);

        // Assert
        newState.IsRunning.Should().BeFalse();
        newState.HasExited.Should().BeTrue();
        newState.ExitCode.Should().Be(0);
        newState.ProcessId.Should().BeNull();
    }

    [Fact]
    public void Reduce_SetThemeAction_ChangesTheme()
    {
        // Arrange
        var state = TerminalState.Initial;
        var action = new TerminalAction.SetTheme(TerminalThemes.Monokai);

        // Act
        var newState = TerminalReducer.Reduce(state, action);

        // Assert
        newState.Theme.Should().Be(TerminalThemes.Monokai);
    }

    [Fact]
    public void Reduce_ClearBufferAction_ClearsBuffers()
    {
        // Arrange
        var state = TerminalState.Initial with
        {
            OutputBuffer = "Some output",
            ErrorBuffer = "Some error"
        };
        var action = new TerminalAction.ClearBuffer();

        // Act
        var newState = TerminalReducer.Reduce(state, action);

        // Assert
        newState.OutputBuffer.Should().BeEmpty();
        newState.ErrorBuffer.Should().BeEmpty();
    }

    [Fact]
    public void Reduce_ResetAction_ReturnsInitialState()
    {
        // Arrange
        var state = TerminalState.Initial with
        {
            IsRunning = true,
            ProcessId = 12345,
            OutputBuffer = "Some output",
            Theme = TerminalThemes.Dracula
        };
        var action = new TerminalAction.Reset();

        // Act
        var newState = TerminalReducer.Reduce(state, action);

        // Assert
        newState.Should().Be(TerminalState.Initial);
    }

    [Fact]
    public void Reduce_ErrorAction_SetsLastError()
    {
        // Arrange
        var state = TerminalState.Initial;
        var action = new TerminalAction.Error("Connection failed");

        // Act
        var newState = TerminalReducer.Reduce(state, action);

        // Assert
        newState.LastError.Should().Be("Connection failed");
    }

    [Fact]
    public void Reduce_SendInputAction_DoesNotChangeState()
    {
        // Arrange
        var state = TerminalState.Initial with { IsRunning = true };
        var action = new TerminalAction.SendInput("ls -la");

        // Act
        var newState = TerminalReducer.Reduce(state, action);

        // Assert
        newState.Should().BeSameAs(state);
    }

    [Fact]
    public void Reduce_PreservesUnrelatedState()
    {
        // Arrange
        var state = TerminalState.Initial with
        {
            IsRunning = true,
            ProcessId = 12345,
            Theme = TerminalThemes.Monokai
        };
        var action = new TerminalAction.ReceiveOutput("test");

        // Act
        var newState = TerminalReducer.Reduce(state, action);

        // Assert
        newState.IsRunning.Should().BeTrue();
        newState.ProcessId.Should().Be(12345);
        newState.Theme.Should().Be(TerminalThemes.Monokai);
    }
}
