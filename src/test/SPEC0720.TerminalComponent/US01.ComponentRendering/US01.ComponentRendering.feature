# Feature: Terminal Component Rendering

As a Blazor application developer
I want an InteractiveTerminal component that renders correctly
So that users can interact with terminal sessions in my application

## User Story: US01 - Component Rendering

### Scenario: SC01 - Store Is Initialized
Given I create a new InteractiveTerminal component
When I access the Store property
Then Store should not be null
And Store.State should equal TerminalState.Initial

### Scenario: SC02 - Default Parameters Are Set
Given I create a new InteractiveTerminal component
When I check default parameter values
Then AutoStart should be true
And FontSize should be 14
And CursorBlink should be true
And Height should be "100%"
And Width should be "100%"

### Scenario: SC03 - IsRunning Reflects Store State
Given I create a new InteractiveTerminal component
When I check the IsRunning property initially
Then IsRunning should be false
When I update the store with a Start action
Then IsRunning should be true

### Scenario: SC04 - Theme Defaults To Dark
Given I create a new InteractiveTerminal component
When I check the Theme property
Then Theme should be TerminalThemes.Dark

### Scenario: SC05 - Store Dispatches Actions
Given I create a new InteractiveTerminal component
When I dispatch multiple actions to the store
Then State should be updated for each action
And final state should reflect all changes
