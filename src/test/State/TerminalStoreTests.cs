using FluentAssertions;
using LowlandTech.Components.Xterm.State;
using LowlandTech.Components.Xterm.Themes;

namespace LowlandTech.Components.Xterm.Tests.State;

public class TerminalStoreTests
{
    [Fact]
    public void State_ReturnsInitialState_WhenNoActionsDispatched()
    {
        // Arrange
        using var store = new TerminalStore();

        // Act
        var state = store.State;

        // Assert
        state.Should().Be(TerminalState.Initial);
    }

    [Fact]
    public void Dispatch_UpdatesState()
    {
        // Arrange
        using var store = new TerminalStore();

        // Act
        store.Dispatch(new TerminalAction.Start("pwsh"));

        // Assert
        store.State.IsRunning.Should().BeTrue();
        store.State.Shell.Should().Be("pwsh");
    }

    [Fact]
    public void Subscribe_NotifiesListenerOnStateChange()
    {
        // Arrange
        using var store = new TerminalStore();
        TerminalState? receivedState = null;
        using var _ = store.Subscribe(state => receivedState = state);

        // Act
        store.Dispatch(new TerminalAction.Start("cmd"));

        // Assert
        receivedState.Should().NotBeNull();
        receivedState!.IsRunning.Should().BeTrue();
    }

    [Fact]
    public void Subscribe_DoesNotNotify_WhenStateUnchanged()
    {
        // Arrange
        using var store = new TerminalStore();
        var notificationCount = 0;
        using var _ = store.Subscribe(_ => notificationCount++);

        // Act - SendInput doesn't change state
        store.Dispatch(new TerminalAction.SendInput("test"));

        // Assert
        notificationCount.Should().Be(0);
    }

    [Fact]
    public void Subscribe_ReturnsDisposable_ThatUnsubscribes()
    {
        // Arrange
        using var store = new TerminalStore();
        var notificationCount = 0;
        var subscription = store.Subscribe(_ => notificationCount++);

        // Act
        subscription.Dispose();
        store.Dispatch(new TerminalAction.Start("pwsh"));

        // Assert
        notificationCount.Should().Be(0);
    }

    [Fact]
    public void Subscribe_MultipleListeners_AllNotified()
    {
        // Arrange
        using var store = new TerminalStore();
        var notifications = new List<TerminalState>();
        using var sub1 = store.Subscribe(state => notifications.Add(state));
        using var sub2 = store.Subscribe(state => notifications.Add(state));

        // Act
        store.Dispatch(new TerminalAction.Start("pwsh"));

        // Assert
        notifications.Should().HaveCount(2);
        notifications.Should().AllSatisfy(s => s.IsRunning.Should().BeTrue());
    }

    [Fact]
    public void Dispatch_MultipleActions_StateAccumulates()
    {
        // Arrange
        using var store = new TerminalStore();

        // Act
        store.Dispatch(new TerminalAction.Start("pwsh"));
        store.Dispatch(new TerminalAction.ProcessStarted(1234));
        store.Dispatch(new TerminalAction.ReceiveOutput("Hello"));
        store.Dispatch(new TerminalAction.ReceiveOutput(" World"));

        // Assert
        store.State.IsRunning.Should().BeTrue();
        store.State.ProcessId.Should().Be(1234);
        store.State.OutputBuffer.Should().Be("Hello World");
    }

    [Fact]
    public void Dispose_PreventsDispatch()
    {
        // Arrange
        var store = new TerminalStore();
        store.Dispose();

        // Act & Assert
        var act = () => store.Dispatch(new TerminalAction.Start("pwsh"));
        act.Should().Throw<ObjectDisposedException>();
    }

    [Fact]
    public void Dispose_PreventsSubscribe()
    {
        // Arrange
        var store = new TerminalStore();
        store.Dispose();

        // Act & Assert
        var act = () => store.Subscribe(_ => { });
        act.Should().Throw<ObjectDisposedException>();
    }

    [Fact]
    public void Dispose_ClearsListeners()
    {
        // Arrange
        var store = new TerminalStore();
        var notificationCount = 0;
        using var _ = store.Subscribe(_ => notificationCount++);

        // Act
        store.Dispose();

        // Assert - No way to directly verify, but we can verify no exceptions on double dispose
        var act = () => store.Dispose();
        act.Should().NotThrow();
    }

    [Fact]
    public void Subscribe_ThrowsOnNullListener()
    {
        // Arrange
        using var store = new TerminalStore();

        // Act & Assert
        var act = () => store.Subscribe(null!);
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Dispatch_ContinuesOnListenerException()
    {
        // Arrange
        using var store = new TerminalStore();
        var secondListenerCalled = false;
        using var _ = store.Subscribe(_ => throw new InvalidOperationException());
        using var __ = store.Subscribe(_ => secondListenerCalled = true);

        // Act
        var act = () => store.Dispatch(new TerminalAction.Start("pwsh"));

        // Assert - Should not throw and second listener should be called
        act.Should().NotThrow();
        secondListenerCalled.Should().BeTrue();
    }

    [Fact]
    public void Subscription_CanBeDisposedMultipleTimes()
    {
        // Arrange
        using var store = new TerminalStore();
        var subscription = store.Subscribe(_ => { });

        // Act & Assert
        var act = () =>
        {
            subscription.Dispose();
            subscription.Dispose();
        };
        act.Should().NotThrow();
    }

    [Fact]
    public void State_IsThreadSafe()
    {
        // Arrange
        using var store = new TerminalStore();
        var exceptions = new List<Exception>();

        // Act - Dispatch from multiple threads
        Parallel.For(0, 100, i =>
        {
            try
            {
                store.Dispatch(new TerminalAction.ReceiveOutput($"Line {i}\n"));
                _ = store.State; // Read state
            }
            catch (Exception ex)
            {
                lock (exceptions)
                {
                    exceptions.Add(ex);
                }
            }
        });

        // Assert
        exceptions.Should().BeEmpty();
        store.State.OutputBuffer.Should().Contain("Line");
    }
}
