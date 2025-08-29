using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;

namespace Test.Core.Utils
{
    public enum TestStatus
    {
        Passed,
        Failed,
        Skipped
    }

    public class ExtentReportUtils
    {
        private static ExtentReports? _extentManager;
        [ThreadStatic]

        private static ExtentTest? _test;
        [ThreadStatic]

        private static ExtentTest? _node;

        public static void InitReport(string reportPath)
        {
            ExtentSparkReporter htmlReporter = new ExtentSparkReporter(reportPath);
            _extentManager = new ExtentReports();
            _extentManager.AttachReporter(htmlReporter);
            _extentManager.AddSystemInfo("Environment", "Staging");
            _extentManager.AddSystemInfo("Browser", ConfigurationUtils.GetConfigurationByKey("application:browser"));
            Console.WriteLine("Initialized Extent Report");
        }

        public static void FlushReport()
        {
            _extentManager?.Flush();
            Console.WriteLine("Flushed Extent Report");
        }

        public static void CreateTest(string testName)
        {
            _test = _extentManager?.CreateTest(testName);
            Console.WriteLine($"Created test: {testName}");
        }

        public static void CreateNode(string nodeName)
        {
            if (_test == null)
            {
                throw new InvalidOperationException("Test is not initialized. Please call CreateTest method first.");
            }
            _node = _test.CreateNode(nodeName);
            Console.WriteLine($"Created node: {nodeName}");
        }

        public static void LogTestStep(string stepName, Status status = Status.Info)
        {
            _node?.Log(status, stepName);
            Console.WriteLine($"Logged step: {stepName} with status: {status}");
        }

        public static void CreateTestResult(TestStatus status, string stacktrace, string testName)
        {
            switch (status)
            {
                case TestStatus.Passed:
                    _node?.Pass("Test passed");
                    break;
                case TestStatus.Failed:
                    _node?.Fail($"Test failed: {stacktrace}");
                    break;
                case TestStatus.Skipped:
                    _node?.Skip("Test skipped");
                    break;
                default:
                    _node?.Warning("Test had an unexpected status");
                    break;
            }
        }
    }
}