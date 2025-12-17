Feature: Booking API
    As a user of the restful-booker API
    I want to be able to perform CRUD operations on bookings
    So that I can manage hotel reservations

Scenario: Create, Read, Update and Delete a booking
    Given I have a new booking payload
    When I create a new booking
    Then the booking should be created successfully
    And I can retrieve the booking by ID
    When I update the booking details
    Then the booking should be updated successfully
    When I delete the booking
    Then the booking should be successfully deleted