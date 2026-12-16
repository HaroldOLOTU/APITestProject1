@auth
Feature: Authentication
  As an API consumer
  I want to authenticate and read my own profile
  So that I can call protected endpoints

  Scenario: Authenticate a user and store the access token
    When I log in with username "emilys" and password "emilyspass"
    Then the response status code should be 200
    And an access token should be stored

  Scenario: Validate the current authenticated user
    Given I am logged in as "emilys" with password "emilyspass"
    When I request the current authenticated user
    Then the response status code should be 200
    And the authenticated user id should be 1
    And the authenticated user first name should be "Emily"
    And the authenticated user last name should be "Johnson"
