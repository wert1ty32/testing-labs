using BankingWithdraw.Tests.Pages;
using NUnit.Framework;
using OpenQA.Selenium;
using TechTalk.SpecFlow;

namespace BankingWithdraw.Tests.StepDefinitions
{
    [Binding]
    public class WithdrawSteps
    {
        private readonly IWebDriver _driver;
        private HomePage _homePage;
        private AccountPage _accountPage;

        // IWebDriver реєструється в DI-контейнері SpecFlow у WebDriverHooks
        public WithdrawSteps(IWebDriver driver)
        {
            _driver = driver;
        }

        [Given(@"I open the XYZ Bank home page")]
        public void GivenIOpenTheHomePage()
        {
            _homePage = new HomePage(_driver).Open();
        }

        [Given(@"I log in as customer ""(.*)""")]
        public void GivenILogInAsCustomer(string customerName)
        {
            _accountPage = _homePage.GoToCustomerLogin().LoginAs(customerName);
        }

        [Given(@"I select account ""(.*)""")]
        public void GivenISelectAccount(string accountNumber)
        {
            _accountPage.SelectAccount(accountNumber);
        }

        [Given(@"the account has been funded with (\d+)")]
        public void GivenTheAccountHasBeenFundedWith(int amount)
        {
            var before = _accountPage.Balance;
            _accountPage.Deposit(amount);
            Assert.That(_accountPage.Balance, Is.EqualTo(before + amount),
                "Баланс після поповнення не збігається");
        }

        [When(@"I withdraw (\d+) from the account")]
        public void WhenIWithdrawFromTheAccount(int amount)
        {
            _accountPage.Withdraw(amount);
        }

        [Then(@"I should see the message ""(.*)""")]
        public void ThenIShouldSeeTheMessage(string expected)
        {
            Assert.That(_accountPage.MessageText, Is.EqualTo(expected));
        }

        [Then(@"the account balance should be (\d+)")]
        public void ThenTheAccountBalanceShouldBe(int expected)
        {
            Assert.That(_accountPage.Balance, Is.EqualTo(expected));
        }
    }
}
