namespace LowlandTech.Components.Xterm.State;

/// <summary>
/// Generic store interface following Redux-like pattern.
/// </summary>
/// <typeparam name="TState">The immutable state type.</typeparam>
/// <typeparam name="TAction">The action type (typically a discriminated union).</typeparam>
public interface IStore<TState, in TAction>
{
    /// <summary>
    /// Gets the current state.
    /// </summary>
    TState State { get; }

    /// <summary>
    /// Dispatches an action to update the state.
    /// </summary>
    /// <param name="action">The action to dispatch.</param>
    void Dispatch(TAction action);

    /// <summary>
    /// Subscribes to state changes.
    /// </summary>
    /// <param name="listener">The callback to invoke when state changes.</param>
    /// <returns>A disposable that unsubscribes when disposed.</returns>
    IDisposable Subscribe(Action<TState> listener);
}
