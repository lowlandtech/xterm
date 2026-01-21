@US01
Feature: US01 - Home Page Load

    @SC01
    Scenario: Home page loads successfully
        Given I navigate to the home page
        When the page finishes loading
        #UAC01
        Then the page title should be "Home"
        #UAC02
        And the page should display "Hello, world!"
