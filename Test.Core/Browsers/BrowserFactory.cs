using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using WebDriverManager;
using WebDriverManager.DriverConfigs.Impl;
using WebDriverManager.Helpers;


namespace Test.Core.Browsers
{
    public static class BrowserFactory
    {
        private static ThreadLocal<IWebDriver> _localWebDriver = new ThreadLocal<IWebDriver>();
        public static void InitDriver(string browserName)
        {
            switch (browserName.ToLower())
            {
                case "chrome":
                    new DriverManager().SetUpDriver(new ChromeConfig(), VersionResolveStrategy.MatchingBrowser);
                    var chromeOptions = new ChromeOptions();
                    chromeOptions.AddArguments("test-type");
                    chromeOptions.AddArguments("--no-sandbox");
                    _localWebDriver.Value = new ChromeDriver(chromeOptions);
                    break;

                case "firefox":
                    new DriverManager().SetUpDriver(new FirefoxConfig(), VersionResolveStrategy.MatchingBrowser);
                    var firefoxOptions = new FirefoxOptions();
                    firefoxOptions.AddArguments("test-type");
                    firefoxOptions.AddArguments("--no-sandbox");
                    _localWebDriver.Value = new FirefoxDriver(firefoxOptions);
                    break;

                case "edge":
                    new DriverManager().SetUpDriver(new EdgeConfig(), VersionResolveStrategy.MatchingBrowser);
                    var edgeOptions = new EdgeOptions();
                    edgeOptions.AddArguments("test-type");
                    edgeOptions.AddArguments("--no-sandbox");
                    _localWebDriver.Value = new EdgeDriver(edgeOptions);
                    break;

                default:
                    throw new ArgumentException($"Browser '{browserName}' is not supported.");
            }
        }

        public static IWebDriver GetDriver()
        {
            if (_localWebDriver.Value == null)
            {
                throw new InvalidOperationException("WebDriver is not initialized. Please call InitDriver method first.");
            }
            return _localWebDriver.Value;
        }

        public static void QuitDriver()
        {
            if (_localWebDriver.Value != null)
            {
                _localWebDriver.Value.Quit();
                _localWebDriver.Value.Dispose();
            }
        }
    }
}