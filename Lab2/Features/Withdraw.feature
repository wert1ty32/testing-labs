Feature: Withdraw
  As a customer of XYZ Bank
  I want to withdraw money from my account
  So that I can use my cash and see the updated balance

  Background:
    Given I open the XYZ Bank home page
    And I log in as customer "Harry Potter"
    And I select account "1004"
    And the account has been funded with 1000

  @positive
  Scenario: Withdraw an amount less than the balance
    When I withdraw 300 from the account
    Then I should see the message "Transaction successful"
    And the account balance should be 700

  @positive
  Scenario: Withdraw the entire balance
    When I withdraw 1000 from the account
    Then I should see the message "Transaction successful"
    And the account balance should be 0

  @negative
  Scenario: Withdraw more than the balance is rejected
    When I withdraw 1500 from the account
    Then I should see the message "Transaction Failed. You can not withdraw amount more than the balance."
    And the account balance should be 1000

  @positive
  Scenario Outline: Withdraw different amounts
    When I withdraw <amount> from the account
    Then I should see the message "Transaction successful"
    And the account balance should be <balance>

    Examples:
      | amount | balance |
      | 1      | 999     |
      | 250    | 750     |
      | 999    | 1       |
