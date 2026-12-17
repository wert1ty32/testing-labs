@booker
Feature: Booking CRUD
  Test the lifecycle of a booking in the Restful Booker API.

  Background:
    Given I have a valid Booker token

  @positive
  Scenario: Create a booking
    When I create a booking
    Then the Booker status is 200
    And the created booking has the submitted data

  @positive
  Scenario: Read a booking
    Given I have created a booking
    When I read the booking
    Then the Booker status is 200
    And the returned booking equals the submitted data

  @positive
  Scenario: Update a booking
    Given I have created a booking
    When I update the booking with valid authorization
    Then the Booker status is 200
    And the returned booking equals the updated data
    When I read the booking
    Then the Booker status is 200
    And the returned booking equals the updated data

  @positive
  Scenario: Delete a booking
    Given I have created a booking
    When I delete the booking
    Then the Booker status is 201
    When I read the booking
    Then the Booker status is 404

  @negative
  Scenario: Reject an update without authorization
    Given I have created a booking
    When I update the booking without authorization
    Then the Booker status is 403
    When I read the booking
    Then the Booker status is 200
    And the returned booking equals the submitted data

