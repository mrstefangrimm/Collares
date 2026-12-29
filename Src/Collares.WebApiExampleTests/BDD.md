# Shopping List Web API — BDD Scenarios

Gherkin specification of the integration tests in [ShoppinglistApiTests.cs](./ShoppinglistApiTests.cs).

```gherkin
Feature: Shopping List HATEOAS Web API
  As an API consumer
  I want to manage shopping list items with HATEOAS hypermedia links
  So that I can discover available actions and navigate resources dynamically

  Background:
    Given the in-memory shopping list contains:
      | Id | Product | Price |
      | 1  | apples  | 3.49  |
      | 2  | pears   | 2.99  |

  Scenario: Get all shopping list items as a HATEOAS collection
    When I send a GET request to "/api/shoppinglist/items"
    Then the response status should be 200 OK
    And the response type should be "collection"
    And the response hrefs should include:
      | Rel  | Href                    |
      | self | /api/shoppinglist/items |
      | post | /api/shoppinglist/items |
    And the collection should contain 2 resource items
    And the first item should have:
      | Field   | Value                    |
      | type    | resource                 |
      | id      | 1                        |
      | product | apples                   |
      | price   | 3.49                     |
      | self    | /api/shoppinglist/items/1 |
      | delete  | /api/shoppinglist/items/1 |

  Scenario: Get summary information about the shopping list
    When I send a GET request to "/api/shoppinglist/items/info"
    Then the response status should be 200 OK
    And the response type should be "info"
    And the info data should have name "Shoppinglist Controller" and numberOfItems 2
    And the response hrefs should include:
      | Rel  | Href                         |
      | self | /api/shoppinglist/items/info |
      | get  | /api/shoppinglist/items      |
      | post | /api/shoppinglist/items      |

  Scenario: Get an existing shopping list item by id
    When I send a GET request to "/api/shoppinglist/items/2"
    Then the response status should be 200 OK
    And the response type should be "resource"
    And the resource id should be 2
    And the item data should have product "pears" and price 2.99
    And the response href "self" should be "/api/shoppinglist/items/2"

  Scenario: Get a non-existent shopping list item returns Not Found
    When I send a GET request to "/api/shoppinglist/items/999"
    Then the response status should be 404 Not Found

  Scenario: Create a new shopping list item and follow its self link
    When I send a POST request to "/api/shoppinglist/items" with:
      | Product | Price |
      | bananas | 1.99  |
    Then the response status should be 201 Created
    And the created resource should have product "bananas" and price 1.99
    When I follow the "self" href from the created resource with GET
    Then the response status should be 200 OK
    And the fetched resource should have the same id and product "bananas"

  Scenario: Upsert a shopping list item with PUT
    When I send a PUT request to "/api/shoppinglist/items/50" with:
      | Product | Price |
      | oranges | 4.29  |
    Then the response status should be 201 Created
    And the resource id should be 50
    And the item data should have product "oranges" and price 4.29
    When I follow the "put" href with a PUT request containing:
      | Product       | Price |
      | blood oranges | 5.49  |
    Then the response status should be 200 OK
    And the resource id should be 50
    And the item data should have product "blood oranges" and price 5.49

  Scenario: Partially update an existing shopping list item with PATCH
    When I send a PATCH request to "/api/shoppinglist/items/1" with price 4.99
    Then the response status should be 200 OK
    And the resource id should be 1
    And the item data should remain product "apples" with updated price 4.99

  Scenario: Delete an existing shopping list item via its delete link
    Given I retrieve the item at "/api/shoppinglist/items/2"
    When I follow its "delete" href with DELETE
    Then the response status should be 204 No Content
    When I follow its "self" href with GET
    Then the response status should be 404 Not Found
```
