@carts
Feature: Carts
  As an API consumer
  I want to create and delete carts
  So that shoppers can manage their purchases

  Scenario: Add five products to a cart and validate the total discount percentage
    Given I add product 144 with quantity 4 to my cart
    And I add product 98 with quantity 1 to my cart
    And I add product 1 with quantity 2 to my cart
    And I add product 2 with quantity 3 to my cart
    And I add product 3 with quantity 1 to my cart
    When I create the cart for user 1
    Then the response status code should be 201
    And the cart should contain 5 products
    And the total discount percentage should match the individual product discounts

  Scenario: Delete a cart
    When I delete the cart with id 1
    Then the response status code should be 200
    And the cart should be marked as deleted
    And the deleted cart id should be 1
