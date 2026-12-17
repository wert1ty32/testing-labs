using BoDi;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using TechTalk.SpecFlow;

namespace BankingWithdraw.Tests.Hooks
{
    [Binding]
    public sealed class WebDriverHooks
    {
        private readonly IObjectContainer _container;

        public WebDriverHooks(IObjectContainer container)
        {
            _container = container;
        }

        [BeforeScenario]
        public void StartBrowser()
        {
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");
            options.AddArgument("--disable-search-engine-choice-screen");
            if (Environment.GetEnvironmentVariable("HEADLESS") == "1")
            {
                options.AddArgument("--headless=new");
                options.AddArgument("--window-size=1920,1080");
            }

            // Selenium Manager (Selenium 4.6+) сам підбирає ChromeDriver
            IWebDriver driver = new ChromeDriver(options);
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero;

            _container.RegisterInstanceAs(driver);
        }

        [AfterScenario]
        public void StopBrowser(ScenarioContext scenarioContext)
        {
            var driver = _container.Resolve<IWebDriver>();
            try
            {
                if (scenarioContext.TestError != null)
                {
                    var dir = Path.Combine(TestContext.CurrentContext.WorkDirectory, "Screenshots");
                    Directory.CreateDirectory(dir);
                    var name = string.Concat(scenarioContext.ScenarioInfo.Title
                        .Split(Path.GetInvalidFileNameChars()));
                    var file = Path.Combine(dir, $"{name}_{DateTime.Now:HHmmss}.png");
                    ((ITakesScreenshot)driver).GetScreenshot().SaveAsFile(file);
                    TestContext.AddTestAttachment(file);
                }
            }
            finally
            {
                driver.Quit();
            }
        }
    }
}
