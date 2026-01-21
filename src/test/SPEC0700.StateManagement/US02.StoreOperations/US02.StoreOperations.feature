# Feature: Store Operations

As a terminal component
I want a thread-safe store that manages terminal state
So that components can subscribe to state changes and dispatch actions

## User Story: US02 - Store Operations

### Scenario: SC01 - Initial State
Given a new TerminalStore is created
When I access the State property
Then State should equal TerminalState.Initial
And IsRunning should be false
And ProcessId should be null

### Scenario: SC02 - Dispatch Updates State
Given a new TerminalStore
When I dispatch a Start action with shell "pwsh"
Then State should be updated
And IsRunning should be true
And Shell should be "pwsh"

### Scenario: SC03 - Subscribe Notifies Listeners
Given a new TerminalStore
When I subscribe to state changes
And I dispatch a Start action
Then my subscription callback should be invoked
And the received state should have IsRunning = true

### Scenario: SC04 - Unsubscribe Stops Notifications
Given a new TerminalStore
When I subscribe to state changes
And I dispose the subscription
And I dispatch another action
Then my callback should not be invoked

### Scenario: SC05 - Multiple Listeners
Given a new TerminalStore
When I subscribe with multiple listeners
And I dispatch a Start action
Then all listeners should be notified
And each listener should receive the same state

### Scenario: SC06 - Thread Safety
Given a new TerminalStore
When I dispatch multiple actions concurrently from different threads
Then no exceptions should be thrown
And State should be consistent

### Scenario: SC07 - Subscribe Does Not Notify On Unchanged State
Given a new TerminalStore
When I subscribe to state changes
And I dispatch a SendInput action (which doesn't change state)
Then my callback should not be invoked

### Scenario: SC08 - Dispose Prevents Operations
Given a new TerminalStore
When I dispose the store
Then Dispatch should throw ObjectDisposedException
And Subscribe should throw ObjectDisposedException

### Scenario: SC09 - Dispatch Continues On Listener Exception
Given a new TerminalStore
When I subscribe with a listener that throws an exception
And I dispatch an action
Then the exception should not propagate
And other listeners should still be notified

### Scenario: SC10 - Multiple Dispatches Accumulate State
Given a new TerminalStore
When I dispatch multiple actions in sequence
Then State should reflect all accumulated changes
And final State should contain all updates

### Scenario: SC11 - Subscription Can Be Disposed Multiple Times
Given a new TerminalStore
When I create a subscription
And I dispose it multiple times
Then no exception should be thrown
