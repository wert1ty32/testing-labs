using OpenQA.Selenium;

namespace BankingWithdraw.Tests.Pages
{
    /// <summary>Головна сторінка XYZ Bank з кнопками Customer Login / Bank Manager Login.</summary>
    public class HomePage : BasePage
    {
        public const string Url =
            "https://www.globalsqa.com/angularJs-protractor/BankingProject/#/login";

        private static readonly By CustomerLoginButton =
            By.XPath("//button[@ng-click='customer()']");

        public HomePage(IWebDriver driver) : base(driver) { }

        public HomePage Open()
        {
            Driver.Navigate().GoToUrl(Url);
            WaitVisible(CustomerLoginButton);
            return this;
        }

        public CustomerLoginPage GoToCustomerLogin()
        {
            WaitClickable(CustomerLoginButton).Click();
            return new CustomerLoginPage(Driver);
        }
    }
}
