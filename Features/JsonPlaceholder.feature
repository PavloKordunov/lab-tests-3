Feature: JSONPlaceholder API
    As a developer
    I want to test the JSONPlaceholder API to get a specific post

Scenario: Get a single post by ID
    When I request the post with ID 1 from JSONPlaceholder
    Then the post response should be successful
    And the response should contain the correct post data