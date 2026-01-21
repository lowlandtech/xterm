# Feature: Process Executor

As a terminal component
I want a process executor that can start, stop, and communicate with shell processes
So that I can execute commands and receive output in real-time

## User Story: US02 - Process Executor

### Scenario: SC01 - Initial State
Given a new ProcessExecutor is created
When I check the IsRunning property
Then IsRunning should be false
And ProcessId should be null

### Scenario: SC02 - Start Async
Given a new ProcessExecutor
When I call StartAsync with a shell command
Then the process should start
And IsRunning should become true
And ProcessId should not be null

### Scenario: SC03 - StartAsync Throws When Already Running
Given a ProcessExecutor is already running
When I call StartAsync again
Then an InvalidOperationException should be thrown
With message containing "already running"

### Scenario: SC04 - SendInputAsync Throws When Not Running
Given a ProcessExecutor is not running
When I call SendInputAsync
Then an InvalidOperationException should be thrown
With message containing "currently running"

### Scenario: SC05 - StopAsync Does Not Throw When Not Running
Given a ProcessExecutor is not running
When I call StopAsync
Then no exception should be thrown

### Scenario: SC06 - DisposeAsync Can Be Called Multiple Times
Given a ProcessExecutor
When I call DisposeAsync multiple times
Then no exception should be thrown

### Scenario: SC07 - StartAsync Throws After Dispose
Given a ProcessExecutor
When I dispose it
And call StartAsync
Then an ObjectDisposedException should be thrown

### Scenario: SC08 - SendInputAsync Throws After Dispose
Given a ProcessExecutor
When I dispose it
And call SendInputAsync
Then an ObjectDisposedException should be thrown

### Scenario: SC09 - StopAsync Throws After Dispose
Given a ProcessExecutor
When I dispose it
And call StopAsync
Then an ObjectDisposedException should be thrown

### Scenario: SC10 - Integration Test
Given a ProcessExecutor is configured
When I start a real shell process
And wait for it to start
Then IsRunning should be true
And ProcessId should be greater than 0
