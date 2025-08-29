using OpenQA.Selenium;
using Test.Core.Browsers;
using AventStack.ExtentReports;
using AventStack.ExtentReports.Model;

namespace Test.Core.Utils
{
    public static class DriverUtils
    {
        public static void GoToUrl(string url)
        {
            var driver = BrowserFactory.GetDriver();
            driver.Navigate().GoToUrl(url);
        }

        public static void MaximizeWindow()
        {
            var driver = BrowserFactory.GetDriver();
            driver.Manage().Window.Maximize();
        }

        public static void RefreshPage()
        {
            var driver = BrowserFactory.GetDriver();
            driver.Navigate().Refresh();
        }

        public static string CaptureScreenshot(IWebDriver driver, string className, string testName)
        {
            ITakesScreenshot takeScreenshot = (ITakesScreenshot)driver;
            Screenshot screenshot = takeScreenshot.GetScreenshot();
            var screenshotsDir = Path.Combine(Directory.GetCurrentDirectory(), ConfigurationUtils.GetConfigurationByKey("application:screenshotsDir"));
            testName = testName.Replace("\"", "");
            var fileName = $@"Screenshot_{className}_{testName}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
            Directory.CreateDirectory(screenshotsDir);
            var fileLocation = Path.Combine(screenshotsDir, fileName);
            screenshot.SaveAsFile(fileLocation);
            return fileLocation;
        }

        public static Media CaptureScreenshotAndAttachToReport(IWebDriver driver)
        {
            ITakesScreenshot takeScreenshot = (ITakesScreenshot)driver;
            var screenshot = takeScreenshot.GetScreenshot().AsBase64EncodedString;
            return MediaEntityBuilder.CreateScreenCaptureFromBase64String(screenshot).Build();
        }
    }
}