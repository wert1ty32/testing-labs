@pokemon
Feature: Pokemon data
  Verify the public Pokemon API without authentication.

  @positive
  Scenario Outline: Read a known Pokemon
    When I request Pokemon "<name>"
    Then the Pokemon status is 200
    And its id is <id> and name is "<name>"
    And its types include "<type>"

    Examples:
      | name      | id | type     |
      | bulbasaur | 1  | grass    |
      | pikachu   | 25 | electric |

  @positive
  Scenario: Read a paginated Pokemon list
    When I request the first 2 Pokemon
    Then the Pokemon status is 200
    And the list contains 2 entries and a next-page link

  @negative
  Scenario: Request an unknown Pokemon
    When I request Pokemon "lab3-no-such-pokemon-99999"
    Then the Pokemon status is 404

