using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace BankingWithdraw.Tests.Pages
{
    /// <summary>Сторінка вибору клієнта (Your Name) і кнопка Login.</summary>
    public class CustomerLoginPage : BasePage
    {
        private static readonly By UserSelect = By.Id("userSelect");
        private static readonly By LoginButton =
            By.XPath("//button[@type='submit' and normalize-space()='Login']");

        public CustomerLoginPage(IWebDriver driver) : base(driver) { }

        public AccountPage LoginAs(string customerName)
        {
            new SelectElement(WaitVisible(UserSelect)).SelectByText(customerName);
            // кнопка Login з'являється лише після вибору клієнта
            WaitClickable(LoginButton).Click();

            var accountPage = new AccountPage(Driver);
            accountPage.WaitLoaded(customerName);
            return accountPage;
        }
    }
}
