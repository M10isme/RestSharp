using Test.Core.Shared;
using Test.Core.Utils;

namespace DemoQA.APITesting.Tests
{
    [SetUpFixture]
    public class Hooks
    {
        const string CONFIG_FILE = "Configurations/appsettings.json";
        [OneTimeSetUp]
        public void GlobalSetup()
        {
            TestContext.Progress.WriteLine("Global setup before any tests run.");
            ConfigurationUtils.InitConfiguration(CONFIG_FILE);
            DataStorage.InitStorage();
            string reportDir = Path.Combine(Directory.GetCurrentDirectory(), "TestResults", "Reports");
            Directory.CreateDirectory(reportDir);
            string reportPath = Path.Combine(reportDir, $"TestReport_{DateTime.Now:yyyyMMdd_HHmmss}.html");
            ExtentReportUtils.InitReport(reportPath);
        }

        [OneTimeTearDown]
        public void GlobalTeardown()
        {
            ExtentReportUtils.FlushReport();
            TestContext.Progress.WriteLine("Global teardown after all tests have run.");
        }
    }
}