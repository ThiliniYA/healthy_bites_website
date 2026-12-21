using OpenQA.Selenium;
using HealthyBites.Automation.Drivers;

namespace HealthyBites.Automation.Tests
{
    public abstract class BaseTest
    {
        protected IWebDriver driver = null!;

        [SetUp]
        public void StartBrowser()
        {
            var browser = Environment.GetEnvironmentVariable("BROWSER") ?? "chrome";
            driver = new DriverFactory(browser).Driver;
        }

        [TearDown]
        public void CloseBrowser()
        {
            driver?.Quit();
        }
    }
}
