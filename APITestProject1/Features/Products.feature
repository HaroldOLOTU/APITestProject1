@products
Feature: Products
  As an API consumer
  I want to find, page through and update products
  So that I can manage the product catalogue

  Scenario: Verify the price of the iPhone 13 Pro
    When I search for the product "iPhone 13 Pro"
    Then the response status code should be 200
    And the product "iPhone 13 Pro" should have a price of 1099.99

  Scenario: Retrieve only the 15th product using pagination
    When I request 1 product after skipping 14 products
    Then the response status code should be 200
    And the response should contain only one product
    And the returned product id should be 15
    And the product title and price should match the single product endpoint

  Scenario: Update the title of product 121
    When I update the title of product 121 to "Updated Product Title"
    Then the response status code should be 200
    And the response should show product id 121 with the title "Updated Product Title"
