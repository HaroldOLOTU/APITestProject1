@users
Feature: Users
  As an API consumer
  I want to search and create users
  So that I can manage user data

  Scenario: Verify how many users have red hair
    When I search for users with hair colour "Red"
    Then the response status code should be 200
    And the reported total should equal the number of users returned
    And every returned user should have "Red" hair
    And the total should match the count of "Red" haired users in the full user list

  Scenario: Add a new user with full details
    Given a new user named "Grace" "Hopper" aged 34 with gender "female"
    And the user has "Red" hair of type "Wavy"
    And the address is "12 Baker Street", "London", "England", "EN", "NW1 6XE", "United Kingdom"
    And the coordinates are 51.5237 latitude and -0.1585 longitude
    When I add the new user
    Then the response status code should be 201
    And the new user should be created with an id
    And the response should contain the submitted user details
