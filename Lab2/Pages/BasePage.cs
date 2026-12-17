using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace BankingWithdraw.Tests.Pages
{
    /// <summary>Базовий клас для всіх Page Objects: драйвер + явні очікування.</summary>
    public abstract class BasePage
    {
        protected readonly IWebDriver Driver;
        protected readonly WebDriverWait Wait;

        protected BasePage(IWebDriver driver)
        {
            Driver = driver;
            Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            Wait.IgnoreExceptionTypes(typeof(NoSuchElementException),
                                      typeof(StaleElementReferenceException));
        }

        protected IWebElement WaitVisible(By locator) =>
            Wait.Until(d =>
            {
                var element = d.FindElement(locator);
                return element.Displayed ? element : null;
            });

        protected IWebElement WaitClickable(By locator) =>
            Wait.Until(d =>
            {
                var element = d.FindElement(locator);
                return element.Displayed && element.Enabled ? element : null;
            });
    }
}
