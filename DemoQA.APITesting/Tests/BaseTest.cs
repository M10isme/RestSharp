using DemoQA.APITesting.Models;
using DemoQA.APITesting.Providers;
using DemoQA.Services.DTOs.RequestDTO;
using DemoQA.Services.Services;
using Newtonsoft.Json;
using Test.Core.API;
using Test.Core.Shared;
using Test.Core.Utils;

namespace DemoQA.APITesting.Tests
{
    public class BaseTest
    {
        protected Dictionary<string, Account> Accounts = new Dictionary<string, Account>();
        protected APIClient Client;
        protected UserService UserService;
        protected BookService BookService;

        public BaseTest()
        {
            Accounts = AccountDataProvider.LoadAccountData();
            Client = new APIClient(ConfigurationUtils.GetConfigurationByKey("application:baseUrl"));
            UserService = new UserService(Client);
            BookService = new BookService(Client);

            ExtentReportUtils.CreateTest(TestContext.CurrentContext.Test.ClassName ?? "No Class Name");
        }

        public async Task<string> GetToken(Account account)
        {
            if (account.UserId != null && DataStorage.GetData(account.UserId) is null)
            {
                var response = await UserService.RetryGenerateTokenAsync(new AccountRequestDTO
                {
                    UserName = account.UserName,
                    Password = account.Password
                });

                response.VerifyStatusCodeOK();
                if (string.IsNullOrEmpty(response.Content))
                {
                    throw new Exception("Token generation failed. Response content is empty.");
                }
                var result = JsonConvert.DeserializeObject<dynamic>(response.Content) ?? throw new Exception("Token generation failed. Unable to deserialize response content.");
                DataStorage.SetData(account.UserId, "Bearer " + result["token"]);
            }
            return account.UserId != null ? DataStorage.GetData(account.UserId) as string ?? string.Empty : string.Empty;
        }

        [SetUp]
        public void SetUp()
        {
            ExtentReportUtils.CreateNode(TestContext.CurrentContext.Test.Name ?? "No Test Name");
        }

        [TearDown]
        public void TearDown()
        {
            DataStorage.ClearData();
            var status = TestContext.CurrentContext.Result.Outcome.Status;
            var stacktrace = string.IsNullOrEmpty(TestContext.CurrentContext.Result.StackTrace) ? "" : string.Format("{0}", TestContext.CurrentContext.Result.StackTrace);
            ExtentReportUtils.CreateTestResult((TestStatus)status, stacktrace, TestContext.CurrentContext.Test.Name ?? "No Test Name");
        }
    }
}