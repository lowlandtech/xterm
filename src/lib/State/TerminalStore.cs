namespace LowlandTech.Components.Xterm.State;

/// <summary>
/// Thread-safe store for terminal state following Redux-like pattern.
/// </summary>
public sealed class TerminalStore : IStore<TerminalState, TerminalAction>, IDisposable
{
    private readonly object _lock = new();
    private readonly List<Action<TerminalState>> _listeners = [];
    private TerminalState _state = TerminalState.Initial;
    private bool _disposed;

    /// <inheritdoc />
    public TerminalState State
    {
        get
        {
            lock (_lock)
            {
                return _state;
            }
        }
    }

    /// <inheritdoc />
    public void Dispatch(TerminalAction action)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        Action<TerminalState>[] listeners;
        TerminalState newState;

        lock (_lock)
        {
            newState = TerminalReducer.Reduce(_state, action);

            // Reference equality check - if state didn't change, don't notify
            if (ReferenceEquals(_state, newState))
            {
                return;
            }

            _state = newState;
            listeners = [.. _listeners];
        }

        // Notify listeners outside the lock to prevent deadlocks
        foreach (var listener in listeners)
        {
            try
            {
                listener(newState);
            }
            catch
            {
                // Swallow listener exceptions to prevent cascading failures
            }
        }
    }

    /// <inheritdoc />
    public IDisposable Subscribe(Action<TerminalState> listener)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ArgumentNullException.ThrowIfNull(listener);

        lock (_lock)
        {
            _listeners.Add(listener);
        }

        return new Subscription(() =>
        {
            lock (_lock)
            {
                _listeners.Remove(listener);
            }
        });
    }

    /// <summary>
    /// Disposes the store and clears all listeners.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        lock (_lock)
        {
            _disposed = true;
            _listeners.Clear();
        }
    }

    private sealed class Subscription(Action unsubscribe) : IDisposable
    {
        private int _disposed;

        public void Dispose()
        {
            if (Interlocked.Exchange(ref _disposed, 1) == 0)
            {
                unsubscribe();
            }
        }
    }
}
