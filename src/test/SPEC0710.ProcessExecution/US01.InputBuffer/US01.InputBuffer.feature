# Feature: Input Buffer

As a terminal process executor
I want an input buffer to manage stdin input
So that data can be written to a process stdin pipe safely and efficiently

## User Story: US01 - Input Buffer

### Scenario: SC01 - Write And Read
Given a new InputBuffer is created
When I write data to the buffer
Then the write should succeed without throwing
And ToPipeSource should return a non-null PipeSource

### Scenario: SC02 - WriteAsync
Given a new InputBuffer is created
When I write data asynchronously
Then the write should succeed without throwing
And ToPipeSource should return a non-null PipeSource

### Scenario: SC03 - Multiple Writes
Given a new InputBuffer is created
When I write multiple lines of data
Then all writes should succeed without throwing

### Scenario: SC04 - Write Throws On Null
Given a new InputBuffer is created
When I attempt to write null
Then an ArgumentNullException should be thrown

### Scenario: SC05 - WriteAsync Throws On Null
Given a new InputBuffer is created
When I attempt to write null asynchronously
Then an ArgumentNullException should be thrown

### Scenario: SC06 - Write Is Thread Safe
Given a new InputBuffer is created
When I write data from multiple threads concurrently
Then no exceptions should be thrown

### Scenario: SC07 - Complete Can Be Called Multiple Times
Given a new InputBuffer is created
When I call Complete multiple times
Then the first call should not throw
