# Feature: Reducer Actions

As a terminal component
I want to have a reducer that handles various terminal actions
So that the terminal state can be updated predictably and immutably

## User Story: US01 - Reducer Actions

### Scenario: SC01 - Start Action
Given the terminal is in initial state
When I dispatch a Start action with shell "pwsh" and working directory "/home"
Then IsRunning should be true
And HasExited should be false
And Shell should be 'pwsh'
And WorkingDirectory should be '/home'
And LastError should be empty

### Scenario: SC02 - Stop Action
Given the terminal is running with process ID 12345
When I dispatch a Stop action
Then IsRunning should be false
And ProcessId should be null

### Scenario: SC03 - Receive Output Action
Given the terminal has output buffer containing "Hello "
When I dispatch a ReceiveOutput action with "World"
Then OutputBuffer should be "Hello World"
And IsRunning should be unchanged

### Scenario: SC04 - Receive Error Action
Given the terminal has error buffer containing "Error: "
When I dispatch a ReceiveError action with "File not found"
Then ErrorBuffer should be "Error: File not found"
And IsRunning should be unchanged

### Scenario: SC05 - Process Started Action
Given the terminal is running with shell "pwsh"
When I dispatch a ProcessStarted action with process ID 12345
Then ProcessId should be 12345
And IsRunning should be true

### Scenario: SC06 - Process Exited Action
Given the terminal is running with process ID 12345
When I dispatch a ProcessExited action with exit code 0
Then IsRunning should be false
And HasExited should be true
And ExitCode should be 0
And ProcessId should be null

### Scenario: SC07 - Set Theme Action
Given the terminal is in initial state with Dark theme
When I dispatch a SetTheme action with Monokai theme
Then Theme should be Monokai
And other state properties should be unchanged

### Scenario: SC08 - Clear Buffer Action
Given the terminal has output "Some output" and error "Some error"
When I dispatch a ClearBuffer action
Then OutputBuffer should be empty
And ErrorBuffer should be empty
And IsRunning should be unchanged

### Scenario: SC09 - Reset Action
Given the terminal has IsRunning=true, ProcessId=12345, and OutputBuffer="test"
When I dispatch a Reset action
Then state should equal TerminalState.Initial
And all properties should be reset to initial values

### Scenario: SC10 - Error Action
Given the terminal is in initial state
When I dispatch an Error action with message "Connection failed"
Then LastError should be "Connection failed"
And IsRunning should be unchanged
