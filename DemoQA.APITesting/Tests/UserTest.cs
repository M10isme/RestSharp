using AventStack.ExtentReports;
using DemoQA.APITesting.Constants;
using DemoQA.APITesting.Models;
using DemoQA.APITesting.Providers;
using DemoQA.Services.DTOs.ResponseDTO;
using FluentAssertions;
using Test.Core.Utils;

namespace DemoQA.APITesting.Tests
{
    [TestFixture]
    public class UserTest : BaseTest
    {


        [Test, TestCaseSource(typeof(UserDataProvider), nameof(UserDataProvider.GetDefaultUserData))]
        [Description("Get User Successfully with User ID")]
        public async Task GetUserSuccessfullyTest(UserResponseDTO expectedUserData)
        {
            Account account = AccountDataProvider.GetAccountData("alternativeAccount").First();
            string userId = account.UserId;
            string userName = account.UserName;
            expectedUserData.UserId = userId;
            expectedUserData.UserName = userName;
            string token = await GetToken(account);

            var response = await UserService.GetUserDetails(userId, token);
            ExtentReportUtils.LogTestStep("Get user details", Status.Info);

            response.VerifyStatusCodeOK();
            ExtentReportUtils.LogTestStep("Verify status code", Status.Info);

            await response.VerifySchema(FileConstant.GetUserSchemaFilePath.GetAbsolutePath());
            ExtentReportUtils.LogTestStep("Verify response schema", Status.Info);

            response.Data.Should().BeEquivalentTo(expectedUserData);
            ExtentReportUtils.LogTestStep("Verify response data", Status.Info);
        }

        [Test]
        [Description("Get User with Invalid Token")]
        public async Task GetUserWithInvalidTokenTest()
        {
            Account account = AccountDataProvider.GetAccountData("alternativeAccount").First();
            string userId = account.UserId;
            string token = "invalid-token";

            var response = await UserService.GetUserError(userId, token);
            ExtentReportUtils.LogTestStep("Get user details with invalid token", Status.Info);

            response.VerifyStatusCodeUnauthorized();
            ExtentReportUtils.LogTestStep("Verify status code", Status.Info);

            response.Data!.Message.Should().Be(ErrorConstant.UserUnauthorizedMessage);
            ExtentReportUtils.LogTestStep("Verify error message", Status.Info);
        }

        [Test]
        [Description("Get User with Invalid User ID")]
        public async Task GetUserWithInvalidUserIdTest()
        {
            string invalidUserId = "invalid-user-id";
            Account account = AccountDataProvider.GetAccountData("alternativeAccount").First();
            string token = await GetToken(account);

            var response = await UserService.GetUserError(invalidUserId, token);
            ExtentReportUtils.LogTestStep("Get user details with invalid userId", Status.Info);

            response.VerifyStatusCodeUnauthorized();
            ExtentReportUtils.LogTestStep("Verify status code", Status.Info);

            response.Data!.Message.Should().Be(ErrorConstant.UserNotFoundMessage);
            ExtentReportUtils.LogTestStep("Verify error message", Status.Info);
        }
    }
}